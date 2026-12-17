using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

// Oda 3: düşen karo zemini.
// Editörde: karoları otomatik kurar (⋮ menüsü → "Generate Tiles").
// Oyunda: yükseklikleri karıştırır, sahte karoları çökertir, ışığa yolu verir.
//
// Yol haritası ("Path Rows"):
//   '#' = güvenli yol karosu (düşmez)
//   '.' = sahte karo (basınca düşer)
//   ' ' = boşluk (karo yok)
// İlk satır girişe en yakın sıradır (objenin -Z tarafı), karolar +Z yönüne dizilir.
// Kural: Yol kendine yan yana değmemeli (sadece sıradaki karoya bitişik olmalı),
// yoksa oyuncu kestirme yapabilir ve ışık yanlış yöne sapabilir.
public class TileFloorGenerator : MonoBehaviour
{
    [Header("Yol haritası (ilk satır = giriş tarafı)")]
    public string[] pathRows = new string[]
    {
        ".......#.......",
        ".......######..",
        "............#..",
        ".........####..",
        ".........#.....",
        ".#########.....",
        ".#.............",
        ".#...#######...",
        ".#...#.....#...",
        ".#####.....#...",
        "...........#...",
        ".......#####...",
        ".......#.......",
        ".......#######.",
        ".............#.",
    };

    [Header("Karo ölçüleri")]
    public float tileSize = 3f;
    [Tooltip("Karolar arası boşluk. Düşen karo komşusuna takılmasın diye 0 yapma.")]
    public float gap = 0.06f;
    public float tileThickness = 1f;

    [Header("Görünüm")]
    [Tooltip("Boş bırakılırsa düz küp kullanılır.")]
    public GameObject tilePrefab;
    [Tooltip("Güvenli karoların materyali. Gerçek oyunda sahte karolarla AYNI materyali ver ki yol görünmesin.")]
    public Material safeMaterial;
    public Material fakeMaterial;

    [Header("Karo ayarları")]
    [Tooltip("Basıldıktan sonra düşmeden önceki titreme süresi. Robot bir karoyu ~0.4 sn'de geçiyor, bundan kısa tut.")]
    public float shakeDuration = 0.1f;
    [Tooltip("Düşmeye başlarken verilen ilk hız (yerçekimini beklemeden hemen aşağı insin).")]
    public float initialDropSpeed = 8f;
    public float destroyAfter = 4f;

    [Header("Yükseklik (butona basınca)")]
    [Tooltip("Bir yükseklik basamağı kaç birim. Robotun zıplamasına göre ayarla.")]
    public float heightStep = 1.5f;
    [Tooltip("Kaç basamak aşağı/yukarı. 1 = -1, 0, +1 seviyeleri.")]
    public int heightLevels = 1;
    [Tooltip("Yol üzerinde art arda iki karo arasında en fazla kaç basamak fark olsun (zıplanabilir kalsın).")]
    public int maxPathStepDiff = 1;
    [Tooltip("Sahte karolar da komşularıyla en fazla bu kadar fark etsin; yolu ele vermesin diye yolla aynı tut.")]
    public bool fakeTilesFollowSameRule = true;

    [Header("Çökme (2. buton)")]
    [Tooltip("Sahte karolar sırayla düşerken iki sıra arasındaki gecikme.")]
    public float collapseRowDelay = 0.12f;

    [Header("Editör")]
    [Tooltip("Obje seçiliyken güvenli yolu yeşil çerçeveyle göster.")]
    public bool showPathGizmos = true;

    // Oyunda karolara satır/sütunla ulaşmak için
    private Dictionary<Vector2Int, FallingTile> tiles;

    int Rows => pathRows == null ? 0 : pathRows.Length;

    int Cols
    {
        get
        {
            int max = 0;
            if (pathRows != null)
                foreach (string r in pathRows)
                    if (r != null && r.Length > max) max = r.Length;
            return max;
        }
    }

    char Cell(int r, int c)
    {
        string row = pathRows[r];
        return (row != null && c < row.Length) ? row[c] : ' ';
    }

    Vector3 LocalCenter(int r, int c)
    {
        float x = (c - (Cols - 1) * 0.5f) * tileSize;
        float z = r * tileSize + tileSize * 0.5f;
        return new Vector3(x, -tileThickness * 0.5f, z); // Üst yüzey y = 0'da
    }

    // ---------------------------------------------------------------- Oyun

    void Awake()
    {
        BuildTileMap();
    }

    // Robotun altındaki karoyu her fizik adımında kontrol eder.
    // (Çarpışma mesajına güvenmek yerine: robot hangi karonun üstündeyse o karo tetiklenir.)
    void FixedUpdate()
    {
        foreach (BlobController blob in FindObjectsByType<BlobController>())
        {
            Collider bc = blob.GetComponentInChildren<Collider>();
            Vector3 origin = bc != null ? bc.bounds.center : blob.transform.position + Vector3.up * 0.5f;
            float dist = (bc != null ? bc.bounds.extents.y : 0.5f) + 0.4f;

            foreach (RaycastHit hit in Physics.RaycastAll(origin, Vector3.down, dist, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                FallingTile t = hit.collider.GetComponent<FallingTile>();
                if (t != null && t.transform.parent == transform)
                {
                    t.Collapse(0f, true);   // Güvenli karoda hiçbir şey yapmaz
                    break;
                }
            }
        }
    }

    void BuildTileMap()
    {
        tiles = new Dictionary<Vector2Int, FallingTile>();
        foreach (FallingTile t in GetComponentsInChildren<FallingTile>())
        {
            int r = t.row, c = t.col;

            // Eski sürümle kurulmuş karolar için isimden oku: Tile_r_c
            if (r < 0 || c < 0)
            {
                string[] parts = t.name.Split('_');
                if (parts.Length < 3 || !int.TryParse(parts[1], out r) || !int.TryParse(parts[2], out c))
                    continue;
            }
            tiles[new Vector2Int(r, c)] = t;
        }
    }

    FallingTile TileAt(Vector2Int cell)
    {
        if (tiles == null) BuildTileMap();
        tiles.TryGetValue(cell, out FallingTile t);
        return (t != null && !t.HasFallen) ? t : null;
    }

    // Güvenli yolu girişten çıkışa SIRAYLA döndürür.
    public List<Vector2Int> GetPathCells()
    {
        var cells = new List<Vector2Int>();
        if (Rows == 0) return cells;

        int startC = -1;
        for (int c = 0; c < Cols; c++)
            if (Cell(0, c) == '#') { startC = c; break; }
        if (startC < 0) return cells;

        var visited = new HashSet<Vector2Int>();
        Vector2Int cur = new Vector2Int(0, startC);
        Vector2Int[] dirs = { new Vector2Int(1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(-1, 0) };

        while (true)
        {
            visited.Add(cur);
            cells.Add(cur);

            bool found = false;
            foreach (Vector2Int d in dirs)
            {
                Vector2Int n = cur + d;
                if (n.x < 0 || n.x >= Rows || n.y < 0 || n.y >= Cols) continue;
                if (visited.Contains(n) || Cell(n.x, n.y) != '#') continue;
                cur = n;
                found = true;
                break;
            }
            if (!found) break;
        }
        return cells;
    }

    // Işığın geçeceği noktalar: her yol karosunun o anki üst yüzeyi
    public List<Vector3> GetPathWorldPoints()
    {
        var points = new List<Vector3>();
        foreach (Vector2Int cell in GetPathCells())
        {
            FallingTile t = TileAt(cell);
            if (t != null)
            {
                points.Add(t.TopWorldPosition());
            }
            else
            {
                Vector3 local = LocalCenter(cell.x, cell.y);
                local.y = 0f;
                points.Add(transform.TransformPoint(local));
            }
        }
        return points;
    }

    // Tüm karoları yeni, rastgele yüksekliklere taşır. Yol zıplanabilir kalır.
    public void RandomizeHeights(float duration)
    {
        if (tiles == null) BuildTileMap();

        var level = new Dictionary<Vector2Int, int>();

        // 1) Yol: her karo bir öncekinden en fazla maxPathStepDiff kadar farklı
        int prev = Random.Range(-heightLevels, heightLevels + 1);
        foreach (Vector2Int cell in GetPathCells())
        {
            int h = Mathf.Clamp(prev + Random.Range(-maxPathStepDiff, maxPathStepDiff + 1), -heightLevels, heightLevels);
            level[cell] = h;
            prev = h;
        }

        // 2) Sahte karolar
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                Vector2Int cell = new Vector2Int(r, c);
                if (level.ContainsKey(cell) || Cell(r, c) != '.') continue;

                int h;
                if (fakeTilesFollowSameRule && TryGetNeighbourLevel(level, cell, out int n))
                    h = Mathf.Clamp(n + Random.Range(-maxPathStepDiff, maxPathStepDiff + 1), -heightLevels, heightLevels);
                else
                    h = Random.Range(-heightLevels, heightLevels + 1);
                level[cell] = h;
            }
        }

        foreach (var kv in level)
        {
            FallingTile t = TileAt(kv.Key);
            if (t != null) t.SetHeight(kv.Value * heightStep, duration);
        }
    }

    bool TryGetNeighbourLevel(Dictionary<Vector2Int, int> level, Vector2Int cell, out int value)
    {
        Vector2Int[] dirs = { new Vector2Int(-1, 0), new Vector2Int(0, -1), new Vector2Int(1, 0), new Vector2Int(0, 1) };
        foreach (Vector2Int d in dirs)
            if (level.TryGetValue(cell + d, out value)) return true;
        value = 0;
        return false;
    }

    // Tüm karoları düz zemine döndürür
    public void FlattenHeights(float duration)
    {
        if (tiles == null) BuildTileMap();
        foreach (FallingTile t in tiles.Values)
            if (t != null && !t.HasFallen) t.SetHeight(0f, duration);
    }

    // 2. buton: sahte karoları girişten çıkışa doğru sıra sıra düşürür, sadece yol kalır.
    public void CollapseFakeTiles()
    {
        if (tiles == null) BuildTileMap();
        foreach (var kv in tiles)
        {
            FallingTile t = kv.Value;
            if (t == null || t.isSafe || t.HasFallen) continue;
            float delay = kv.Key.x * collapseRowDelay + Random.Range(0f, collapseRowDelay);
            t.Collapse(delay);
        }
    }

    // ---------------------------------------------------------------- Editör

#if UNITY_EDITOR
    // Hazır yollar: ⋮ menüsünden seçilince yol değişir ve karolar yeniden kurulur
    static readonly string[] Preset15 =
    {
        ".......#.......",
        ".......######..",
        "............#..",
        ".........####..",
        ".........#.....",
        ".#########.....",
        ".#.............",
        ".#...#######...",
        ".#...#.....#...",
        ".#####.....#...",
        "...........#...",
        ".......#####...",
        ".......#.......",
        ".......#######.",
        ".............#.",
    };

    static readonly string[] Preset19 =
    {
        ".........#.........",
        ".........#######...",
        "...............#...",
        "...........#####...",
        "...........#.......",
        "..##########.......",
        "..#................",
        "..#................",
        "..#...#######......",
        "..#...#.....#......",
        "..#...#.....#####..",
        "..#####.........#..",
        "................#..",
        ".........########..",
        ".........#.........",
        "...#######.........",
        "...#...............",
        "...############....",
        "..............#....",
    };

    [ContextMenu("Hazır Yol: 15x15 (55 karo)")]
    void UsePreset15()
    {
        Undo.RecordObject(this, "Preset 15x15");
        pathRows = (string[])Preset15.Clone();
        GenerateTiles();
    }

    [ContextMenu("Hazır Yol: 19x19 (82 karo)")]
    void UsePreset19()
    {
        Undo.RecordObject(this, "Preset 19x19");
        pathRows = (string[])Preset19.Clone();
        GenerateTiles();
    }

    [ContextMenu("Generate Tiles")]
    void GenerateTiles()
    {
        ClearTiles();

        int groundLayer = LayerMask.NameToLayer("Ground");

        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                char cell = Cell(r, c);
                if (cell != '#' && cell != '.') continue;

                bool safe = cell == '#';

                GameObject tile = tilePrefab != null
                    ? (GameObject)PrefabUtility.InstantiatePrefab(tilePrefab, transform)
                    : GameObject.CreatePrimitive(PrimitiveType.Cube);

                Undo.RegisterCreatedObjectUndo(tile, "Generate Tiles");
                tile.name = $"Tile_{r}_{c}" + (safe ? "_safe" : "");
                tile.transform.SetParent(transform, false);
                tile.transform.localPosition = LocalCenter(r, c);
                tile.transform.localRotation = Quaternion.identity;
                tile.transform.localScale = new Vector3(tileSize - gap, tileThickness, tileSize - gap);

                // Robotun zıplayabilmesi için zemin katmanında olmalı
                if (groundLayer >= 0) tile.layer = groundLayer;

                Material mat = safe ? safeMaterial : fakeMaterial;
                Renderer rend = tile.GetComponent<Renderer>();
                if (mat != null && rend != null) rend.sharedMaterial = mat;

                FallingTile ft = tile.GetComponent<FallingTile>();
                if (ft == null) ft = tile.AddComponent<FallingTile>();
                ft.isSafe = safe;
                ft.row = r;
                ft.col = c;
                ft.shakeDuration = shakeDuration;
                ft.initialDropSpeed = initialDropSpeed;
                ft.destroyAfter = destroyAfter;

                Rigidbody rb = tile.GetComponent<Rigidbody>();
                if (rb != null) { rb.isKinematic = true; rb.useGravity = false; }
            }
        }

        EditorSceneManager.MarkSceneDirty(gameObject.scene);
    }

    [ContextMenu("Clear Tiles")]
    void ClearTiles()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name.StartsWith("Tile_"))
                Undo.DestroyObjectImmediate(child.gameObject);
        }
        EditorSceneManager.MarkSceneDirty(gameObject.scene);
    }

    void OnDrawGizmosSelected()
    {
        if (!showPathGizmos || Rows == 0) return;

        Gizmos.matrix = transform.localToWorldMatrix;
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                char cell = Cell(r, c);
                if (cell != '#' && cell != '.') continue;

                Gizmos.color = cell == '#' ? Color.green : new Color(1f, 0.3f, 0.2f, 0.35f);
                Vector3 size = new Vector3(tileSize - gap, tileThickness + 0.05f, tileSize - gap);
                Gizmos.DrawWireCube(LocalCenter(r, c), size);
            }
        }
    }
#endif
}
