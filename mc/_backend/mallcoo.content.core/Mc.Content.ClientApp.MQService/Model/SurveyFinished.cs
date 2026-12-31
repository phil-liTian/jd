using System;

namespace Mc.Content.ClientApp.MQService.Model
{
    public class SurveyFinished
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 问卷标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 提交时间
        /// </summary>
        public DateTime FinishedTime { get; set; }
    }
}