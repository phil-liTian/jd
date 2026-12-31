using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 商户进件类型
    /// </summary>
    public enum ShopApplyType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 新增进件商户
        /// </summary>
        [Description("新增进件商户")]
        Add = 1,
        /// <summary>
        /// 关联已进件商户
        /// </summary>
        [Description("关联已进件商户")]
        Relate = 2,
    }
}
