using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WS
{
    public class WSGetCouponsListV2Reuqest : BaseMallIdUIDRequest
    {
        /// <summary>
        /// 券类型
        /// 1：消费券
        /// 2：停车券
        /// 3：其他券
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 是否历史券
        /// </summary>
        public bool IsHis { get; set; }
        public string middleground
        {
            get
            {
                if (IsHis)
                {
                    return "02,03";
                }
                else
                {
                    return "01,05";
                }
            }
        }

        public override string verify()
        {
            if(Type<1|| Type > 3)
            {
                return "券类型错误";
            }
            return base.verify();
        }

    }
}
