using UnityEngine;

public class mover_personaje : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Transform camara;
    private float velocidadMaxima = 4f;
    private float zonaMuerta = 0.1f;
    private float inclinacionNeutra = -0.5f;
    private float latitudMinima = -90f;
    private float latitudMaxima = 90f;
    private float longitudMinima = -180f;
    private float longitudMaxima = 180f;
    private float segundosParaMorir = 5f;
    private float umbralSalto = 0.8f;
    private bool dentroDeZona = false;
    private bool muerto = false;
    private float tiempoFuera = 0f;
    private float siguienteSalto = 0f;
    private Vector3 gravedad;
    private Vector3 distanciaCamara;

    private void Start()
    {
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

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
            lateral = AplicarZonaMuerta(Input.acceleration.x);
            avance = AplicarZonaMuerta(-(Input.acceleration.z - inclinacionNeutra));
        }

        Vector3 movimiento = new Vector3(lateral, 0f, avance);
        movimiento = Vector3.ClampMagnitude(movimiento, 1f);

        transform.Translate(movimiento * velocidadMaxima * Time.deltaTime);

        animator.SetFloat("Velocidad", movimiento.magnitude);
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
        bool toque = Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began;

        if (toque && !muerto)
        {
            animator.SetTrigger("Attack");
        }
    }
}