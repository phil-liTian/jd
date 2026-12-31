using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mallcoo.LiteApp.Entity;

namespace Mallcoo.LiteApp.MP.Models
{
    public class OperatingHistoryModel
    {
        public Pager<GetMiniAppHistoryPageEntity> MiniAppHistories { get; set; }
    }

    /// <summary>
    /// 操作历史实体
    /// </summary>
    public class GetMiniAppHistoryPageEntity
    {

        public long Id { get; set; }

        /// <summary>
        /// 事件
        /// </summary>
        public string EventType { get; set; }

        /// <summary>
        /// 事件类型值
        /// </summary>
        public int EventTypeValue { get; set; }

        /// <summary>
        /// 历史的描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }


    }
}