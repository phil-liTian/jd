using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.ContractModel
{
    public class PromotionCategoryModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 分类名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 分类图标
        /// </summary>
        public string TypeIcon { get; set; }
    }

    /// <summary>
    /// 活动优惠分类列表参数
    /// </summary>
    public class PromotionCategoryListRequest : RequestModel
    {
        public long MallID { get; set; }

        public long ParentID { get; set; } = 0;
        /// <summary>
        /// 活动用途
        /// </summary>
        public PromotionUsedForType? UsedForType { get; set; }

        //public long? CategoryID { get; set; }
        //public long? SubCategoryID { get; set; }
        ///// <summary>
        ///// 1|进行中，2|即将开始，3|已结束
        ///// </summary>
        //public int? state { get; set; }

        //public int SortField { get; set; } = 1;

        //public int pageIndex { get; set; } = 1;

        //public int pageSize { get; set; } = 10;

    }
    /// <summary>
    /// 活动优惠分类列表返回
    /// </summary>
    public class PromotionCategoryListResponse : ResponseModel<List<PromotionCategoryModel>>
    {

    }

    /// <summary>
    /// 活动优惠分类参数
    /// </summary>
    public class PromotionCategoryRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ID { get; set; }

    }
    /// <summary>
    /// 活动优惠分类返回
    /// </summary>
    public class PromotionCategoryResponse : ResponseModel<PromotionCategoryModel>
    {

    }
}
