using System.Text.Json;
using System.Text.Json.Serialization;

namespace FOFB_core
{
    public class AppConfig
    {
        public static AppConfig currentConfig { get; private set; }

        public static bool admin;

        public static string pythonInterpreter;

        static AppConfig()
        {
            LoadConfig();
        }

        public static int activeLink { get; set; } = 1;

        private static readonly string configFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");

        [JsonPropertyName("ping_ip1")]
        public string PingIp1 { get; set; } = "8.8.8.8";

        [JsonPropertyName("ping_ip2")]
        public string PingIp2 { get; set; } = "1.1.1.1";

        [JsonPropertyName("ping_ip3")]
        public string PingIp3 { get; set; } = "9.9.9.9";

        [JsonPropertyName("ml_type")]
        public bool MlType { get; set; } = false; // false = cable, true = wifi

        [JsonPropertyName("ml_name")]
        public string MlName { get; set; } = "";

        [JsonPropertyName("ml_ssid")]
        public string MlSsid { get; set; } = "";

        [JsonPropertyName("bl_type")]
        public bool BlType { get; set; } = true; // false = cable, true = wifi

        [JsonPropertyName("bl_name")]
        public string BlName { get; set; } = "Wi-Fi";

        [JsonPropertyName("bl_ssid")]
        public string BlSsid { get; set; } = "";

        [JsonPropertyName("timeout")]
        public int Timeout { get; set; } = 200; // in miliseconds

        [JsonPropertyName("failover")]
        public bool Failover { get; set; } = true; // false = deactivated, true = activated

        [JsonPropertyName("failback")]
        public bool Failback { get; set; } = true; // false = deactivated, true = activated

        [JsonPropertyName("clock_start_time")]
        public int ClockStartTime { get; set; } = 300; // in seconds

        [JsonPropertyName("clock_increment_time")]
        public int ClockIncrementTime { get; set; } = 120; // in seconds

        [JsonPropertyName("clock_block_time")]
        public int ClockGlobalBlockTime { get; set; } = 75; // in seconds

        [JsonPropertyName("clock_max_time")]    
        public int ClockMaxTime { get; set; } = 1800; // in seconds


        public static void LoadConfig()
        {
            if (File.Exists(configFilePath))
            {
                try
                {
                    string jsonString = File.ReadAllText(configFilePath);
                    currentConfig = JsonSerializer.Deserialize<AppConfig>(jsonString) ?? new AppConfig();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Cannot read config file: {ex.Message}", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    currentConfig = new AppConfig(); // default config
                }
            }
            else
            {
                currentConfig = new AppConfig(); // default config
            }
        }

        public static bool SaveConfig()
        {
            try
            {
                // JSON formatting
                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(currentConfig, options);

                // Saving config
                File.WriteAllText(configFilePath, jsonString);
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"ERROR: cannot update configuration. Please try again. {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
        }

        public static string GetScriptPath(string filename)
        {
            string appFolder = AppDomain.CurrentDomain.BaseDirectory;
            string scriptFolder = Path.Combine(appFolder, "scripts");
            string filepath = Path.Combine(scriptFolder, filename);
            if (!File.Exists(filepath))
            {
                LogsHandler.Write($"ERROR - file not found: {filepath}");
                throw new FileNotFoundException($"File not found: {filepath}");
            }
            return filepath;
        }

    }


}
