using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Community
{
    /// <summary>
    ///类型
    /// </summary>
    public enum CommunityContentType
    {
        /// <summary>
        /// UGC发布
        /// </summary>
        [Description("UGC发布")]
        UGC = 0,
        /// <summary>
        /// PGC发布
        /// </summary>
        [Description("PGC发布")]
        PGC = 1,
        /// <summary>
        /// 猫管家-PGC发布
        /// </summary>
        [Description("猫管家-PGC发布")]
        OA_PGC = 2
    }
}
