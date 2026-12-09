using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento y Rotacion")]
    public float originalSpeed = 8f;
    public float moveSpeed = 8f;

    public float turnSpeed = 10f;

    [Header("Gateo")]
    public KeyCode crawlKey = KeyCode.LeftControl;
    [Range(0.3f, 1f)] public float crawlHeightFactor = 0.5f;
    [Range(0f, 1f)] public float crawlPoseTime = 0.25f;   // punto del clip (0 a 1) donde se congela al estar quieto
    private bool crawlPoseSet;
    private bool crawlMoved;   // true si ya te moviste gateando desde que te agachaste
    public float crawlSpeedMultiplier = 0.5f;
    public bool IsCrawling { get; private set; }
    [Tooltip("IsCrawling")]
    public string crawlStateName = "crawl anim";

    [Header("Deteccion suelo")]
    public Transform groundCheck;
    public float groundRadius = 0.2f;
    public LayerMask groundMask;

    [Header("Estado (Desmayado)")]
    public bool isKnockedOut = false;
    public float recoveryTime = 3f;

    [Header("Muerte / Respawn")]
    public float respawnDelay = 2f;

    [Header("Salto")]
    public float jumpForce;
    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 5f;
    public float maxFallSpeed = 25f;
    public float coyoteTime = 0.1f;
    public float jumpBufferTime = 0.1f;

    private bool jumpHeld;
    private float coyoteTimer;
    private float bufferTimer;

    private Rigidbody rb;
    private CapsuleCollider capsule;
    private Vector3 moveInput;
    [SerializeField] private bool isGrounded;
    private bool crawlHeld;

    // La rotacion se maneja con MoveRotation, la fisica no debe girar al bebe cuando esta de pie
    private const RigidbodyConstraints GroundedConstraints = RigidbodyConstraints.FreezeRotation;

    // Gateo: solo se achica el collider (el modelo NO se escala, asi la animacion no se deforma)
    private float standHeight;
    private Vector3 standCenter;
    private float crawlHeight;
    private Vector3 crawlCenter;

    // Checkpoint
    private Vector3 respawnPosition;
    private Quaternion respawnRotation;

    // Animacion (nombres iguales a los parametros del Animator Controller si o si chavales)
    private Animator animator;
    private static readonly int IsIdleHash = Animator.StringToHash("isIdle");
    private static readonly int IsRunningHash = Animator.StringToHash("isRunning");
    private static readonly int IsJumpingHash = Animator.StringToHash("isJumping");
    private static readonly int IsCrawlingHash = Animator.StringToHash("isCrawling");

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
        originalSpeed = moveSpeed;

        rb.constraints = GroundedConstraints;

        animator = GetComponentInChildren<Animator>();
        if (animator != null)
            animator.applyRootMotion = false;   // el movimiento lo maneja el Rigidbody, no la animacion

        // Medidas del collider de pie y gateando. La parte de abajo (los pies) queda fija.
        standHeight = capsule.height;
        standCenter = capsule.center;
        crawlHeight = Mathf.Max(standHeight * crawlHeightFactor, capsule.radius * 2f);  // una capsula no puede ser mas baja que su diametro
        float bottom = standCenter.y - standHeight * 0.5f;
        crawlCenter = new Vector3(standCenter.x, bottom + crawlHeight * 0.5f, standCenter.z);

        // Punto de reaparicion inicial = donde arranca el nivel
        SetCheckpoint();
    }

    void Update()
    {
        if (isKnockedOut) return;

        isGrounded = Physics.CheckSphere(groundCheck.position, groundRadius, groundMask);

        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Transform camTransform = Camera.main.transform;
        Vector3 camForward = camTransform.forward;
        Vector3 camRight = camTransform.right;

        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        moveInput = (camForward * z + camRight * x).normalized;

        crawlHeld = Input.GetKey(crawlKey);

        jumpHeld = Input.GetButton("Jump");

        // No se puede saltar gateando
        if (Input.GetButtonDown("Jump") && !IsCrawling)
            bufferTimer = jumpBufferTime;
        else
            bufferTimer -= Time.deltaTime;

        if (isGrounded && rb.linearVelocity.y <= 0.01f)
            coyoteTimer = coyoteTime;
        else
            coyoteTimer -= Time.deltaTime;

        UpdateAnimations();
    }

    void FixedUpdate()
    {
        if (isKnockedOut) return;

        HandleCrawl();

        float speed = moveSpeed * (IsCrawling ? crawlSpeedMultiplier : 1f);
        Vector3 targetVelocity = moveInput * speed;
        rb.linearVelocity = new Vector3(targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);

        if (moveInput != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveInput);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, turnSpeed * Time.fixedDeltaTime));
        }

        HandleJump();
    }

    // ---------------- ANIMACION ----------------

    void UpdateAnimations()
    {
        if (animator == null) return;

        bool jumping = !isGrounded;
        bool crawling = IsCrawling && isGrounded;           // en el aire manda la animacion de salto
        bool running = isGrounded && !IsCrawling && moveInput != Vector3.zero;
        bool idle = isGrounded && !IsCrawling && moveInput == Vector3.zero;

        animator.SetBool(IsCrawlingHash, crawling);
        animator.SetBool(IsJumpingHash, jumping);
        animator.SetBool(IsRunningHash, running);
        animator.SetBool(IsIdleHash, idle);

        bool inCrawlState = animator.GetCurrentAnimatorStateInfo(0).IsName(crawlStateName)
                    && !animator.IsInTransition(0);
        bool freeze = crawling && moveInput == Vector3.zero && inCrawlState;

        // Recordar si ya gateaste en movimiento desde que te agachaste
        if (crawling && moveInput != Vector3.zero) crawlMoved = true;
        if (!crawling) crawlMoved = false;

        if (freeze)
        {
            // La pose elegida solo se aplica si te agachaste quieto.
            // Si venias gateando, se queda en el frame actual.
            if (!crawlPoseSet && !crawlMoved)
                animator.Play(crawlStateName, 0, crawlPoseTime);

            crawlPoseSet = true;
            animator.speed = 0f;
        }
        else
        {
            crawlPoseSet = false;
            animator.speed = 1f;
        }
    }

        // ---------------- GATEO ----------------

        void HandleCrawl()
    {
        if (crawlHeld)
            SetCrawling(true);
        else if (IsCrawling && CanStandUp())   // si hay techo bajo, sigue gateando
            SetCrawling(false);
    }

    void SetCrawling(bool crawl)
    {
        if (crawl == IsCrawling) return;

        // Los pies quedan en el mismo lugar: solo cambia el alto y el centro del collider
        capsule.height = crawl ? crawlHeight : standHeight;
        capsule.center = crawl ? crawlCenter : standCenter;

        IsCrawling = crawl;
    }

    // Revisa si hay espacio libre justo encima de la cabeza del bebe gateando
    bool CanStandUp()
    {
        float s = transform.lossyScale.y;
        float crawlTop = (crawlCenter.y + crawlHeight * 0.5f) * s;
        float standTop = (standCenter.y + standHeight * 0.5f) * s;
        float extra = standTop - crawlTop;

        if (extra <= 0.01f) return true;

        Vector3 center = rb.position + Vector3.up * (crawlTop + extra * 0.5f);
        float horizontal = capsule.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.z) * 0.9f;
        Vector3 halfExtents = new Vector3(horizontal, Mathf.Max(0.01f, extra * 0.5f - 0.05f), horizontal);

        return !Physics.CheckBox(center, halfExtents, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
    }

    // ---------------- CHECKPOINT ----------------

    // Lo llama el Checkpoint al activarse (y Start para el punto inicial)
    public void SetCheckpoint()
    {
        respawnPosition = rb.position;
        respawnRotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
    }

    void Respawn()
    {
        DeathCounter.AddDeath();
        PlayerScore.ReiniciarPuntos();
        CancelInvoke(nameof(Recover));
        RestoreSpeed();

        // Vuelve parado
        SetCrawling(false);

        rb.constraints = GroundedConstraints;

        transform.SetPositionAndRotation(respawnPosition, respawnRotation);

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        moveInput = Vector3.zero;
        bufferTimer = 0f;
        coyoteTimer = 0f;

        isKnockedOut = false;
    }

    // ---------------- SALTO ----------------

    void HandleJump()
    {
        Vector3 v = rb.linearVelocity;

        if (bufferTimer > 0f && coyoteTimer > 0f)
        {
            v.y = jumpForce;
            bufferTimer = 0f;
            coyoteTimer = 0f;
        }

        if (v.y < 0f)
        {
            v.y += Physics.gravity.y * (fallMultiplier - 1f) * Time.fixedDeltaTime;
        }
        else if (v.y > 0f && !jumpHeld)
        {
            v.y += Physics.gravity.y * (lowJumpMultiplier - 1f) * Time.fixedDeltaTime;
        }

        if (v.y < -maxFallSpeed) v.y = -maxFallSpeed;

        rb.linearVelocity = v;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("win"))
        {
            SceneManager.LoadScene("Main Menu");
        }
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("win"))
        {
            SceneManager.LoadScene("Main Menu");
        }
    }

    public void HitAndFall(Vector3 impactDirection, float force)
    {
        if (isKnockedOut) return;

        isKnockedOut = true;

        rb.constraints = RigidbodyConstraints.None;

        rb.AddForce(impactDirection * force, ForceMode.Impulse);

        Invoke(nameof(Recover), recoveryTime);
    }

    void Recover()
    {
        isKnockedOut = false;

        // ARREGLO DEL GIRO
        rb.angularVelocity = Vector3.zero;

        transform.rotation = Quaternion.Euler(0, transform.eulerAngles.y, 0);

        rb.constraints = GroundedConstraints;
    }

    public void ChangeSpeed(float newSpeed)
    {
        moveSpeed = newSpeed;
    }

    public void RestoreSpeed()
    {
        moveSpeed = originalSpeed;
    }

    public void Die()
    {
        if (isKnockedOut) return;
        isKnockedOut = true;

        rb.constraints = RigidbodyConstraints.None;

        Invoke(nameof(Respawn), respawnDelay);
    }
}