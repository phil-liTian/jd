using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Order
{
    /// <summary>
    /// 定制单明细
    /// </summary>
    public class OrderCustomizeDetailModel
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }


        /// <summary>
        /// 活动Id 关联表 CustomActivity
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 定制订单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 定制订单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 定制类型
        /// </summary>
        public CustomConfigType Type { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品属性值Id 
        /// </summary>
        public long PropertyValueID { get; set; }

        /// <summary>
        /// 属性1
        /// </summary>
        public string Property1 { get; set; }

        /// <summary>
        /// 属性2
        /// </summary>
        public string Property2 { get; set; }

        /// <summary>
        /// 属性3
        /// </summary>
        public string Property3 { get; set; }

        /// <summary>
        /// 图片1
        /// </summary>
        public string Photo1 { get; set; }

        /// <summary>
        /// 图片2
        /// </summary>
        public string Photo2 { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 定制状态
        /// </summary>
        public CustomStatus CustomStatus { get; set; }
    }
}
