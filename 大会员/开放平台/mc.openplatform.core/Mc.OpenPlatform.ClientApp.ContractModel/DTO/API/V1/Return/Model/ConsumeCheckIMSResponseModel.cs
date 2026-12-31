using Mc.IMS.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Return.Model
{
    /// <summary>
    /// 消费记录
    /// </summary>
    public class ConsumeCheckIMSResponseModel
    {
        /// <summary>
        /// 是否参与过IMS消费满赠
        /// </summary>
        public bool HasImsFullGift { get; set; }

        /// <summary>
        /// IMS消费满赠积分信息（当参与过IMS消费满赠时才返回）
        /// </summary>
        public List<ImsFullGiftModel> ImsFullGiftData { get; set; }

    }
    public class ImsFullGiftModel {

        /// <summary>
        /// 触发的营销计划id
        /// </summary>
        public long PlanId { get; set; }

        /// <summary>
        /// 触发的营销计划名称
        /// </summary>
        public string PlanName { get; set; }

        /// <summary>
        ///  事件类型：消费满赠[Consume] 消费积分满赠[ConsumeBonus]
        /// </summary>
        public string EventType { get; set; }

        /// <summary>
        /// 触发奖励的积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 触发奖励的券信息
        /// </summary>
        public List<SendCouponUnit> Coupons { get; set; }

        /// <summary>
        /// 触发的抽奖机会
        /// </summary>
        public SendLotteryChanceUnit LotteryChance { get; set; }

    }
}
