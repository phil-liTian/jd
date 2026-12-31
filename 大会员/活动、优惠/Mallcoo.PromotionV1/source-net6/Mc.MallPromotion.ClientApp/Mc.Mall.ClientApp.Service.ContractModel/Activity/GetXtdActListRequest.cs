using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 星天地活动列表查询请求
    /// </summary>
    public class GetXtdActListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID（必填）
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 排序方式：0-倒序（默认），1-正序
        /// </summary>
        public int Sort { get; set; } = 0;

        /// <summary>
        /// 筛选标签
        /// </summary>
        public string ActSelLabel { get; set; }

        /// <summary>
        /// 活动标签
        /// </summary>
        public string ActLabel { get; set; }

        /// <summary>
        /// 用途类型：1-活动（默认），2-优惠
        /// </summary>
        public int UsedForType { get; set; } = 1;

        /// <summary>
        /// 所选会员卡级ID；仅查询优惠时生效，不传或小于1时不筛选
        /// </summary>
        public long? CardTypeID { get; set; }

        /// <summary>
        /// 数据类型：0-正常数据（默认），1-往期数据
        /// 正常数据：有展示时间则在展示期间内；无展示时间则活动时间未结束
        /// 往期数据：有展示时间则已过展示时间；无展示时间则已过活动时间
        /// </summary>
        public int DataType { get; set; } = 0;

        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long? CategoryID { get; set; }

        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long? SubCategoryID { get; set; }

        /// <summary>
        /// 一级分类ID集合（查询时命中集合内任一分类）
        /// </summary>
        public List<long> CategoryIDList { get; set; }

        /// <summary>
        /// 二级分类ID集合（查询时命中集合内任一分类）
        /// </summary>
        public List<long> SubCategoryIDList { get; set; }

        /// <summary>
        /// 排除一级分类ID集合（查询时先排除这些分类）
        /// </summary>
        public List<long> ExcludeCategoryIDList { get; set; }

        /// <summary>
        /// 排除二级分类ID集合（查询时先排除这些分类）
        /// </summary>
        public List<long> ExcludeSubCategoryIDList { get; set; }

        /// <summary>
        /// 开始时间（可为空）
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间（可为空）
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 第几页（默认1）
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 每页数据（默认10）
        /// </summary>
        public int PageSize { get; set; } = 10;
    }
}
