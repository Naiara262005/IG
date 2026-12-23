using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Controlador en primera persona compatible con el New Input System de Unity 6.
[RequireComponent(typeof(CharacterController))]
public class JugadorPrimeraPersona : MonoBehaviour
{
    public Transform camaraTransform;
    public float velocidadMovimiento = 3.8f;
    public float sensibilidadRaton = 0.14f;
    public float sensibilidadTactil = 0.22f;
    public float limitePitch = 80f;
    public float gravedad = -18f;

    [HideInInspector] public Vector2 entradaMovimientoMovil;

    public bool ControlActivo { get; private set; } = true;
    public bool EnVisor { get; private set; }
    public bool ModoMovil => Application.isMobilePlatform || entradaMovimientoMovil.sqrMagnitude > 0.0001f || deltaMiradaMovil.sqrMagnitude > 0.0001f;
    public bool CursorBloqueado => Application.isMobilePlatform || Cursor.lockState == CursorLockMode.Locked;

    CharacterController controlador;
    float pitchActual;
    float velocidadVertical;
    Vector2 deltaMiradaMovil;

    void Awake()
    {
        controlador = GetComponent<CharacterController>();
        if (camaraTransform == null && Camera.main != null)
            camaraTransform = Camera.main.transform;
    }

    void Start()
    {
        BloquearCursor(true);
    }

    void Update()
    {
        if (!ControlActivo || EnVisor) return;

        if (!Application.isMobilePlatform)
            GestionarCursor();

        if (Cursor.lockState == CursorLockMode.Locked || Application.isMobilePlatform || deltaMiradaMovil.sqrMagnitude > 0.0001f)
            ActualizarRotacion();

        ActualizarMovimiento();
    }

    public void AcumularMiradaMovil(Vector2 delta)
    {
        deltaMiradaMovil += delta;
    }

    public void EstablecerControlActivo(bool activo)
    {
        ControlActivo = activo;
        EnVisor = false;
        deltaMiradaMovil = Vector2.zero;
        entradaMovimientoMovil = Vector2.zero;
        BloquearCursor(activo);
    }

    public void EstablecerEnVisor(bool enVisor)
    {
        EnVisor = enVisor;
        if (enVisor)
        {
            deltaMiradaMovil = Vector2.zero;
            entradaMovimientoMovil = Vector2.zero;
        }
        else if (ControlActivo)
        {
            BloquearCursor(true);
        }
    }

    public void BloquearCursor(bool bloquear)
    {
        if (Application.isMobilePlatform)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }
        Cursor.lockState = bloquear ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !bloquear;
    }

    void GestionarCursor()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard teclado = Keyboard.current;
        Mouse raton = Mouse.current;
        if (teclado != null && teclado.escapeKey.wasPressedThisFrame)
            BloquearCursor(false);
        else if (Cursor.lockState != CursorLockMode.Locked &&
                 raton != null && raton.leftButton.wasPressedThisFrame &&
                 (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject()))
            BloquearCursor(true);
#else
        if (Input.GetKeyDown(KeyCode.Escape))
            BloquearCursor(false);
        else if (Cursor.lockState != CursorLockMode.Locked &&
                 Input.GetMouseButtonDown(0) &&
                 (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject()))
            BloquearCursor(true);
#endif
    }

    void ActualizarRotacion()
    {
        Vector2 delta;
        if (Application.isMobilePlatform || deltaMiradaMovil.sqrMagnitude > 0.0001f)
        {
            delta = deltaMiradaMovil * sensibilidadTactil;
            deltaMiradaMovil = Vector2.zero;
        }
        else
        {
            delta = LeerDeltaRaton() * sensibilidadRaton;
        }

        float yaw = delta.x;
        pitchActual = Mathf.Clamp(pitchActual - delta.y, -limitePitch, limitePitch);

        transform.Rotate(0f, yaw, 0f);
        if (camaraTransform != null)
            camaraTransform.localRotation = Quaternion.Euler(pitchActual, 0f, 0f);
    }

    void ActualizarMovimiento()
    {
        Vector2 entrada = LeerEntradaMovimiento() + entradaMovimientoMovil;
        Vector3 direccion = (transform.right * entrada.x + transform.forward * entrada.y);
        if (direccion.sqrMagnitude > 1f) direccion.Normalize();

        if (controlador.isGrounded && velocidadVertical < 0f)
            velocidadVertical = -2f;
        velocidadVertical += gravedad * Time.deltaTime;

        Vector3 movimiento = direccion * velocidadMovimiento;
        movimiento.y = velocidadVertical;
        controlador.Move(movimiento * Time.deltaTime);
    }

    static Vector2 LeerEntradaMovimiento()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard teclado = Keyboard.current;
        if (teclado == null) return Vector2.zero;

        float x = 0f;
        float y = 0f;
        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) x -= 1f;
        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) x += 1f;
        if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed) y -= 1f;
        if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed) y += 1f;
        return new Vector2(x, y);
#else
        return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
    }

    Vector2 LeerDeltaRaton()
    {
#if ENABLE_INPUT_SYSTEM
        Mouse raton = Mouse.current;
        return raton != null ? raton.delta.ReadValue() : Vector2.zero;
#else
        return new Vector2(Input.GetAxis("Mouse X") * 12f, Input.GetAxis("Mouse Y") * 12f);
#endif
    }
}
