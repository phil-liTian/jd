using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 证件信息
    /// </summary>
    public enum IdentificationType
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        ///中国大陆居民-身份证
        /// </summary>
        [Description("中国大陆居民-身份证")]
        MainlandIDcard = 1,
        /// <summary>
        /// 其他国家或地区居民-护照
        /// </summary>
        [Description("其他国家或地区居民-护照")]
        OverseaPassport = 2,

        /// <summary>
        /// 中国香港居民–来往内地通行证
        /// </summary>
        [Description("中国香港居民–来往内地通行证")]
        HongKong = 4,
        /// <summary>
        /// 中国澳门居民–来往内地通行证
        /// </summary>
        [Description("中国澳门居民–来往内地通行证")]
        Macao = 8,
        /// <summary>
        /// 中国台湾居民–来往大陆通行证
        /// </summary>
        [Description("中国台湾居民–来往大陆通行证")]
        TaiWan =16,
        /// <summary>
        /// 外国人居留证
        /// </summary>
        [Description("外国人居留证")]
         ForeignResident = 32,
        /// <summary>
        /// 港澳居民证
        /// </summary>
        [Description("港澳居民证")]
        HongKongMacaoResident = 64,
        /// <summary>
        /// 台湾居民证
        /// </summary>
        [Description("台湾居民证")]
        TaiWanResident = 128,
    }
}
