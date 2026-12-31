using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.CloudTicket
{
    /// <summary>
    /// 云票盒子小票详情
    /// </summary>
    public class CloudTicketEntity
    {
        /// <summary>
        /// 刷卡金额
        /// </summary>
        public double cardPrice { get; set; }
        /// <summary>
        /// 现金金额
        /// </summary>
        public double cashPrice { get; set; }
        /// <summary>
        /// 2019-11-12 20:46:03
        /// </summary>
        public string creatTime { get; set; }
        /// <summary>
        /// 设备id
        /// </summary>
        public string equipmentId { get; set; }
        /// <summary>
        /// 2019-11-12 20:45:58
        /// </summary>
        public string graspingTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string imageurl { get; set; }
        /// <summary>
        /// 是否重打(0:否  1:是)
        /// </summary>
        public string isRepeat { get; set; }
        /// <summary>
        /// 其他金额
        /// </summary>
        public double otherPrice { get; set; }
        /// <summary>
        /// 支付方式 
        /// </summary>
        public string payFlag { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string receiptId { get; set; }
        /// <summary>
        /// 小票号 保证此商铺唯一
        /// </summary>
        public string receiptNum { get; set; }
        /// <summary>
        /// 0:正常 1:退款 
        /// </summary>
        public string receiptStatus { get; set; }
        /// <summary>
        /// 0:未使用  1:使用
        /// </summary>
        public string redeemed { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shopCode { get; set; }
        /// <summary>
        /// 商铺名称
        /// </summary>
        public string shopName { get; set; }
        /// <summary>
        /// 商铺id
        /// </summary>
        public string shopsId { get; set; }
        /// <summary>
        /// 第三方金额
        /// </summary>
        public string thirdPartyPrice { get; set; }
        /// <summary>
        /// 总数量
        /// </summary>
        public string totalNum { get; set; }
        /// <summary>
        /// 总金额
        /// </summary>
        public string totalPrice { get; set; }

    }

    public class CloudTicketResult
    {
        public string returnCode { get; set; }
        public string message { get; set; }
        public List<CloudTicketEntity> data { get; set; }
    }
}
