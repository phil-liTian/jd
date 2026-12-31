using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    ///证件类型
    /// </summary>
    public enum CredentialsType
    {
        /// <summary>
        /// 未配置
        /// </summary>
        Nil=0,
        /// <summary>
        /// 身份证
        /// </summary>
        [Description("身份证")]
        IDCard =1,
        /// <summary>
        /// 军官证
        /// </summary>
        [Description("军官证")]
        Officer=2,
        /// <summary>
        /// 护照
        /// </summary>
        [Description("护照")]
        Passport=3,
        /// <summary>
        /// 港澳居民通行证
        /// </summary>
        [Description("港澳居民通行证")]
        HangkongAndMacaoResidentPass=4,
        /// <summary>
        /// 台湾居民通行证
        /// </summary>
        [Description("台湾居民通行证")]
        TaiwanResidentPass=5,
        /// <summary>
        /// 其他
        /// </summary>
        [Description("其他")]
        Other=6
    }
}
