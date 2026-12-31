using Mc.ClientUser.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Return.Model
{
    /// <summary>
    /// 消费数据是否参与消费积分或满赠
    /// </summary>
    public class ConsumeOrderExecuteParam
    {
        /// <summary>
        /// 交易ID值（订单号）
        /// </summary>
        //public string TransID { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 消费时间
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
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; } //可空

        /// <summary>
        /// Pos机编号
        /// </summary>
        public string PosID { get; set; }//可空

        /// <summary>
        /// 外部退货单号
        /// </summary>
        public string ReturnTradeID { get; set; }

        /// <summary>
        /// 退货金额
        /// </summary>
        public double ReturnAmount { get; set; }

        /// <summary>
        /// 是否检查参与满赠
        /// </summary>
        public bool IsCheckFullGift { get; set; }

        /// <summary>
        /// 是否退MA满赠【null和true 代表退】
        /// </summary>
        public bool? IsReturnMA { get; set; }
        /// <summary>
        /// 支付明细
        /// </summary>
        public List<ConsumePay> ConsumePayList { get; set; }

    }
}
