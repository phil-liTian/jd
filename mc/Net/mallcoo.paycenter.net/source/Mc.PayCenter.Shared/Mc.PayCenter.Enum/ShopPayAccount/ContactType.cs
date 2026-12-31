using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.ShopPayAccount
{
    public enum ContactType
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        ///法人/经营者
        /// </summary>
        [Description("法人/经营者")]
        LegalPerson = 1,
        /// <summary>
        ///经办人
        /// </summary>
        [Description("经办人")]
        Head = 2,

        /// <summary>
        ///管理员
        /// </summary>
        [Description("管理员")]
        Manager = 3,

        

    }
}
