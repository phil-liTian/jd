using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 京东聚合支付进件商户类型
    /// </summary>
    public enum JdACustomerType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 公司企业
        /// </summary>
        [Description("公司企业")]
        COMPANY = 1,
        /// <summary>
        /// 个人
        /// </summary>
        [Description("个人")]
        PERSON = 2,
        /// <summary>
        /// 个体工商户
        /// </summary>
        [Description("个体工商户")]
        INDIVIDUALBISS = 4,
        /// <summary>
        /// 事业单位
        /// </summary>
        [Description("事业单位")]
        INSTITUTION = 8

    }
}
