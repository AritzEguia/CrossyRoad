using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private GameInput inputActions;
    private Vector2 moveInput;
    private bool isMoving;
    private Transform barcoActual;
    private Transform padreOriginal;
    private GameObject Player;

    [SerializeField] private float moveDistance = 1f; // Distancia de cada salto
    public float duracion = 0.5f;
    public float distanciaDeteccion = 2f;
    public LayerMask capaCuadrados;
    [SerializeField] private LayerMask CapasObstaculos = ~0; // Capas que bloquean (por defecto todas)
    [SerializeField][Range(0.1f, 1f)] private float TamañoCollider = 0.9f; // Reduce un poco la caja para no chocar con suelo/paredes pegadas
    public Vector3 centroCuadradoSiguiente;
    public bool cuadradoDetectado;
    public AudioSource audioSource;

    private Collider playerCollider;

    void Awake()
    {
        inputActions = new GameInput();
        playerCollider = GetComponentInChildren<Collider>();
    }
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
    }
    public void Update()
    {
        Vector3 direccion = transform.up;
        DetectarYGuardarCentro(direccion);
    }
    //Ejecuta el codigo cuando se inicia el juego
    void OnEnable()
    {
        inputActions.Player.Move.performed += OnMovePerformed; //Avisa cuando se aprieta la tecla
        inputActions.Player.Move.canceled += OnMoveCanceled; //Cuando se suelta
        inputActions.Player.Enable();
    }

    //Cuando el jugador muere se para todo
    void OnDisable()
    {
        inputActions.Player.Move.performed -= OnMovePerformed;
        inputActions.Player.Move.canceled -= OnMoveCanceled;
        inputActions.Player.Disable();
    }
    public bool DetectarYGuardarCentro(Vector3 direccion)
    {
        Vector3 origen = transform.position + new Vector3(0f, 0f, 2f);
        Debug.DrawRay(origen, direccion * distanciaDeteccion, Color.red);
        if (Physics.Raycast(origen, direccion.normalized, out RaycastHit hit, distanciaDeteccion, capaCuadrados))
        {
            centroCuadradoSiguiente = hit.collider.bounds.center;
            cuadradoDetectado = true;
            return true;
        }

        cuadradoDetectado = false;
        return false;
    }
    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        if (MenuDePausa.juegoPausado) return;

        moveInput = context.ReadValue<Vector2>();

        //Pa que no puedas usar dos teclas a la vez
        if (!isMoving)
        {
            ProcessMovement();
        }
    }

    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        moveInput = Vector2.zero;
    }

    private void ProcessMovement()
    {
        //Decide a dnd se mueve
        Vector3 targetDirection = Vector3.zero;

        if (Mathf.Abs(moveInput.x) > Mathf.Abs(moveInput.y))
        {
            targetDirection = moveInput.x > 0 ? Vector3.right : Vector3.left;
        }
        else if (Mathf.Abs(moveInput.y) > Mathf.Abs(moveInput.x))
        {
            targetDirection = moveInput.y > 0 ? Vector3.forward : Vector3.back;
        }

        if (targetDirection != Vector3.zero)
        {
            isMoving = true;

            DontDestroyOnLoad(audioSource.gameObject);
            audioSource.Play();

            // Rota al jugador (aunque no pueda avanzar, mira hacia donde lo intenta)
            transform.rotation = Quaternion.LookRotation(targetDirection);

            // Si hay un collider SIN trigger en la casilla de destino, no se mueve
            if (IsBlocked(targetDirection))
            {
                isMoving = false;
                return;
            }


            // Mueve al jugador en 3D
            StartCoroutine(Animacion(transform.position, transform.position += targetDirection * moveDistance, duracion));
        }
    }
    private IEnumerator Animacion(Vector3 inicio, Vector3 final, float tiempoTotal)
    {
        float tiempoTranscurrido = 0f;
        Debug.LogError(final);
        while (tiempoTranscurrido < tiempoTotal)
        {
            tiempoTranscurrido += Time.deltaTime;
            float t = tiempoTranscurrido / tiempoTotal;
            transform.position = Vector3.Lerp(inicio, final, t);
            yield return null;
        }
        isMoving = false;
    }
    private bool IsBlocked(Vector3 direction)
    {
        Bounds limites = playerCollider != null
            ? playerCollider.bounds
            : new Bounds(transform.position, Vector3.one);

        Vector3 centro = limites.center + direction * moveDistance;
        Vector3 halfExtents = limites.extents * TamañoCollider;

        Collider[] hits = Physics.OverlapBox(
            centro,
            halfExtents,
            Quaternion.identity,
            CapasObstaculos,
            QueryTriggerInteraction.Ignore); // Ignora los triggers

        foreach (Collider hit in hits)
        {
            // Ignora los colliders del propio jugador
            if (hit.transform.IsChildOf(transform)) continue;
            Debug.Log($"Bloqueado por: {hit.name} (isTrigger: {hit.isTrigger})", hit);
            return true;
        }

        return false;
    }

}