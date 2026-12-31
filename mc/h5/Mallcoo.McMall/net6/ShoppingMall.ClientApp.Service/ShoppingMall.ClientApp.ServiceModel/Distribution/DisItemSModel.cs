using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Distribution
{
    /// <summary>
    /// 分销内容Model - Client
    /// </summary>
    public class DisItemSModel
    {
        #region 分销内容信息

        /// <summary>
        /// 分销内容ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 佣金比例
        /// </summary>
        public double DItemRate { get; set; }

        /// <summary>
        /// 佣金金额
        /// </summary>
        public decimal DItemAmount { get; set; }

        #endregion

        #region 商品基础信息

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        #endregion

        #region 商品规格信息

        /// <summary>
        /// 商品规格ID
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 商品规格名称 
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 规格展示图片， 优先取属性的imgUrl， 如果没有，则会返回商品对应的图片
        /// </summary>
        public string PhotoUrl { get; set; }

        /// 销售数 - 规格
        /// </summary>
        public long SaleCount { get; set; }

        /// <summary>
        /// 库存数  - 规格
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 是否售罄
        /// </summary>
        public bool IsSaleOut { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 销售价
        /// </summary>
        public decimal SumPrice { get; set; }

        /// <summary>
        /// 需支付价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 需支付积分
        /// </summary>
        public decimal Point { get; set; }

        ///// <summary>
        ///// 商品规格创建时间 
        ///// </summary>
        //public DateTime CreateTime { get; set; }

        #endregion

        #region 分销活动信息

        /// <summary>
        /// 活动ID
        /// </summary>
        public long DAID { get; set; }

        /// <summary>
        /// 分销活动开始时间
        /// </summary>
        public DateTime STime { get; set; }

        /// <summary>
        /// 分销活动截止时间
        /// </summary>
        public DateTime ETime { get; set; }

        /// <summary>
        /// 佣金发放类型 （1|按比例 2|按金额）
        /// </summary>
        public CommissionType CommissionType { get; set; }

        #endregion
    }
}
