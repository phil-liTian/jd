using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 通知回调类型
    /// </summary>
    public enum NotifyBackType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// Text
        /// </summary>
        [Description("Text")]
        Text = 1,
        /// <summary>
        /// Json
        /// </summary>
        [Description("Json")]
        Json = 2,
        /// <summary>
        ///Xml
        /// </summary>
        [Description("Xml")]
        Xml = 3,
    }
}
