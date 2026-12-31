using Mc.ClientUser.Enum;
using Mc.Consume.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.Consume.Param
{
    /// <summary>
    /// 消费
    /// </summary>
    public class DataInformParam
    {
        /// <summary>
        /// 交易（事物）ID（当前应用下不得重复，保证提交的唯一性）
        /// </summary>
        public string TransID { get; set; }

        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime TradeTime { get; set; }

        /// <summary>
        /// 应付金额（参与积分的部分）
        /// </summary>
        public double PayAmount { get; set; }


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
        /// pos机编号
        /// </summary>
        public string PosID { get; set; }

        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 支付方式  已放在 ConsumePayList 支付明细中，暂注释
        /// </summary>
        //public PayType? PayType;

        /// <summary>
        /// 订单总金额=应付金额+优惠金额
        /// </summary>
        public double TotalAmount { get; set; }

        /// <summary>
        /// 优惠明细
        /// </summary>
        public List<ConsumePromotion> ConsumePromotionList { get; set; }

        /// <summary>
        /// 优惠金额
        /// </summary>
        public double PromotionAmount { get; set; }

        /// <summary>
        /// 支付明细
        /// </summary>
        public List<ConsumePay> ConsumePayList { get; set; }

    }
}
