using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.MallExtentionConfig
{
    /// <summary>
    /// 扩展配置的值类型
    /// </summary>
    public enum MallExtentionConfigValueType
    {
        /// <summary>
        /// 文本
        /// </summary>
        [Description("文本")]
        Text = 0,
        /// <summary>
        /// JSON格式
        /// </summary>
        [Description("JSON")]
        Json = 1,
        /// <summary>
        /// 字典
        /// </summary>
        [Description("字典(键值类型为string/number)")]
        Dictionary = 2,
        /// <summary>
        /// HashSet
        /// </summary>
        [Description("HashSet(string/number)")]
        HashSet =3,
        /// <summary>
        /// 集合
        /// </summary>
        [Description("普通集合(string/number)")]
        List = 4,
        /// <summary>
        /// 逗号分隔集合
        /// </summary>
        [Description("逗号分隔集合(string/number)")]
        CommaSplit = 5,
        /// <summary>
        /// 开放平台应用，APPID#PublicKey#PrivateKey
        /// </summary>
        [Description("猫酷开放平台应用(使用#分隔)")]
        OpenPlatformApp = 6
    }
}
