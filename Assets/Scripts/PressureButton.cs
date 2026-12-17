using UnityEngine;
using System.Collections.Generic;

// basinc butonu. ustunde robot ya da kutu durdugu surece gate objesini kapatiyor
// (kapi kilidi, delik kapagi gibi). invert acik olursa tersini yapiyor, basinca aciyor
// isik renkleri: kirmizi bos, yesil basili, kirmizi siyah yanip sonuyorsa sure doluyor
public class PressureButton : MonoBehaviour
{
    public GameObject gate;            // butonun actigi kapattigi obje
    public bool invert = false;
    public bool boxOnly = false;       // isaretliyse robotlar basamiyor sadece kutu
    public float releaseDelay = 0f;    // inince birkac sn daha basili kalsin istersen. kacis deliginde 5

    public Color offColor = Color.red;
    public Color onColor = Color.green;

    // butonun ustunde duranlar. ayni anda iki robot ve kutu olabilir o yuzden tek degisken yetmiyor
    HashSet<Collider> onButton = new HashSet<Collider>();
    float lastPressedTime = -999f;    // en son ne zaman ustunde biri vardi
    List<Material> lights = new List<Material>();

    // kopru ve kapi bu degere bakiyor
    // ustunde biri varsa ya da inmesinin ustunden releaseDelay kadar zaman gecmediyse basili sayiliyor
    public bool IsPressed
    {
        get { return onButton.Count > 0 || Time.time - lastPressedTime < releaseDelay; }
    }

    void Start()
    {
        // buton modelindeki isiklarin malzemesinin adi Cyan, rengini degistirmek icin bunlari topluyorum
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            foreach (Material m in r.materials)
                if (m.name.StartsWith("Cyan")) lights.Add(m);

        UpdateButton();
    }

    // butonun collideri trigger. biri girince burasi calisiyor
    void OnTriggerEnter(Collider other)
    {
        bool isRobot = other.GetComponentInParent<BlobController>() != null;
        bool isBox = other.CompareTag("Box");

        if (isBox || (isRobot && !boxOnly))
            onButton.Add(other);
    }

    void OnTriggerExit(Collider other)
    {
        onButton.Remove(other);
    }

    void FixedUpdate()
    {
        // robotlar birlesince eski parcalar siliniyor ve exit calismiyor, listede kaliyorlar
        // o yuzden silinmis ya da kapanmis olanlari burada listeden cikariyorum
        onButton.RemoveWhere(c => c == null || !c.enabled || !c.gameObject.activeInHierarchy);

        UpdateButton();
    }

    void UpdateButton()
    {
        // ustunde biri oldugu surece zamani guncelliyorum, inince sayac buradan basliyor
        if (onButton.Count > 0) lastPressedTime = Time.time;

        if (gate != null)
            gate.SetActive(invert ? IsPressed : !IsPressed);

        SetLightColor(GetColor());
    }

    Color GetColor()
    {
        if (onButton.Count > 0) return onColor;
        if (!IsPressed) return offColor;

        // buraya geldiyse robot inmis ama sure daha bitmemis, yanip sonsun
        // son 2 saniyede daha hizli yanip sonuyor ki oyuncu acele etsin
        float remaining = releaseDelay - (Time.time - lastPressedTime);
        float speed = remaining < 2f ? 8f : 3f;
        bool lightOn = Mathf.Repeat(Time.time * speed, 1f) < 0.5f;
        return lightOn ? offColor : Color.black;
    }

    void SetLightColor(Color c)
    {
        // isiklarin rengini (baseColor) ve parlamasini (emissive) ayni renge cevirme
        foreach (Material m in lights)
        {
            m.SetColor("baseColorFactor", c);
            m.SetColor("emissiveFactor", c);
        }
    }
}