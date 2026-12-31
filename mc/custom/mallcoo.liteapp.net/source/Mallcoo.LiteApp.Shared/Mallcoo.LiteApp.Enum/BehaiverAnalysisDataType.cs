using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    public enum BehaiverAnalysisDataType
    {
        /// <summary>
        /// 累计用户数
        /// </summary>
        [Description("VisitTotal")]
        VisitTotal = 1,

        /// <summary>
        /// 转发次数
        /// </summary>
        [Description("SharePv")]
        SharePv = 2,

        /// <summary>
        /// 转发人数
        /// </summary>
        [Description("ShareUv")]
        ShareUv = 3,

        /// <summary>
        /// 打开次数
        /// </summary>
        [Description("SessionCnt")]
        SessionCnt = 4,

        /// <summary>
        /// 访问次数
        /// </summary>
        [Description("VisitPv")]
        VisitPv = 5,

        /// <summary>
        /// 访问人数
        /// </summary>
        [Description("VisitUv")]
        VisitUv = 6,

        /// <summary>
        /// 新用户数
        /// </summary>
        [Description("VisitUvNew")]
        VisitUvNew = 7,

        /// <summary>
        /// 人均停留时长
        /// </summary>
        [Description("StayTimeUv")]
        StayTimeUv  =8,

        /// <summary>
        /// 次均停留时长
        /// </summary>
        [Description("StayTimeSession")]
        StayTimeSession  = 9,

        /// <summary>
        /// 平均访问深度
        /// </summary>
        [Description("VisitDepth")]
        VisitDepth  = 10
    }
}
