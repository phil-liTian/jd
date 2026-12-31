using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Return.Param
{
    /// <summary>
    /// 查询消费数据是否参与消费积分或满赠
    /// </summary>
    public class ConsumeOrderCheckParam
    {
        /// <summary>
        /// 唯一交易ID值（即消费积分接口中的事物ID，但需要转成内部交易ID去积分那边查询）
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
        //public string TradeSerialNo { get; set; } //可空

        /// <summary>
        /// Pos机编号
        /// </summary>
        public string PosID { get; set; }//可空

    }
}
