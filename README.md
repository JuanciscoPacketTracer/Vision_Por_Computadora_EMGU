# Vision_Por_Computadora_EMGU

Aplicación de Windows Forms sobre .NET 10 para la materia de **Sistemas de Reconocimiento de Imágenes** (6º semestre).

Docente: Luis Raul Pineda Acosta

Prácticas donde se manipulan las propiedades de imágenes (cambio de modelo de color) y se hace reconocimiento de imágenes detectando rostros, ojos, gatos y placas de autos, tanto en archivos como en tiempo real desde webcam o video.

## Requisitos

| Componente | Versión | Notas |
| --- | --- | --- |
| Visual Studio 2026 (18.x) | Community o superior | Con la carga de trabajo **Desarrollo de escritorio con .NET** |
| SDK de .NET | 10.0 | Incluido por VS 2026; también sirve el SDK 11 para compilar |
| MySQL | 8.x (opcional) | Solo para guardar/consultar rostros en `FrmReconoce2` |

## Cómo abrir el proyecto

1. Abre `Vision_Por_Computadora_EMGU.slnx` con doble clic (o `Archivo > Abrir > Proyecto o solución`).
2. Visual Studio restaura los paquetes NuGet automáticamente.
3. Compila con `Ctrl+Shift+B` y ejecuta con `F5` (proyecto de inicio: `Vision_Por_Computadora_EMGU`).

> La solución usa el formato `.slnx` (nuevo formato de solución de Visual Studio 2026). No requiere conversión.

## Configuración (credenciales)

Las credenciales **no** están en el código fuente. Se leen de archivos de configuración con esta precedencia (de menor a mayor prioridad):

1. `Vision_Por_Computadora_EMGU/appsettings.json` — versionado, solo valores por defecto (sin secretos).
2. `Vision_Por_Computadora_EMGU/appsettings.local.json` — **ignorado por git**, aquí van tus credenciales.
3. Variables de entorno con prefijo `VPC_` — por ejemplo `VPC_Email__SenderAppPassword`.

Crea `appsettings.local.json` (junto al `.csproj`) con esta forma:

```json
{
  "Email": {
    "SenderEmail": "tu-cuenta@gmail.com",
    "SenderAppPassword": "tu-contraseña-de-aplicación",
    "DefaultRecipient": "destinatario@ejemplo.com"
  },
  "MySql": {
    "ConnectionString": "Server=localhost;Database=ReconocimientoDB;Uid=root;Pwd=TU_PASSWORD;"
  }
}
```

Ambos archivos se copian a la carpeta de salida de la compilación. Si falta la configuración de correo o de MySQL, la aplicación no falla: muestra un aviso indicando qué archivo editar.

> **Importante:** la contraseña de aplicación de Gmail que estuvo publicada en versiones anteriores del repositorio debe considerarse comprometida. Revócala en tu cuenta de Google, genera una nueva y colócala solo en `appsettings.local.json`.

## Estructura

```
Vision_Por_Computadora_EMGU.slnx          Solución (formato .slnx)
Vision_Por_Computadora_EMGU/
  Vision_Por_Computadora_EMGU.csproj      Proyecto WinForms (net10.0-windows)
  Program.cs                              Punto de entrada
  FrmMenu.cs                              Menú principal
  FrmImagen.cs                            Transformaciones de color y detección de rostros/ojos en imágenes
  FrmVideo.cs                             Webcam / video con detección en vivo
  FrmReconoce2.cs                         Reconocimiento por modos + MySQL + envío por correo
  FrmExamen1.cs                           Práctica de examen
  Estilos.cs                              Tema visual (botones, labels, ImageBox, GroupBox)
  AppConfig.cs                            Lectura de appsettings.json / appsettings.local.json / variables VPC_*
  EmailService.cs                         Envío de imágenes por SMTP (Gmail)
  YoloDetector.cs                         Detección de objetos con YOLO (OpenCV DNN)
  appsettings.json                        Configuración por defecto (versionada, sin credenciales)
  appsettings.local.json                  Credenciales locales (ignorado por git)
  data/                                   Clasificadores Haar en cascada (.xml)
```

## Clasificadores incluidos (`data/`)

El proyecto copia `data\*.xml` a la carpeta de salida de la compilación, y el código los busca ahí en tiempo de ejecución:

- `haarcascade_frontalface_alt.xml`
- `haarcascade_eye.xml`
- `haarcascade_eye_tree_eyeglasses.xml`
- `haarcascade_frontalcatface.xml`
- `haarcascade_frontalcatface_extended.xml`
- `haarcascade_licence_plate_rus_16stages.xml`

Provienen del repositorio oficial de [OpenCV](https://github.com/opencv/opencv/tree/4.x/data/haarcascades) (Apache 2.0). El modo **Carros** usa `cars.xml` si existe; el proyecto incluye la alternativa de placas rusas (`haarcascade_licence_plate_rus_16stages.xml`).

## Base de datos (opcional)

Solo la necesita `FrmReconoce2` para guardar y listar rostros. Con la cadena de conexión en `appsettings.local.json`, el esquema esperado es:

```sql
CREATE DATABASE ReconocimientoDB;
CREATE TABLE ReconocimientoDB.Rostros (
    IdRostro INT AUTO_INCREMENT PRIMARY KEY,
    NombreRostro VARCHAR(100) NOT NULL,
    FechaRostro DATE NOT NULL,
    HoraRostro TIME NOT NULL,
    ImagenRostro LONGBLOB NOT NULL
);
```

Sin configuración de MySQL el formulario abre igual; solo las acciones de guardar/consultar muestran el aviso correspondiente.

## Pendientes recomendados

- `YoloDetector` está implementado pero no se usa todavía: requiere los archivos `.weights`/`.cfg`/`.names` del modelo.
- Sustituir los `MessageBox` de error de base de datos por un aviso no bloqueante en la UI.
- Los emojis de algunos botones se dibujan como cuadros con la fuente actual; usar `Segoe UI Emoji` o quitarlos.
