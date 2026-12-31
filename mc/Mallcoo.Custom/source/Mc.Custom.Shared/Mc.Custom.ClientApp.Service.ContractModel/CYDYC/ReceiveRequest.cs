using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.CYDYC
{
    public class ReceiveRequest: BaseMallIdUIDRequest
    {
        /// <summary>
        /// 活动id
        /// </summary>
        public long ActivityId { get; set; }
        /// <summary>
        /// 领取类型
        /// [1:积分，2：券，3：抽奖机会，4：团购机会]
        /// </summary>
        public int Receivetype { get; set; }

        public override string verify()
        {
            if (ActivityId <= 0)
            {
                return "活动id错误";
            }
            if (Receivetype <= 0 || Receivetype > 4)
            {
                return "领取类型错误";
            }
            return base.verify();
        }
    }
}
