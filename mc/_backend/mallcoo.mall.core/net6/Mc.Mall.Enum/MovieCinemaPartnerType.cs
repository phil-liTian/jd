using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;


namespace Mc.Mall.Enum
{
    /// <summary>
    /// 影院合作商类别
    /// 暂无合作商|0,鼎新|1,格瓦拉|2,金逸|3
    /// add by fmf@20140508
    /// </summary>
    public enum MovieCinemaPartnerType
    {
        /// <summary>
        /// 暂无合作商|0
        /// </summary>
        [Description("暂无合作商")]
        NoPartner = 0,

        /// <summary>
        /// 鼎新|1
        /// </summary>
        [Description("鼎新")]
        DingXin = 1,

        /// <summary>
        /// 格瓦拉|2
        /// </summary>
        [Description("格瓦拉")]
        Gewara = 2,

        /// <summary>
        /// 金逸
        /// </summary>
        [Description("金逸")]
        JinYi = 3,

        /// <summary>
        /// 蜘蛛网
        /// </summary>
        [Description("蜘蛛网")]
        Spider = 4,
    }
}
