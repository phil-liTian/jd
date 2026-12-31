using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PromotionMPl.ViewModel
{
    /// <summary>
    /// 活动列表导出
    /// </summary>
    public class ActivityExportModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 一级分类名称
        /// </summary>
        public long CategoryID { get; set; }
        /// <summary>
        /// 二级分类名称
        /// </summary>
        public long SubCategoryID { get; set; }
        /// <summary>
        /// 是否列表展示
        /// </summary>
        public bool? ShowList { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 查询状态
        /// </summary>
        public int Status { get; set; } 
        /// <summary>
        /// 活动阶段
        /// </summary>
        public int Plane { get; set; }
        /// <summary>
        /// 场次类型
        /// </summary>
        public int SessionType { get; set; } 
        /// <summary>
        /// 排序字段
        /// </summary>
        public string SortFiled { get; set; }
        /// <summary>
        /// 排序方式
        /// </summary>
        public string SortType { get; set; }
    }
}
