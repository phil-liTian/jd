using Mc.Mall.Service.ContractModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite
{
    /// <summary>
    /// 商品分类模型
    /// </summary>
    public class ProductChosenModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 分类ID(Refer to Collection CategoryChosen)
        /// </summary>
        public long CategoryID { get; set; }

        /// <summary>
        /// 商场ID（Refer to Collection Item）
        /// </summary>
        public long ItemID { get; set; }

        /// <summary>
        /// 商品：商品编码
        /// </summary>
        public string Code { get; set; }
        
        /// <summary>
        /// 中文名称
        /// </summary>
        public string Name { get; set; }
        
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 默认价格
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 默认积分
        /// </summary>
        public decimal Point { get; set; }

        /// <summary>
        /// 内容类型（1：商品；2：品牌）
        /// </summary>
        public ContentType ContentType { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 是否在首页显示
        /// </summary>
        public bool IsDisplayOnIndex { get; set; }

        /// <summary>
        /// 对应关系来源
        /// </summary>
        public Enum.ProductSource ProductSource { get; set; }
        
        #region other
        
        #endregion
        
    }
}