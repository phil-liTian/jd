using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.GZLB
{
    public class GetBonusListRequest: ContractModel.GetBonusListRequest
    {
        //查询月数
        public byte Months { get; set; }
    }
}
