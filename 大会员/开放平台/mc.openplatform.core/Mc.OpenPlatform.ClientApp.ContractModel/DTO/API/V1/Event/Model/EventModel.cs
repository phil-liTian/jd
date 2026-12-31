using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Event
{
    /// <summary>
    /// 活动优惠列表
    /// </summary>
    public class EventModel
    {
        public long ID { get; set; }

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
        public DateTime PublishStartTime { get; set; }

        /// <summary>
        /// 发布时间（结束，在APP上取消显示的时间）
        /// </summary>
        public DateTime PublishEndTime { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 活动状态 1|进行中，2|即将开始，3|已结束
        /// </summary>
        public int State { get; set; }

        //public Mc.Mall.Enum.PromotionUsedForType UsedForType { get; set; }
    }
}
