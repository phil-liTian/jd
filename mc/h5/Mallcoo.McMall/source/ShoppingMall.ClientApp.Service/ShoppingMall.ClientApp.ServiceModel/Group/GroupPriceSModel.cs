using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Group
{
    /// <summary>
    /// 拼团商品价格Model
    /// </summary>
    public class GroupPriceSModel
    {
        /// <summary>
        /// 拼团id
        /// </summary>
        public long GAID { get; set; }

        /// <summary>
        /// 拼团阶梯ID
        /// </summary>
        public long GLadderID { get; set; }

        /// <summary>
        /// 拼团订单ID
        /// </summary>
        public long GOrderID { get; set; }

        /// <summary>
        /// 拼团开始时间
        /// </summary>
        public DateTime GroupSTime { get; set; }

        /// <summary>
        /// 拼团结束时间
        /// </summary>
        public DateTime GroupETime { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }
        
        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 拼团价
        /// </summary>
        public decimal GroupPrice { get; set; }

        /// <summary>
        ///  拼团支付价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 拼团支付积分
        /// </summary>
        public decimal Points { get; set; }
    }
}
