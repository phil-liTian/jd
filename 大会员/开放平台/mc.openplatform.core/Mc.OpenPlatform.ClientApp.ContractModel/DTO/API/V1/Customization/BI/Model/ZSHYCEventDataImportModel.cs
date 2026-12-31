using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.BI.Model
{
    public class ZSHYCEventDataImportModel
    {
        public DateTime time { get; set; }
        public string unique_id { get; set; }
        public string floor_id { get; set; }
        public string floor_name { get; set; }
        public int traffic_flow { get; set; }
        public int? leaving_num { get; set; }
        public int? vistor_num { get; set; }
        public string position { get; set; }
        public string mall_area { get; set; }
        public string position_type { get; set; }
        public double? duration { get; set; }
    }
}
