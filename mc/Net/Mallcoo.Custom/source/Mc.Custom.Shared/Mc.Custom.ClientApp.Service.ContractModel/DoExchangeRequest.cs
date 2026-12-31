using Mc.ClientUser.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    public class DoExchangeRequest : RequestModel
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 兑换积分数
        /// </summary>
        public int UsePoint { get; set; }
        /// <summary>
        /// 券类型
        /// </summary>
        public string CouponType { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string Code { get; set; }

    }
}
