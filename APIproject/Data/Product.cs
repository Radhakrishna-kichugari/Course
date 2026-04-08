using System.Text.Json.Serialization;

namespace APIproject.Data
{
    public class Product
    {
        public string name { get; set; }
        public ProductDATA data { get; set; }
    }
    public class ProductDATA
    {
        public int year { get; set; }
        public double price { get; set; }
        [JsonPropertyName("CPU model")]
        public string CPUMODEL { get; set; }
        [JsonPropertyName("Hard disk size")]
        public string Harddisksize { get; set; }
    }
}
