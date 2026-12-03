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

    public class netrules_list
    {
        private readonly static string netrulesFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "netrules.json");


        [JsonPropertyName("rules")]
        public BindingList<NetruleRowModel> Rules { get; set; } = new BindingList<NetruleRowModel>();

        // Downloading list of netrules set by user
        public static netrules_list GetNetrules()
        {
            netrules_list netrules = null;
            if (File.Exists(netrulesFilePath))
            {
                try
                {
                    string jsonString = File.ReadAllText(netrulesFilePath);
                    netrules = JsonSerializer.Deserialize<netrules_list>(jsonString) ?? new netrules_list();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error reading netrules file: {ex.Message}", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    LogsHandler.Write($"ERROR: NETRULES - Error reading netrules file");
                    NetworkManager.Stop();
                }
            }
            return netrules;
        }
    }

    public class NetruleRowModel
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
