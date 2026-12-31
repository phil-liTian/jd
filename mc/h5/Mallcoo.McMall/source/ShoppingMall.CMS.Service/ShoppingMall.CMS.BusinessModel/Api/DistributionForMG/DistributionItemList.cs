using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Api.Request
{
    /// <summary>
    ///  分销商品内容列表入参
    /// </summary>
    public class DisItemListRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 搜索关键字，支持商品编码和商品名称
        /// </summary>
        public string SearchKey { get; set; }

        /// <summary>
        /// 排序，【101、102 佣金正倒序；201、202 销量正倒排；301、302 价格正倒排；401、402 全新正倒排】
        /// </summary>
        public int RankType { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        public DisItemListRequest()
        {
            RankType = 102;//默认按佣金倒序
            PageIndex = 1;
            PageSize = 10;
        }

    }
    /// <summary>
    ///  分销商品内容列表出参
    /// </summary>
    public class DisItemListResponse
    {
        public List<DisItemModel> DisItemList { get; set; }
        
        /// <summary>
        /// 总数量
        /// </summary>
        public long TotalCount { get; set; }
    }

    /// <summary>
    /// 分销内容- 猫管家
    /// </summary>
    public class DisItemModel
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
        public decimal Points { get; set; }

        /// <summary>
        /// 商品规格创建时间 
        /// </summary>
        public DateTime CreateTime { get; set; }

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
