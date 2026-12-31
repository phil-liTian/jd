using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite.Models
{
    /// <summary>
    /// 订单发货视图模型
    /// </summary>
    public class OrderSendModel
    {

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 发货订单ID
        /// </summary>
        public long FaHuoOrderId { get; set; }

        /// <summary>
        /// 物流模板
        /// </summary>
        public List<ExpressModel> ExpressList { get; set; }
               
    }

    /// <summary>
    /// 订单发货后变更物流信息模型
    /// </summary>
    public class OrderUpdateExpressModel
    {

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get;set; }
        
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get;set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long UpdateExpressOrderId { get; set; }

        /// <summary>
        /// 原物流ID
        /// </summary>
        public long OldExpressID { get; set; }

        /// <summary>
        /// 物流模板
        /// </summary>
        public ExpressModel NewOrderSend { get; set; }
    }


    /// <summary>
    /// 物流模板
    /// </summary>
    public class ExpressModel {
        /// <summary>
        /// 快递公司ID
        /// </summary>
        public long ExpressCompanyID { get; set; }

        /// <summary>
        /// 快递编号
        /// </summary>
        public string ExpressNumber { get; set; }
    }

    /// <summary>
    /// 订单备注
    /// </summary>
    public class OrderNoteModel
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public long OrderNoteOrderId { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string OrderNote { get; set; }
    }
}