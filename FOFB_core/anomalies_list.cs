using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FOFB_core
{

    public class anomalies_list
    {
        private readonly static string anomaliesFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "anomalies.json");


        [JsonPropertyName("rules")]
        public BindingList<AnomalyRowModel> Rules { get; set; } = new BindingList<AnomalyRowModel>();

        // Downloading list of anomalies set by user
        public static anomalies_list GetAnomalies()
        {
            anomalies_list anomalies = null;
            if (File.Exists(anomaliesFilePath))
            {
                try
                {
                    string jsonString = File.ReadAllText(anomaliesFilePath);
                    anomalies = JsonSerializer.Deserialize<anomalies_list>(jsonString) ?? new anomalies_list();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error reading netrules file: {ex.Message}", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    LogsHandler.Write($"ERROR: NETRULES - Error reading netrules file");
                    NetworkManager.Stop();
                }
            }
            return anomalies;
        }
    }

    public class AnomalyRowModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("type")]
        public int Type { get; set; } = 1; //1 = delay; 2 = connection

        [JsonPropertyName("value")]
        public double Value { get; set; } = 100.0;

        [JsonPropertyName("within")]
        public int Within { get; set; } = 20;
    }


}
