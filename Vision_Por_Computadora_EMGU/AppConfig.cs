using System.Diagnostics;
using System.Text.Json;

namespace Vision_Por_Computadora_EMGU
{
    /// <summary>
    /// Ajustes de correo electrónico. Se cargan desde <c>appsettings.json</c> y se pueden
    /// sobrescribir en <c>appsettings.local.json</c> (no versionado) o con variables de entorno.
    /// </summary>
    /// <param name="SmtpHost">Servidor SMTP, por ejemplo <c>smtp.gmail.com</c>.</param>
    /// <param name="SmtpPort">Puerto SMTP (587 para STARTTLS).</param>
    /// <param name="SenderEmail">Cuenta remitente.</param>
    /// <param name="AppPassword">Contraseña de aplicación del remitente (nunca en el repositorio).</param>
    /// <param name="DefaultRecipient">Destinatario usado cuando la UI no indica uno.</param>
    public sealed record EmailSettings(
        string SmtpHost,
        int SmtpPort,
        string SenderEmail,
        string AppPassword,
        string DefaultRecipient)
    {
        /// <summary>Indica si hay remitente y contraseña para poder enviar correos.</summary>
        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(SmtpHost) &&
            SmtpPort > 0 &&
            !string.IsNullOrWhiteSpace(SenderEmail) &&
            !string.IsNullOrWhiteSpace(AppPassword);
    }

    /// <summary>
    /// Ajustes de base de datos MySQL.
    /// </summary>
    /// <param name="ConnectionString">Cadena de conexión completa de MySQL.</param>
    public sealed record MySqlSettings(string ConnectionString)
    {
        /// <summary>Indica si hay una cadena de conexión definida.</summary>
        public bool IsConfigured => !string.IsNullOrWhiteSpace(ConnectionString);
    }

    /// <summary>
    /// Lectura de la configuración de la aplicación.
    /// <para>
    /// Precedencia (de menor a mayor): <c>appsettings.json</c> → <c>appsettings.local.json</c> →
    /// variables de entorno con prefijo <c>VPC_</c> (por ejemplo <c>VPC_Email__SenderAppPassword</c>).
    /// </para>
    /// <para>
    /// Las credenciales reales viven en <c>appsettings.local.json</c>, que está ignorado por git.
    /// </para>
    /// </summary>
    public static class AppConfig
    {
        /// <summary>Prefijo de las variables de entorno reconocidas.</summary>
        public const string EnvironmentPrefix = "VPC_";

        private const string BaseFileName = "appsettings.json";
        private const string LocalFileName = "appsettings.local.json";

        // El orden de los campos importa: Values se inicializa antes que Email y MySql.
        private static readonly Dictionary<string, string> Values = LoadValues();

        /// <summary>Configuración de correo electrónico.</summary>
        public static EmailSettings Email { get; } = new(
            Get("Email:SmtpHost", "smtp.gmail.com"),
            GetInt("Email:SmtpPort", 587),
            Get("Email:SenderEmail", string.Empty),
            Get("Email:SenderAppPassword", string.Empty),
            Get("Email:DefaultRecipient", string.Empty));

        /// <summary>Configuración de MySQL.</summary>
        public static MySqlSettings MySql { get; } = new(Get("MySql:ConnectionString", string.Empty));

        /// <summary>Ruta del <c>appsettings.json</c> junto al ejecutable.</summary>
        public static string BaseConfigPath => Path.Combine(AppContext.BaseDirectory, BaseFileName);

        /// <summary>Ruta del archivo local donde deben ir las credenciales reales.</summary>
        public static string LocalConfigPath => Path.Combine(AppContext.BaseDirectory, LocalFileName);

        /// <summary>Nombre del archivo local que el usuario debe crear para guardar sus credenciales.</summary>
        public static string LocalConfigFileName => LocalFileName;

        private static string Get(string key, string fallback) =>
            Values.TryGetValue(key, out string? value) && !string.IsNullOrWhiteSpace(value) ? value : fallback;

        private static int GetInt(string key, int fallback) =>
            int.TryParse(Get(key, string.Empty), out int value) ? value : fallback;

        private static Dictionary<string, string> LoadValues()
        {
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            // 1) appsettings.json y 2) appsettings.local.json (sobrescribe al anterior).
            foreach (string fileName in new[] { BaseFileName, LocalFileName })
            {
                string path = Path.Combine(AppContext.BaseDirectory, fileName);
                if (!File.Exists(path))
                {
                    Debug.WriteLine($"AppConfig: no se encontró {path}");
                    continue;
                }

                try
                {
                    using JsonDocument document = JsonDocument.Parse(
                        File.ReadAllText(path),
                        new JsonDocumentOptions
                        {
                            CommentHandling = JsonCommentHandling.Skip,
                            AllowTrailingCommas = true
                        });

                    Flatten(document.RootElement, string.Empty, values);
                }
                catch (JsonException ex)
                {
                    Debug.WriteLine($"AppConfig: {path} no es un JSON válido: {ex.Message}");
                }
                catch (IOException ex)
                {
                    Debug.WriteLine($"AppConfig: no se pudo leer {path}: {ex.Message}");
                }
            }

            // 3) Variables de entorno: VPC_Email__SenderEmail -> Email:SenderEmail
            foreach (System.Collections.DictionaryEntry entry in Environment.GetEnvironmentVariables())
            {
                string? name = entry.Key?.ToString();
                string? value = entry.Value?.ToString();
                if (string.IsNullOrWhiteSpace(name) || value == null) continue;
                if (!name.StartsWith(EnvironmentPrefix, StringComparison.OrdinalIgnoreCase)) continue;

                string key = name[EnvironmentPrefix.Length..].Replace("__", ":");
                values[key] = value;
            }

            return values;
        }

        private static void Flatten(JsonElement element, string prefix, Dictionary<string, string> values)
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.Object:
                    foreach (JsonProperty property in element.EnumerateObject())
                    {
                        string key = string.IsNullOrEmpty(prefix) ? property.Name : $"{prefix}:{property.Name}";
                        Flatten(property.Value, key, values);
                    }
                    break;

                case JsonValueKind.Array:
                    // No se usan listas en la configuración; se ignoran para no romper el parseo.
                    break;

                case JsonValueKind.Null:
                case JsonValueKind.Undefined:
                    break;

                default:
                    values[prefix] = element.ValueKind == JsonValueKind.String
                        ? element.GetString() ?? string.Empty
                        : element.ToString();
                    break;
            }
        }
    }
}
