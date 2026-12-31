using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    public enum ApplyMentChannel : int
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 微信
        /// </summary>
        [Description("电商收付通")]
        WeiXin = 1,
        /// <summary>
        /// 商圈收付通
        /// </summary>
        [Description("商圈收付通")]
        WxCircle = 2,

    }
}
