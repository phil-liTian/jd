using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Mc.Mall.Enum;

namespace Mc.Mall.MP.WebSite.Areas.API.Model.DTO
{
    public class PromotionModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///活动/优惠 开始时间
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:yyyy年MM月dd日}")]
        public DateTime StartTime { get; set; }

        /// <summary>
        ///活动/优惠 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        ///展示开始时间
        /// </summary>
        public DateTime? ShowStartTime { get; set; }

        /// <summary>
        ///展示结束时间
        /// </summary>
        public DateTime? ShowEndTime { get; set; }

        /// <summary>
        /// 是否需要报名(活动字段)
        /// </summary>
        public bool IsNeedSign { get; set; }

        /// <summary>
        /// 状态 1|启用  0| 禁用  -1|删除
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
    }
}