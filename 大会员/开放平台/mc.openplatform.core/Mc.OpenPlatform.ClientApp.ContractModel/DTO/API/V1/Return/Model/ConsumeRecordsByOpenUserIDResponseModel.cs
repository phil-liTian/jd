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
    public class ConsumeRecordsByOpenUserIDResponseModel
    {
        /// <summary>
        /// 分页ID
        /// </summary>
        public long PagingID { get; set; }

        /// <summary>
        /// 查询条件下消费总条数
        /// </summary>
        public long Count { get; set; }

        /// <summary>
        /// 消费信息集合
        /// </summary>
        public List<ConsumeInfoModel> ConsumeList { get; set; }

    }
    /// <summary>
    /// 消费信息
    /// </summary>
    public class ConsumeInfoModel
    {
        /// <summary>
        /// 该商户在猫酷系统中的唯一编号
        /// </summary>
        public long McShopID { get; set; }

        /// <summary>
        /// 消费商家名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 该商户在商场CRM系统中的唯一编号
        /// </summary>
        public string CrmShopID { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public Double Amount { get; set; }

        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime? TradeTime { get; set; }


    }
}
