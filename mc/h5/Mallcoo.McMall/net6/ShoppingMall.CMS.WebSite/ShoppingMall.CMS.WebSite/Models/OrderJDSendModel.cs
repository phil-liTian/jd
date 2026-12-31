using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite.Models
{
    /// <summary>
    /// 京东速配发货视图模型
    /// </summary>
    public class OrderJDSendModel
    {
        public long JDFaHuoOrderId { get; set; }

        public int WaybillCount { get; set; }

        public decimal Weight { get; set; }

        public decimal Volume { get; set; }

        public DateTime PickUpStartTime { get; set; }

        public DateTime PickUpEndTime { get; set; }

        public DateTime ExpectFinishTime { get; set; }

        public int GoodsType { get; set; }

        public long MallID { get; set; }

    }

    /// <summary>
    /// 取消京东速配发货
    /// </summary>
    public class OrderJDSendCancelModel
    {
        public long JDFahuoOrderId { get; set; }

        public long MallID { get; set; }
    }
}