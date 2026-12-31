using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 更新券状态接口参数[团购冻结与解冻专用]
    /// </summary>
    public class UpdateCouponStateParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 事务ID
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 状态【只能更新为正常或冻结】
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 变更渠道
        /// </summary>
        public CouponChangeChannel ChangeChannel { get; set; }

        /// <summary>
        /// 变更人ID
        /// </summary>
        public long ChangePeopleID { get; set; }

        /// <summary>
        /// 变更人
        /// </summary>
        public string ChangePeople { get; set; }

        /// <summary>
        /// 变更平台
        /// </summary>
        public CouponChangePlatform ChangePlatform { get; set; }
    }
}
