using UnityEngine;
using UnityEngine.InputSystem;

public class mover_personaje : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Transform camara;
    private float velocidadMaxima = 4f;
    private float zonaMuerta = 0.1f;
    private float inclinacionNeutra = -0.5f;
    [SerializeField] private float latitudMinima = -90f;
    [SerializeField] private float latitudMaxima = 90f;
    [SerializeField] private float longitudMinima = -180f;
    [SerializeField] private float longitudMaxima = 180f;
    [SerializeField] private float segundosParaMorir = 5f;
    [SerializeField] private float umbralSalto = 0.8f;
    private bool dentroDeZona = false;
    private bool muerto = false;
    private float tiempoFuera = 0f;
    private float siguienteSalto = 0f;
    private Vector3 gravedad;
    private Vector3 distanciaCamara;

    private void Awake()
    {
        // El modelo hijo (Player-URP) trae los scripts de control del paquete RFA
        // (Movement + CharacterController, Aiming, Combat...). Pisan la posicion y la
        // rotacion que ponemos en "Personaje", asi que los desactivamos.
        foreach (MonoBehaviour script in GetComponentsInChildren<MonoBehaviour>())
        {
            if (script.GetType().Namespace == "Retro.ThirdPersonCharacter")
            {
                script.enabled = false;
            }
        }

        CharacterController controlador = GetComponentInChildren<CharacterController>();
        if (controlador != null)
        {
            controlador.enabled = false;
        }

        // El Animator que mueve el modelo es el de Player-URP (tiene Avatar y controlador).
        // El de "Personaje" no tiene Avatar y no anima nada, asi que se desactiva.
        // El del FBX (RFA_Model) tiene Avatar pero no controlador: se ignora.
        animator = BuscarAnimator(transform);
        Animator propio = GetComponent<Animator>();
        if (propio != null && propio != animator)
        {
            propio.enabled = false;
        }
    }

    public static Animator BuscarAnimator(Transform raiz)
    {
        foreach (Animator candidato in raiz.GetComponentsInChildren<Animator>())
        {
            if (candidato.avatar != null && candidato.runtimeAnimatorController != null)
            {
                return candidato;
            }
        }
        return raiz.GetComponentInChildren<Animator>();
    }

    private void Start()
    {

        if (camara != null)
        {
            distanciaCamara = camara.position - transform.position;
        }

        gravedad = Input.acceleration;
    }

    private void Update()
    {
        ComprobarZona();
        ComprobarSalto();
        ComprobarAtaque();
        Mover();
    }

    private void LateUpdate()
    {
        if (camara != null)
        {
            camara.position = transform.position + distanciaCamara;
        }
    }

    private void ComprobarZona()
    {
        if (Input.location.status != LocationServiceStatus.Running)
        {
            dentroDeZona = false;
            return;
        }

        LocationInfo posicion = Input.location.lastData;

        dentroDeZona = posicion.latitude >= latitudMinima &&
                       posicion.latitude <= latitudMaxima &&
                       posicion.longitude >= longitudMinima &&
                       posicion.longitude <= longitudMaxima;

        if (dentroDeZona)
        {
            tiempoFuera = 0f;

            if (muerto)
            {
                Revivir();
            }
        }
        else
        {
            tiempoFuera += Time.deltaTime;

            if (!muerto && tiempoFuera > segundosParaMorir)
            {
                Morir();
            }
        }
    }

    private void Morir()
    {
        muerto = true;
        animator.ResetTrigger("Attack");
        animator.ResetTrigger("Jump");
        animator.SetTrigger("Death");
    }

    private void Revivir()
    {
        muerto = false;
        animator.ResetTrigger("Death");
        animator.Play("Idle", 0, 0f);
    }

    private void Mover()
    {
        float lateral = 0f;
        float avance = 0f;

        if (dentroDeZona)
        {
            // Input.acceleration va en ejes del movil en vertical. En LandscapeLeft
            // el eje x de la pantalla corresponde al -y del dispositivo.
            lateral = AplicarZonaMuerta(-Input.acceleration.y);
            avance = AplicarZonaMuerta(-(Input.acceleration.z - inclinacionNeutra));
        }

        Vector3 movimiento = new Vector3(lateral, 0f, avance);
        movimiento = Vector3.ClampMagnitude(movimiento, 1f);

        transform.Translate(movimiento * velocidadMaxima * Time.deltaTime);

        animator.SetFloat("InputX", movimiento.x);
        animator.SetFloat("InputY", movimiento.z);
    }

    private float AplicarZonaMuerta(float valor)
    {
        if (Mathf.Abs(valor) < zonaMuerta)
        {
            return 0f;
        }

        return valor;
    }

    private void ComprobarSalto()
    {
        gravedad = Vector3.Lerp(gravedad, Input.acceleration, 2f * Time.deltaTime);

        float tiron = Vector3.Dot(Input.acceleration - gravedad, gravedad.normalized);

        if (Time.time < siguienteSalto)
        {
            return;
        }

        if (tiron > umbralSalto && dentroDeZona)
        {
            animator.SetTrigger("Jump");
            siguienteSalto = Time.time + 1f;
        }
        else if (tiron < -umbralSalto)
        {
            siguienteSalto = Time.time + 0.5f;
        }
    }

    private void ComprobarAtaque()
    {
        // Con el Input System activo, Input.GetTouch puede no recibir los toques:
        // se lee la pantalla tactil del Input System y, como respaldo, el clic
        // (Android convierte el toque en clic y sirve tambien en el editor).
        bool toque = (Touchscreen.current != null &&
                      Touchscreen.current.primaryTouch.press.wasPressedThisFrame) ||
                     Input.GetMouseButtonDown(0);

        if (toque && !muerto)
        {
            animator.SetTrigger("Attack");
        }
    }
}