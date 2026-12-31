using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YJHJ
{
    public class RefreshChangeDoubleCardLogRequest : BaseMallIdRequest
    {
        public string CardNo { get; set; }
        public string Mobile { get; set; }
        public DateTime OperateTime { get; set; }
        public DateTime OpenCardTime { get; set; }
        public int Type { get; set; }
    }
}
