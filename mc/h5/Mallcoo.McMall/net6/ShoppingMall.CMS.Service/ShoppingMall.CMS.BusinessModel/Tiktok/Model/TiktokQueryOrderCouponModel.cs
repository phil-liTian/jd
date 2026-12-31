using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Tiktok.Model
{
    /// <summary>
    /// 获取抖音订单券信息
    /// </summary>
    public class TiktokQueryOrderCouponModel: TiktokOrderVerifyBaseModel
    {
        /// <summary>
        /// 可核销数量
        /// </summary>
        public int Quantity { get; set; }


    }

    //public class OrderItemModel {

    //    /// <summary>
    //    /// 加密券码。在验券接口传入
    //    /// </summary>
    //    public string EncryptedCode { get; set; }

    //    /// <summary>
    //    /// 券 id，在验券接口传入
    //    /// </summary>
    //    public string CertificateId { get; set; }

    //    /// <summary>
    //    ///交易系统里对应的商品单 id
    //    /// </summary>
    //    public string ItemOrderId { get; set; }
    //}
}
