using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupons.CouponComboine
{
    /// <summary>
    /// 券组合核销 - 使用
    /// </summary>
    public class CouponComboineUseRequest : CouponComboineUseCheckRequest
    {
        /// <summary>
        /// 活动规则Id
        /// </summary>
        public long RuleId { get; set; }

        #region 开放平台信息
        /// <summary>
        /// 开放平台应用ID
        /// </summary>
        public long AppID { get; set; }
        /// <summary>
        /// 开放平台应用名称
        /// </summary>
        public string AppName { get; set; }
        #endregion
    }
}
