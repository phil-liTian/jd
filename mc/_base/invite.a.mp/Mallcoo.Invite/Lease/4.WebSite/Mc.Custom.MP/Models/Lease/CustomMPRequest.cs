using Newtonsoft.Json;

namespace Mc.Custom.MP.Models.Lease
{
    public class CustomMPRequest
    {
        public long MallID { get; set; }

        public string Action { get; set; }

        public object Data { get; set; }
    }
}
