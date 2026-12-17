using UnityEngine;

public class BlobController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    
    [Header("Push Settings")]
    public float pushSpeedMultiplier = 1f;

    [Header("Controls")]
    public KeyCode leftKey = KeyCode.A;
    public KeyCode rightKey = KeyCode.D;
    public KeyCode forwardKey = KeyCode.W;
    public KeyCode backKey = KeyCode.S;
    public KeyCode jumpKey = KeyCode.Space;

    [Header("Animation")]
    public Animator animator;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.3f;
    public LayerMask groundLayer;

    private Rigidbody rb;
    private bool isGrounded;
    private float moveInputX;
    private float moveInputZ;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Animator atanmadıysa çocuk objelerde ara (robot modelinde)
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        // Robot her zaman açık (bacaklı) halde başlasın
        if (animator != null)
        {
            animator.SetBool("Open_Anim", true);
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;   // oyun durmuşsa (Pause / Win / Game Over) tuşları dinleme
        moveInputX = 0f;
        if (Input.GetKey(leftKey)) moveInputX = -1f;
        if (Input.GetKey(rightKey)) moveInputX = 1f;

        moveInputZ = 0f;
        if (Input.GetKey(forwardKey)) moveInputZ = 1f;
        if (Input.GetKey(backKey)) moveInputZ = -1f;

        if (Input.GetKeyDown(jumpKey) && isGrounded &&  CanJumpFromHere())
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
        }

        UpdateAnimation();
    }

    void FixedUpdate()
    {
        rb.angularVelocity = Vector3.zero;   // çarpmalardan gelen dönmeyi her karede sıfırla
        
        if (groundCheck != null)
        {
            isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);
        }

        // Hareket yönü kameraya göre: W = kameranın baktığı yön
        Vector3 input = new Vector3(moveInputX, 0f, moveInputZ);
        if (Camera.main != null)
        {
            Vector3 camForward = Camera.main.transform.forward;
            Vector3 camRight = Camera.main.transform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();
            input = camRight * moveInputX + camForward * moveInputZ;
        }
        input = input.normalized;
        float currentSpeed = moveSpeed;

        if (IsPushingBox(input))
        {
            currentSpeed *= pushSpeedMultiplier;
        }

        Vector3 targetVel = input * currentSpeed;
        Vector3 velChange = targetVel - rb.linearVelocity;
        velChange.y = 0f;
        rb.AddForce(velChange, ForceMode.VelocityChange);

        if (input.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(input);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
        }
    }

    private bool IsPushingBox(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.01f)
            return false;

        SphereCollider sphere = GetComponent<SphereCollider>();

        if (sphere == null)
            return false;

        float checkDistance = sphere.radius * transform.lossyScale.x + 0.15f;

        if (Physics.Raycast(
                sphere.bounds.center,
                direction,
                out RaycastHit hit,
                checkDistance,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore))
        {
            return hit.collider.CompareTag("Box");
        }

        return false;
    }
    
    // Yatay hızımız varsa yürüme animasyonunu aç, yoksa kapat
    void UpdateAnimation()
    {
        if (animator == null) return;
        float horizontalSpeed = new Vector2(rb.linearVelocity.x, rb.linearVelocity.z).magnitude;
        animator.SetBool("Walk_Anim", horizontalSpeed > 0.1f);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }

    bool CanJumpFromHere(){ //R3 için zıplama ayarı
    Collider[] groundObjects = Physics.OverlapSphere(
        groundCheck.position,
        groundCheckRadius,
        groundLayer
    );

    foreach (Collider ground in groundObjects)
    {
        FallingColumnR3 column =
            ground.GetComponentInParent<FallingColumnR3>();

        if (column != null && column.canFall)
        {
            return false;
        }
    }

    return true;
}
}