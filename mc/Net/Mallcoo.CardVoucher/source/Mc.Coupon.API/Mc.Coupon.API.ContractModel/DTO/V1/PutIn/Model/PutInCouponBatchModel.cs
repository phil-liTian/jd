using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.PutIn
{
    /// <summary>
    /// 批量投放的Model
    /// </summary>
    public class PutInCouponBatchModel
    {
        /// <summary>
        /// 单个券的操作结果,只有在操作成功的时候有值，key为ThirdPartyID+ThirdPartyItemID
        /// </summary>
        public Dictionary<string, PutInEntity> ItemResult { get; set; }

        /// <summary>
        /// 失败的key，只有在失败的时候有值，表示失败的，ThirdPartyID+ThirdPartyItemID
        /// </summary>
        public string FailKey { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public PutInCouponBatchModel()
        {
            ItemResult = new Dictionary<string, PutInEntity>();
        }

    }

    /// <summary>
    /// 卡券投放
    /// </summary>
    public class PutInEntity
    {
        /// <summary>
        /// 卡券ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutInID { get; set; }
    }
}
