using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XC
{
    public class MallsRequest : BaseRequest
    {
        public long groupId { get; set; }
        public override string verify()
        {
            if (groupId <= 0)
            {
                return "集团id不能为空";
            }
            return base.verify();
        }
    }
}
