using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HLHA
{

    public class ParkingLotResultModel
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int LotCount { get; set; }
        public int LotFree { get; set; }
        public string ParentNo { get; set; }
        public string Remark { get; set; }
        public string Gid { get; set; }
        public string Rid { get; set; }
        public string ParkingCode { get; set; }
    }
}
