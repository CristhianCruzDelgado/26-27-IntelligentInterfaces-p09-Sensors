using TMPro;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.InputSystem;

public class mostrar_valores : MonoBehaviour
{
    [SerializeField] private TMP_Text salida;
    private float intervalo = 0.2f;
    private const string PermisoPasos = "android.permission.ACTIVITY_RECOGNITION";
    private string texto;

    private void Start()
    {
        Screen.orientation = ScreenOrientation.Portrait;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        PedirPermisos();
        InvokeRepeating(nameof(Actualizar), 0f, intervalo);
    }

    private void Actualizar()
    {
        ActivarSensores();
        ActivarUbicacion();
        MostrarValores();
    }

    private void PedirPermisos()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            string[] permisos =
            {
                Permission.CoarseLocation,
                Permission.FineLocation,
                PermisoPasos
            };
            Permission.RequestUserPermissions(permisos);
        }
    }

    private bool TienePermiso(string permiso)
    {
        if (Application.platform != RuntimePlatform.Android)
        {
            return true;
        }

        return Permission.HasUserAuthorizedPermission(permiso);
    }

    private void ActivarSensores()
    {
        Activar(Accelerometer.current);
        Activar(UnityEngine.InputSystem.Gyroscope.current);
        Activar(GravitySensor.current);
        Activar(AttitudeSensor.current);
        Activar(LinearAccelerationSensor.current);
        Activar(MagneticFieldSensor.current);
        Activar(LightSensor.current);
        Activar(PressureSensor.current);
        Activar(ProximitySensor.current);
        Activar(HumiditySensor.current);
        Activar(AmbientTemperatureSensor.current);

        if (TienePermiso(PermisoPasos))
        {
            Activar(StepCounter.current);
        }
    }

    private void Activar(InputDevice sensor)
    {
        if (sensor != null && !sensor.enabled)
        {
            InputSystem.EnableDevice(sensor);
        }
    }

    private void ActivarUbicacion()
    {
        bool apagada = Input.location.status == LocationServiceStatus.Stopped ||
                       Input.location.status == LocationServiceStatus.Failed;

        if (apagada && TienePermiso(Permission.FineLocation))
        {
            Input.location.Start();
            Input.compass.enabled = true;
        }
    }

    private void MostrarValores()
    {
        texto = "";

        MostrarAcelerometro();
        MostrarGiroscopio();
        MostrarGravedad();
        MostrarActitud();
        MostrarAceleracionLineal();
        MostrarCampoMagnetico();
        MostrarLuz();
        MostrarPresion();
        MostrarProximidad();
        MostrarHumedad();
        MostrarTemperatura();
        MostrarPasos();
        MostrarBrujulaYGPS();

        salida.text = texto;
    }

    private void Escribir(string titulo, string valor)
    {
        texto += "<b>" + titulo + "</b>\n";
        texto += valor + "\n";
    }

    private string TextoVector(Vector3 v)
    {
        return "X " + v.x.ToString("F2") +
               "   Y " + v.y.ToString("F2") +
               "   Z " + v.z.ToString("F2");
    }

    private void MostrarAcelerometro()
    {
        string valor = "No disponible";

        if (Accelerometer.current != null)
        {
            valor = TextoVector(Accelerometer.current.acceleration.ReadValue());
        }

        Escribir("Acelerómetro (g)", valor);
    }

    private void MostrarGiroscopio()
    {
        string valor = "No disponible";

        if (UnityEngine.InputSystem.Gyroscope.current != null)
        {
            valor = TextoVector(UnityEngine.InputSystem.Gyroscope.current.angularVelocity.ReadValue());
        }

        Escribir("Giroscopio (rad/s)", valor);
    }

    private void MostrarGravedad()
    {
        string valor = "No disponible";

        if (GravitySensor.current != null)
        {
            valor = TextoVector(GravitySensor.current.gravity.ReadValue());
        }

        Escribir("Gravedad (g)", valor);
    }

    private void MostrarActitud()
    {
        string valor = "No disponible";

        if (AttitudeSensor.current != null)
        {
            Quaternion q = AttitudeSensor.current.attitude.ReadValue();

            valor = "(" + q.x.ToString("F2") + ", " + q.y.ToString("F2") + ", " +
                    q.z.ToString("F2") + ", " + q.w.ToString("F2") + ")\n" +
                    TextoVector(q.eulerAngles); // los mismos datos en grados
        }

        Escribir("Actitud (cuaternión / Euler)", valor);
    }

    private void MostrarAceleracionLineal()
    {
        string valor = "No disponible";

        if (LinearAccelerationSensor.current != null)
        {
            valor = TextoVector(LinearAccelerationSensor.current.acceleration.ReadValue());
        }

        Escribir("Aceleración lineal (g)", valor);
    }

    private void MostrarCampoMagnetico()
    {
        string valor = "No disponible";

        if (MagneticFieldSensor.current != null)
        {
            valor = TextoVector(MagneticFieldSensor.current.magneticField.ReadValue());
        }

        Escribir("Campo magnético (µT)", valor);
    }

    private void MostrarLuz()
    {
        string valor = "No disponible";

        if (LightSensor.current != null)
        {
            valor = LightSensor.current.lightLevel.ReadValue().ToString("F1");
        }

        Escribir("Luz (lux)", valor);
    }

    private void MostrarPresion()
    {
        string valor = "No disponible";

        if (PressureSensor.current != null)
        {
            valor = PressureSensor.current.atmosphericPressure.ReadValue().ToString("F2");
        }

        Escribir("Presión (hPa)", valor);
    }

    private void MostrarProximidad()
    {
        string valor = "No disponible";

        if (ProximitySensor.current != null)
        {
            valor = ProximitySensor.current.distance.ReadValue().ToString("F1");
        }

        Escribir("Proximidad (cm)", valor);
    }

    private void MostrarHumedad()
    {
        string valor = "No disponible";

        if (HumiditySensor.current != null)
        {
            valor = HumiditySensor.current.relativeHumidity.ReadValue().ToString("F1");
        }

        Escribir("Humedad relativa (%)", valor);
    }

    private void MostrarTemperatura()
    {
        string valor = "No disponible";

        if (AmbientTemperatureSensor.current != null)
        {
            valor = AmbientTemperatureSensor.current.ambientTemperature.ReadValue().ToString("F1");
        }

        Escribir("Temperatura ambiente (°C)", valor);
    }

    private void MostrarPasos()
    {
        string valor = "No disponible";

        if (StepCounter.current != null)
        {
            if (TienePermiso(PermisoPasos))
            {
                valor = StepCounter.current.stepCounter.ReadValue().ToString();
            }
            else
            {
                valor = "Sin permiso";
            }
        }

        Escribir("Contador de pasos", valor);
    }

    private void MostrarBrujulaYGPS()
    {
        if (Input.location.status != LocationServiceStatus.Running)
        {
            Escribir("Brújula y GPS", "Esperando ubicación (" + Input.location.status + ")");
            return;
        }

        LocationInfo gps = Input.location.lastData;

        Escribir("Brújula (° respecto al norte geográfico)",
                 Input.compass.trueHeading.ToString("F1"));

        Escribir("GPS (latitud, longitud, altitud)",
                 gps.latitude.ToString("F6") + ", " +
                 gps.longitude.ToString("F6") + ", " +
                 gps.altitude.ToString("F1") + " m");
    }

    private void OnDestroy()
    {
        Input.compass.enabled = false;
        Input.location.Stop();
    }
}
