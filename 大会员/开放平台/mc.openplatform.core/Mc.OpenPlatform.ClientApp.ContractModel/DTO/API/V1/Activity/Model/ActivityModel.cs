using Mc.OpenPlatform.Enum.Event;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Activity
{
    /// <summary>
    /// 活动优惠列表
    /// </summary>
    public class ActivityModel
    {
        public long ActivityID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        ///活动开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        ///活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 发布时间（开始，在APP上显示的时间）
        /// </summary>
        public DateTime? ShowStartTime { get; set; }

        /// <summary>
        /// 发布时间（结束，在APP上取消显示的时间）
        /// </summary>
        public DateTime? ShowEndTime { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 活动状态 1|进行中，2|即将开始，3|已结束
        /// </summary>
        public EventStateType State { get; set; }

        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long? ActivityCategoryID { get; set; }

        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long? ActivitySubCategoryID { get; set; }

        /// <summary>
        /// 活动排序权重
        /// </summary>
        public long? Rank { get; set; }

        /// <summary>
        /// 活动创建时间
        /// </summary>
        public DateTime? CreateTime { get; set; }
    }
}
