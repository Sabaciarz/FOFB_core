using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FOFB_core
{

    public class anomalies_list
    {

        [JsonPropertyName("rules")]
        public BindingList<AnomalyRowModel> Rules { get; set; } = new BindingList<AnomalyRowModel>();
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
