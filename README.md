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

## Interfaz

La aplicación usa un sistema de diseño propio, sin dependencias externas, con la paleta **#CFF0EA · #88C9C4 · #3E9B94 · #20666B · #0C3B45**.

| Token | Color | Uso |
| --- | --- | --- |
| Menta claro | `#CFF0EA` | Fondos destacados, píldoras, selección de tablas |
| Menta | `#88C9C4` | Bordes fuertes, botones secundarios al pasar el mouse |
| Verde azulado | `#3E9B94` | Acción principal, foco, botones activos |
| Verde azulado oscuro | `#20666B` | Acción presionada, texto sobre menta |
| Verde azulado profundo | `#0C3B45` | Texto principal, barra lateral, fondo de las imágenes |

### Sistema de diseño (`UI/`)

| Archivo | Contenido |
| --- | --- |
| `UI/Theme.cs` | Tokens de color, tipografías, radios y espaciados |
| `UI/Icons.cs` | Glifos de `Segoe MDL2 Assets` |
| `UI/Ui.cs` | Rectángulos redondeados, etiquetas, marcos de imagen, estilo de `DataGridView` y radios segmentados |
| `UI/UiPage.cs` | Página base: cabecera con botón **Menú**, título, subtítulo y área de contenido |
| `UI/Controls/UiButton.cs` | Botón redondeado con estados normal/hover/presionado/enfocado/deshabilitado |
| `UI/Controls/UiTextBox.cs` | Campo redondeado con placeholder nativo |
| `UI/Controls/UiCard.cs` | Tarjeta de superficie |
| `UI/Controls/UiBadge.cs` | Píldora de estado o contador |
| `UI/Controls/UiCheckBox.cs` | Casilla dibujada por la aplicación |
| `UI/Controls/UiSlider.cs` | Deslizador horizontal |

La interfaz se construye **por código** (`ConstruirInterfaz()` en cada formulario). Los archivos `*.Designer.cs` solo definen tamaño, título y eventos del formulario; por eso el diseñador visual de Visual Studio mostrará una página vacía. Es intencional: el playbook de rediseño desaconseja mezclar layout escrito a mano con el diseñador.

### Flujo de navegación

- `FrmMenu` es el panel principal: barra lateral con los módulos, tarjeta de bienvenida y cuatro tarjetas de acceso.
- Al abrir un módulo, el menú **se oculta**; al cerrar la página, el menú **vuelve a mostrarse**.
- No se permite abrir dos veces el mismo módulo: si ya está abierto, se activa la ventana existente.
- Todas las páginas internas comparten la cabecera con el botón **Menú** y cierran con `Esc`.
- Se eliminó el botón **Video/Imagen** del menú anterior, que no tenía ninguna acción asociada.

### Pantallas

| Pantalla | Flujo principal |
| --- | --- |
| [Panel principal](docs/capturas/panel.png) | Elige el módulo desde la barra lateral o desde las tarjetas |
| [Transformación de imágenes](docs/capturas/imagenes.png) | Cargar imagen → aplicar Grises/HSV/YCrCb → volver a BGR → detectar rostros y ojos → navegar por la carpeta `C:\FOTOS` |
| [Reconocimiento por video](docs/capturas/video.png) | Activar webcam o abrir video → elegir Color/Grises → ajustar brillo, contraste y nitidez → voltear → detectar rostros |
| [Reconocimiento de rostros](docs/capturas/reconocimiento.png) | Elegir modo Personas/Gatos/Carros → cargar foto, webcam o video → pausar → revisar rostros detectados → guardar en MySQL → enviar por correo |
| [Examen 1er parcial](docs/capturas/examen.png) | Cargar imagen → mostrar la conversión → convertir a escala de grises |

![Panel principal](docs/capturas/panel.png)

### Orden de tabulación

El orden sigue el flujo visual de cada pantalla y los campos de solo lectura se omiten:

- **Panel:** barra lateral (Imágenes → Video → Reconocimiento → Examen) y luego las tarjetas.
- **Imágenes:** ruta → Cargar imagen → Grises → HSV → YCrCb → Volver a BGR → Detectar rostros → Anterior → Siguiente → Cerrar.
- **Video:** Activar webcam → Abrir video → Color/Grises → Brillo → Contraste → Nitidez → Voltear → Detectar → Cerrar.
- **Reconocimiento:** Personas/Gatos/Carros → Cargar foto → Webcam → Video → Pausar → Anterior/Siguiente → tabla de registros → Nombre → Correo → Guardar → Enviar → Cerrar. Fecha y hora no reciben el foco.
- **Examen:** Mostrar imagen → Cargar → Convertir → Cerrar.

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
  FrmMenu.cs                              Panel principal (barra lateral + tarjetas)
  FrmImagen.cs                            Transformaciones de color y detección en imágenes
  FrmVideo.cs                             Webcam / video con ajustes y detección en vivo
  FrmReconoce2.cs                         Reconocimiento por modos + MySQL + correo
  FrmExamen1.cs                           Práctica de examen
  AppConfig.cs                            Lectura de appsettings.json / appsettings.local.json / VPC_*
  EmailService.cs                         Envío de imágenes por SMTP (Gmail)
  YoloDetector.cs                         Detección de objetos con YOLO (OpenCV DNN)
  appsettings.json                        Configuración por defecto (versionada, sin credenciales)
  appsettings.local.json                  Credenciales locales (ignorado por git)
  UI/                                     Sistema de diseño (tema, iconos, controles)
  data/                                   Clasificadores Haar en cascada (.xml)
docs/capturas/                            Capturas de la interfaz rediseñada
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
- Sustituir los `MessageBox` de error de base de datos por un aviso no bloqueante dentro de la propia página.
- Revisar la interfaz a 125 % y 150 % de escala de Windows.
