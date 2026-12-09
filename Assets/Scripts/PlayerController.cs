using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento y Rotacion")]
    public float originalSpeed = 8f;
    public float moveSpeed = 8f;

    public float turnSpeed = 10f;

    [Header("Ragdoll")]
    public Transform ragdollHips;        // arrastrá mixamorig:Hips
    private Rigidbody[] ragdollBodies;
    private Collider[] ragdollColliders;
    private Collider[] mainColliders;    // capsula y box de la raiz
    [Tooltip("Multiplicador extra para el empuje en ragdoll. Subilo si el bebe sale flojo")]
    public float ragdollForceMultiplier = 1f;
    [Tooltip("Velocidad maxima con la que puede salir disparado en ragdoll")]
    public float maxRagdollSpeed = 20f;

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
    public bool IsDead { get; private set; }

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

        InitRagdoll();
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
        IsDead = false;

        DeathCounter.AddDeath();
        PlayerScore.ReiniciarPuntos();
        CancelInvoke(nameof(Recover));
        RestoreSpeed();

        // Vuelve parado
        SetCrawling(false);

        rb.constraints = GroundedConstraints;

        SetRagdoll(false);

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

    // ---------------- RAGDOLL ----------------
    void InitRagdoll()
    {
        // Solo los de los huesos (el de la raiz es rb)
        var bodies = new System.Collections.Generic.List<Rigidbody>();
        foreach (var b in GetComponentsInChildren<Rigidbody>())
            if (b != rb) bodies.Add(b);
        ragdollBodies = bodies.ToArray();
        foreach (var b in ragdollBodies)
        {
            b.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            b.maxDepenetrationVelocity = 5f;   // si queda metido en algo, lo saca suave y no lo dispara
            b.solverIterations = 10;
        }

        var cols = new System.Collections.Generic.List<Collider>();
        foreach (var b in ragdollBodies)
            cols.AddRange(b.GetComponents<Collider>());
        ragdollColliders = cols.ToArray();

        mainColliders = GetComponents<Collider>();
        SetRagdoll(false);
    }

    void SetRagdoll(bool on)
    {
        if (animator != null) animator.enabled = !on;

        foreach (var c in mainColliders) c.enabled = !on;
        foreach (var c in ragdollColliders) c.enabled = on;
        foreach (var b in ragdollBodies) b.isKinematic = !on;

        rb.isKinematic = on;   // la raiz se queda quieta mientras los huesos vuelan
    }

    // ---------------- COLISIONES ----------------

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
        if (isKnockedOut || IsDead) return;
        isKnockedOut = true;

        Vector3 vel = rb.linearVelocity;     // guardar antes de pasar a kinematic
        SetRagdoll(true);

        // impulso (masa * velocidad) -> cambio de velocidad
        Vector3 push = impactDirection * (force / rb.mass) * ragdollForceMultiplier;
        Vector3 launch = Vector3.ClampMagnitude(vel + push, maxRagdollSpeed);

        foreach (var b in ragdollBodies)
            b.linearVelocity = launch;

        Invoke(nameof(Recover), recoveryTime);
    }

    void Recover()
    {
        // Pararse donde quedaron las caderas, sobre el piso
        Vector3 p = ragdollHips.position;
        if (Physics.Raycast(p + Vector3.up, Vector3.down, out RaycastHit hit, 5f, groundMask))
            p = hit.point;

        float yaw = ragdollHips.eulerAngles.y;

        SetRagdoll(false);
        transform.SetPositionAndRotation(p, Quaternion.Euler(0f, yaw, 0f));

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.constraints = GroundedConstraints;
        isKnockedOut = false;

        if (ragdollHips.position.y < -20f)
        {
            Die();   // se cayo del mapa: respawn en el ultimo checkpoint
            return;
        }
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
        if (IsDead) return;       // evita que varios colliders/huesos maten dos veces
        IsDead = true;

        // Si ya estaba en ragdoll (golpeado), no se vuelve a activar ni se pisa su velocidad
        if (!isKnockedOut)
        {
            isKnockedOut = true;

            Vector3 vel = rb.linearVelocity;
            SetRagdoll(true);
            foreach (var b in ragdollBodies) b.linearVelocity = vel;
        }

        // Importante: cancelar el Recover pendiente, si no se para estando muerto
        CancelInvoke(nameof(Recover));
        Invoke(nameof(Respawn), respawnDelay);
    }
}