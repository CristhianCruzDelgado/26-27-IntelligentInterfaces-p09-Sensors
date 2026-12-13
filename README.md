# Sensors in Unity3D: Compass, Accelerometer and GPS

This report documents the implementation of an academic Unity3D application
for Android that reads the sensors of a mobile device. The project has two
parts: a UI that shows the values of every sensor available on the phone, and
a character, that is controlled with the device sensors. The compass keeps it 
facing north, the accelerometer moves it, the GPS limits the area in which it 
can move, and touches and vertical shakes of the phone trigger its actions.

## Objective

The practice requires building an Android APK in which:

- **Sensor UI:** the values of all the sensors available on the device are
  shown on screen, and a measurement is recorded in the laboratory and in the
  garden of the ESIT.
- **Look north:** the character always faces north using the device compass
  (`Input.compass.trueHeading`, after calling `Input.location.Start()` and
  setting `Input.compass.enabled = true`), even when the user turns around.
  The rotation is smoothed with `Quaternion.Slerp` and corresponds to the
  `ScreenOrientation.LandscapeLeft` orientation. While the character only
  turns, it stays in **Idle**.
- **Accelerometer movement:** the character moves with a speed proportional to
  the tilt of the device. Tilting forward/backward moves it along the Z axis
  (with the sensor value inverted) and tilting sideways moves it laterally
  without stopping looking north. A dead zone (`|value| < 0.1`) filters small
  vibrations.
- **GPS area:** the position is read from `Input.location.lastData`. If the
  device leaves a valid latitude/longitude range, the accelerometer is ignored
  and the character goes to **Idle**; if it stays outside for more than a
  number of seconds, **Death** is played. When it comes back, the character is
  restarted in **Idle**.
- **Actions:** **Attack** is triggered by touching the screen, and **Jump** by
  a sharp upward acceleration peak with a configurable threshold. Both are
  `Trigger` parameters of the Animator and return to the movement state when
  they finish.

## System Architecture and Component Configuration

### Scene Hierarchy Overview

```text
SampleScene
├── Main Camera          (follows the character)
├── Directional Light
├── Global Volume
├── Plane                (tablero: chessboard floor)
├── Canvas
│   └── Text (TMP)       (sensor values)
├── EventSystem
├── GameObject           (mostrar_valores)
└── Personaje            (mirar_norte, mover_personaje)
    └── Player-URP       (character model and its Animator)
```

## Scripts

The scripts are located in `./unity-project/Assets` (a copy of the main ones
is also available in `./scripts`).

### mostrar_valores.cs

`mostrar_valores.cs` writes the value of every sensor in the `Text (TMP)`
element of the canvas, refreshing it every 0.2 seconds with `InvokeRepeating`:

- In `Start`, it requests the location and activity recognition (step
  counter) permissions on Android.
- In each refresh, it enables the sensors of the Input System
  (`Accelerometer`, `Gyroscope`, `GravitySensor`, `AttitudeSensor`,
  `LinearAccelerationSensor`, `MagneticFieldSensor`, `LightSensor`,
  `PressureSensor`, `ProximitySensor`, `HumiditySensor`,
  `AmbientTemperatureSensor` and `StepCounter`) and starts the location
  service and the compass.
- Each sensor is printed with its unit. If the device does not include a
  sensor, `No disponible` is shown instead. The compass heading and the GPS
  position are shown once the location service is running.

### mirar_norte.cs

`mirar_norte.cs` keeps the character facing north:

- In `Start`, it sets `Screen.orientation = ScreenOrientation.LandscapeLeft`,
  requests the location permissions, enables the compass and leaves the
  character in Idle.
- In `Update`, it starts `Input.location` and `Input.compass` once the
  permission is granted. When the location service is running, the target
  rotation is `Quaternion.Euler(0, -Input.compass.trueHeading, 0)`: if the
  device points `h` degrees east of north, north is `-h` degrees from the
  point of view of the user.
- The rotation is applied with
  `Quaternion.Slerp(transform.rotation, objetivo, suavizado * Time.deltaTime)`,
  so the character turns smoothly instead of jumping. Turning does not change
  the movement parameters of the Animator, so the character stays in Idle.

### mover_personaje.cs

`mover_personaje.cs` implements the movement, the GPS area and the actions:

- **Setup (`Awake`):** disables the RFA control scripts and the
  `CharacterController` of the model and selects the `Animator` that has both
  an Avatar and a controller (the one of `Player-URP`).
- **Movement (`Mover`):** reads `Input.acceleration`. The forward value is
  `-(z - inclinacionNeutra)`, inverted because the sensor coordinates belong to
  the device and not to the character, and measured from a comfortable neutral
  tilt. The lateral value is the horizontal axis of the screen in landscape.
  Both go through `AplicarZonaMuerta`, which returns 0 when `|value| < 0.1`,
  and the resulting vector is clamped to length 1 and multiplied by the
  maximum speed, so the speed is proportional to the tilt. The vector is also
  sent to the `InputX` / `InputY` parameters of the Animator.
- **GPS area (`ComprobarZona`):** compares `Input.location.lastData` with the
  latitude and longitude range configured in the Inspector. Outside the range,
  the accelerometer is ignored (Idle) and a timer is increased; after
  `segundosParaMorir` seconds the `Death` trigger is set. Coming back into the
  range restarts the character in Idle.
- **Jump (`ComprobarSalto`):** estimates gravity with a low-pass filter
  (`Vector3.Lerp`) and projects the current acceleration minus gravity on the
  gravity direction. If the peak exceeds `umbralSalto` (configurable in the
  Inspector), the `Jump` trigger is set, with a short cooldown to avoid
  repeated jumps.
- **Attack (`ComprobarAtaque`):** sets the `Attack` trigger when the screen is
  touched (`Touchscreen.current.primaryTouch`), with the mouse click as a
  fallback for the editor.

## Sensor Measurements

The practice was completed at home, so it was not possible to take separate
measurements in the laboratory and in the garden of the ESIT. The values below
were recorded with the phone lying still on a table and are visible in the
demo video.

| Sensor | Value |
| :--- | :--- |
| Accelerometer (g) | X -0.03, Y -0.08, Z -1.00 |
| Gyroscope (rad/s) | X 0.04, Y 0.02, Z 0.08 |
| Gravity (g) | X -0.04, Y -0.07, Z -1.00 |
| Attitude (quaternion) | (0.02, 0.03, 0.98, 0.17) |
| Attitude (Euler, °) | X 356.70, Y 3.42, Z 160.34 |
| Linear acceleration (g) | X 0.01, Y -0.01, Z 0.00 |
| Magnetic field (µT) | X 9.06, Y -28.38, Z -20.04 |
| Light (lux) | 0.0 |
| Pressure (hPa) | Not available |
| Proximity (cm) | 5.0 |
| Relative humidity (%) | Not available |
| Ambient temperature (°C) | Not available |
| Step counter | 13589 |
| Compass (° from geographic north) | 195.7 |
| GPS (latitude, longitude, altitude) | ≈ 28.51, -16.30, ≈ 640 m |

The accelerometer and the gravity sensor measure about -1 g on the Z axis
because the phone is lying face up, and the linear acceleration is close to 0
because it is not moving. The step counter is the number of steps since the
last reboot of the phone. The device does not include pressure, humidity or
ambient temperature sensors. The GPS position is rounded on purpose.

## System Testing

The application was built as an Android APK and tested on a mobile device. The
following behaviors were verified:

- [x] The values of all the available sensors are shown on screen.
- [x] The character moves when the device is tilted, with a speed proportional
  to the tilt, and stays still inside the dead zone.
- [x] The character attacks when the screen is touched.
- [x] The character jumps when the device is moved sharply upwards.
- [x] After the user turns around a full circle, the character still faces
  north.

The final build is available in `./apks/sensors-4.apk`.

## Demo

Sensor values, movement, attack, jump and a full turn of the user while the
character keeps facing north: [video-1.mp4](./videos/video-1.mp4)

## Other Information

This code was developed by
* [Cristhian Adoney Cruz Delgado](https://github.com/CristhianCruzDelgado)

Contact emails
* <alu0101648293@ull.edu.es>

This code was designed for Intelligent Interfaces, \
signature of the Computer Engineering degree, \
that is studied at the Universidad de La Laguna.

_18 December 2026_
