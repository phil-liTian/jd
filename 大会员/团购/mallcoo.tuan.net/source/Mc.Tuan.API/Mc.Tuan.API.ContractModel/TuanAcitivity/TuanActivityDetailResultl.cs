using Mc.Mall.Enum;
using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel
{

    public class  TuanActivityListResult : ResponseModel<List<TuanActivityDetailResultl>>
    {

    }



    public class TuanActivityDetailResultl
    {
        /// <summary>
        /// 营销活动ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 标签名称
        /// </summary>
        public string TagName { get; set; }
        /// <summary>
        /// 活动分类
        /// </summary>
        public TuanActivityType Type { get; set; }

        /// <summary>
        /// 活动商品限购类型
        /// </summary>
        public GoodsLimitType LimitType { get; set; }
        /// <summary>
        /// 参加活动商品数量
        /// </summary>
        public int GoodsNumber { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public string CreateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public TuanActivityStatus Status { get; set; }

        /// <summary>
        /// 团购商品列表链接地址
        /// </summary>
        public string GoodsListUrl { get; set; }

        /// <summary>
        /// 参与活动商品列表
        /// </summary>
        public List<TuanGoodsDetailModel> GoodsList { get; set; }


    }

    /// <summary>
    /// 团购商品列表
    /// </summary>
    public class TuanGoodsDetailModel
    {
        /// <summary>
        /// 团购ID
        /// </summary>
        public long TuanID { get; set; }
        /// <summary>
        /// 团购名称
        /// </summary>
        public string TuanName { get; set; }
        /// <summary>
        /// 团购分类名称
        /// </summary>
        public string CategoryName { get; set; }
        /// <summary>
        /// 团购类型名称
        /// </summary>
        public string TuanTypeName { get; set; }
        /// <summary>
        /// 团购状态描述
        /// </summary>
        public string TuanStatusDesc { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status TuanStatus { get; set; }

        /// <summary>
        /// 上下架状态描述
        /// </summary>
        public string ShelfStatusDesc { get; set; }
        /// <summary>
        /// 上下架状态[1|上架，0|下架]
        /// </summary>
        public ShelfStatusType ShelfStatus { get; set; }

        /// <summary>
        /// 团购价
        /// </summary>
        public decimal TuanPrice { get; set; }
        /// <summary>
        /// 当前库存
        /// </summary>
        public int TuanStock { get; set; }
        /// <summary>
        /// 团购开始时间
        /// </summary>
        public string TuanBeginTime { get; set; }

        /// <summary>
        /// 团购结束时间
        /// </summary>
        public string TuanEndTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 团购商品详情链接地址
        /// </summary>
        public string GoodsDetailUrl { get; set; }
    }
}
