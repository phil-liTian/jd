using Mc.ClientUser.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.OpenAPI.V2.Score
{
    public class ScoreChangeInformParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 交易ID（当前应用下不得重复，保证提交的唯一性）
        /// </summary>
        public string TransID { get; set; }


        /// <summary>
        /// 第三方CRM会员卡ID
        /// </summary>
        public string ThirdPartyCardID { get; set; }

        /// <summary>
        /// 积分类型（1：消费积分；2101：退货退积分）
        /// </summary>
        public int ScoreEvent { get; set; }

        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime TradeTime { get; set; }

        /// <summary>
        /// 应付金额（参与积分的部分）
        /// </summary>
        public double PayAmount { get; set; }


        /// <summary>
        /// 该商户在商场CRM系统中的唯一编号
        /// </summary>
        public string CrmShopID { get; set; }

        /// <summary>
        /// 交易流水号（根据商场是否要求必填而传入此字段）
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 终端编号（根据商场是否要求必填而传入此字段）
        /// </summary>
        public string PosID { get; set; }


        /// <summary>
        /// 退货时间（当积分类型为退货退积分时必填）
        /// </summary>
        public DateTime? ReturnTime { get; set; }

        /// <summary>
        /// 退货金额（当积分类型为退货退积分时必填）
        /// </summary>
        public double? ReturnAmount { get; set; }

        /// <summary>
        /// 积分值（积分类型为消费积分时传正值；退货退积分传负值）
        /// </summary>
        public double Score { get; set; }

        /// <summary>
        /// 订单总金额=应付金额+优惠金额
        /// </summary>
        public double TotalAmount { get; set; }

        /// <summary>
        /// 优惠金额
        /// </summary>
        public double PromotionAmount { get; set; }

        /// <summary>
        /// 优惠明细
        /// </summary>
        public List<ConsumePromotion> ConsumePromotionList { get; set; }

        /// <summary>
        /// 支付明细
        /// </summary>
        public List<ConsumePay> ConsumePayList { get; set; }

    }
}