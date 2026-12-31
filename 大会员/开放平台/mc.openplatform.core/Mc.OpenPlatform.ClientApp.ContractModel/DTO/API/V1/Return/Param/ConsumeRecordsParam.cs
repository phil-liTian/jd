using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Return.Param
{
    public class ConsumeRecordsParam
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile;
       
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
        /// 消费时间（开始时间）
        /// </summary>
        public DateTime? TradeStartTime { get; set; }

        /// <summary>
        /// 消费时间（结束时间）
        /// </summary>
        public DateTime? TradeEndTime { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double? Amount { get; set; }

        /// <summary>
        /// pos机编号
        /// </summary>
        public string PosID { get; set; }

        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }


        /// <summary>
        /// PageIndex
        /// </summary>
        //public int PageIndex { get; set; } = 1;

        /// <summary>
        /// PagingID(首页则填写0)  
        /// </summary>
        public long PagingID { get; set; } = 0;

        /// <summary>
        /// PageSize
        /// </summary>
        public int PageSize { get; set; } = 10;


    }
}
