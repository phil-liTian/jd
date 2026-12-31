using Mc.Consume.Service.ContractModel;
using System;
using System.Collections.Generic;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.User
{
    /// <summary>
    /// [消费增加积分接口]参数
    /// </summary>
    public class PlusConsumeScoreParam : BaseParam
    {
        /// <summary>
        /// 事物ID（当前应用下不得重复，保证提交的唯一性）
        /// </summary>
        public string TransID { get; set; }

        /// <summary>
        /// 手机号（与卡号任其选一必填）
        /// </summary>
        public string MallCardNo { get; set; }

        public string Mobile { get; set; }

        /// <summary>
        /// 微信OpenID
        /// </summary>
        public string WXOpenID { get; set; }

        /// <summary>
        /// 应付金额（参与积分的部分）
        /// </summary>
        public double PayAmount { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime TradeTime { get; set; }

        /// <summary>
        /// 该商户在猫酷系统中的唯一编号（与CrmShopID、DevShopID任其选一必填）
        /// </summary>
        public long? McShopID { get; set; }

        /// <summary>
        /// 该商户在商场CRM系统中的唯一编号（与ShopID、DevShopID任其选一必填）
        /// </summary>
        public string CrmShopID { get; set; }

        /// <summary>
        /// 该商户在本开发者中的唯一编号，若使用此编号，则需提前将商户对应编号导入猫酷系统（与ShopID、CrmShopID任其选一必填）
        /// </summary>
        public string DevShopID { get; set; }

        /// <summary>
        /// 交易流水号（同一posid下，交易流水号必须不同）
        /// </summary>
        public string TradeSerialNo { get; set; } //可空

        /// <summary>
        /// PosID
        /// </summary>
        public string PosID { get; set; }//可空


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

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 渠道（1：平安付线上支付，2：pos，3：猫酷Pos盒子，4：CRM后台，5：口碑线上支付，6：线下CRM，7：新美大（美团），8：支付宝云Mall，9：微信商圈,10:积分商场，11:买单系统）
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 积分渠道
        /// </summary>
        public ClientUser.Enum.ConsBonusOrigin BonusChannel { get; set; }
    }
}
