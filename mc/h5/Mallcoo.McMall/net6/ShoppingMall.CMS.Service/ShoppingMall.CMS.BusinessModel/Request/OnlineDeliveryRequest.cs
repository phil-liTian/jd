using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 线上发货
    /// </summary>
    public class OnlineDeliveryRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 发货公司
        /// </summary>
        public string DeliveryCompany { get; set; }

        /// <summary>
        /// 发货快递公司ID
        /// </summary>
        public string DeliveryID { get; set; }

        /// <summary>
        /// 服务类型
        /// </summary>
        public long ServiceType { get; set; }

        /// <summary>
        /// 服务类型
        /// </summary>
        public string ServiceName { get; set; }

        /// <summary>
        /// 商户发件地址
        /// </summary>
        public long ShopAddressID { get; set; }

        /// <summary>
        /// 发件人
        /// </summary>
        public string FromUser { get; set; }

        /// <summary>
        /// 发件人手机号
        /// </summary>
        public string FromMobile { get; set; }

        /// <summary>
        /// 预约上门时间
        /// </summary>
        public DateTime? PreTime { get; set; }

        /// <summary>
        /// 包裹数
        /// </summary>
        public int Pakages { get; set; }

        /// <summary>
        /// 重量
        /// </summary>
        public double Weight { get; set; }

        /// <summary>
        /// 长度
        /// </summary>
        public double Length { get; set; }

        /// <summary>
        /// 宽度
        /// </summary>
        public double Width { get; set; }

        /// <summary>
        /// 高度
        /// </summary>
        public double Height { get; set; }

        /// <summary>
        /// 是否保价
        /// </summary>
        public bool Insured { get; set; }

        /// <summary>
        /// 保价金额
        /// </summary>
        public double InsuredPrice { get; set; }
    }
}
