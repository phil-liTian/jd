using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    public enum ValidTimeType
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        ///固定期限
        /// </summary>
        [Description("固定期限")]
        FixedTime = 1,
        /// <summary>
        /// 长期有效
        /// </summary>
        [Description("长期")]
        LongTime =2,
    }
}
