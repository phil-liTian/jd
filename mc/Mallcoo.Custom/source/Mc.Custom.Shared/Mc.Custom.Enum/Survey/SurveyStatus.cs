using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Survey
{
    public enum SurveyStatus
    {
        /// <summary>
        /// 删除
        /// </summary>
        [Description("删除")]
        Delete = -1,
        /// <summary>
        /// 下线
        /// </summary>
        [Description("下线")]
        OffLine = 0,

        /// <summary>
        /// 上线
        /// </summary>
        [Description("上线")]
        OnLine =1
    }
}
