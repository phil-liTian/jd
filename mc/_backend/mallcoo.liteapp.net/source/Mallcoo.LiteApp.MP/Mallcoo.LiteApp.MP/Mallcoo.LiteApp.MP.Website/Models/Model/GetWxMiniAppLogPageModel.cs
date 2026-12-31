using Mallcoo.LiteApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    /// <summary>
    /// 小程序异常信息列表查询
    /// </summary>
    public class GetWxMiniAppLogPageModel
    {
        public Pager<GetWxMiniAppLogPageEntity> MiniAppLogs { get; set; }
    }

    /// <summary>
    /// 小程序实体
    /// </summary>
    public class GetWxMiniAppLogPageEntity
    {
        /// <summary>
        /// 小程序异常信息ID
        /// </summary>
        public long ID { get; set; }

        public long MallId { get; set; }

        public string Version { get; set; }

        public long UserId { get; set; }

        public string UUID { get; set; }

        public string PagePath { get; set; }

        public string LogInfo { get; set; }

        public string MainPagePath { get; set; }

        public string SystemInfo { get; set; }

        public string MainSystemInfo { get; set; }

        public DateTime OccurrenceTime { get; set; }
    }


}