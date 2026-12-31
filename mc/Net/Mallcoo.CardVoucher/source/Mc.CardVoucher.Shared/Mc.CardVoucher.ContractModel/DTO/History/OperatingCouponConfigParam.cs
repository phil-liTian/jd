using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 操作卡券系统配置
    /// </summary>
    public class OperatingCouponConfigParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 是否需要校验使用者手机
        /// </summary>
        public bool isVerifyPhone { get; set; }
        /// <summary>
        /// 是否强制关注微信公众号
        /// </summary>
        public bool isWXAPN { get; set; }
        /// <summary>
        /// 是否启用微信券体系
        /// </summary>
        public bool isWXCoupon { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }

        #region 撤销核销

        /// <summary>
        /// 是否允许撤销核销
        /// </summary>
        public bool IsAllowCancelRecord { get; set; }

        /// <summary>
        /// 券核销之后多少小时之内能撤销核销（默认24小时）
        /// </summary>
        public int AllowRevokeHours { get; set; }

        /// <summary>
        /// 允许撤销核销次数（0代表无上限）
        /// </summary>
        public int AllowRevokeCount { get; set; }

        #endregion

        /// <summary>
        /// 启用的券类型集合
        /// </summary>
        public List<int> typeList { get; set; }
    }
}
