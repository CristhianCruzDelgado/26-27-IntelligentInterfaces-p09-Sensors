using UnityEngine;
using UnityEngine.Android;

public class mirar_norte : MonoBehaviour
{
    [SerializeField] private Animator animator;
    private Quaternion objetivo;
    private float suavizado = 5f;

    private void Start()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        PedirPermisos();

        animator = mover_personaje.BuscarAnimator(transform);
        animator.applyRootMotion = false;
        Input.compass.enabled = true;
        animator.Play("Idle");

        objetivo = transform.rotation;
    }

    private void Update()
    {
        ActivarUbicacion();
        CalcularNorte();
        Girar();
    }

    private void PedirPermisos()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            string[] permisos =
            {
                Permission.CoarseLocation,
                Permission.FineLocation
            };
            Permission.RequestUserPermissions(permisos);
        }
    }

    private bool TienePermiso()
    {
        if (Application.platform != RuntimePlatform.Android)
        {
            return true;
        }

        return Permission.HasUserAuthorizedPermission(Permission.FineLocation);
    }

    private void ActivarUbicacion()
    {
        bool apagada = Input.location.status == LocationServiceStatus.Stopped ||
                       Input.location.status == LocationServiceStatus.Failed;

        if (apagada && TienePermiso())
        {
            Input.location.Start();
            Input.compass.enabled = true;
        }
    }

    private void CalcularNorte()
    {
        if (Input.location.status == LocationServiceStatus.Running)
        {
            // trueHeading ya se mide respecto a la parte superior de la pantalla en la
            // orientacion actual (LandscapeLeft), asi que se usa tal cual.
            objetivo = Quaternion.Euler(0f, -Input.compass.trueHeading, 0f);
        }
    }

    private void Girar()
    {
        transform.rotation = Quaternion.Slerp(transform.rotation, objetivo, suavizado * Time.deltaTime);
    }
}