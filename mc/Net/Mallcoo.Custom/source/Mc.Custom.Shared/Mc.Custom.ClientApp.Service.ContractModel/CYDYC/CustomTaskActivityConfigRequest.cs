using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.CYDYC
{
    public class CustomTaskActivityConfigRequest: BaseMallIdUIDRequest
    {
        /// <summary>
        /// 活动id
        /// </summary>
        public long ActivityId { get; set; }
        public override string verify()
        {
            if (Mallid <= 0)
            {
                return "mallid错误";
            }
            if (ActivityId <= 0)
            {
                return "活动id错误";
            }
            if (UID <= 0)
            {
                return "用户ID错误";
            }
            return base.verify();
        }
    }
}
