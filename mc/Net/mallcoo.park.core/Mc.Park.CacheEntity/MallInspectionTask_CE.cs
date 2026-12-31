using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.CacheEntity
{
    /// <summary>
    /// 商场巡检任务
    /// </summary>
    public class MallInspectionTask_CE
    {
        /// <summary>
        /// 每日任务ID
        /// </summary>

        public long DailyInspectionTaskID { get; set; }

        /// <summary>
        /// 巡检模板ID
        /// </summary>
        public long TemplateID { get; set; }

        /// <summary>
        /// 场次信息
        /// </summary>
        public long ScheduleID { get; set; }

        /// <summary>
        /// redis KEY
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetKey(string key)
        {
            return string.Format("{0}{1}", Mc.CacheEntity.Util.Prefix_MallInspectionTask, key);
        }
    }
}
