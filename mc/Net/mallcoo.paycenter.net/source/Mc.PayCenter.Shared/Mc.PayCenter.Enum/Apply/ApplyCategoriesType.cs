using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 进件大类
    /// </summary>
    public enum ApplyCategories:int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 微信收付通
        /// </summary>
        [Description("微信收付通")]
        WxBusiness = 1,
        /// <summary>
        /// 聚合支付
        /// </summary>
        [Description("聚合支付")]
        JdAggregate = 2,
        /// <summary>
        /// 微信商圈收付通
        /// </summary>
        [Description("微信商圈收付通")]
        WxBusinessCircle = 3,

        /// <summary>
        /// 通联支付（分账相关）
        /// “AllIn”关键字是延用之前已经对接过的“通联支付”直连支付方式。
        /// </summary>
        [Description("通联支付")]
        AllInSharing = 4,
    }
}
