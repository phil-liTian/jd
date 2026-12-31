using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 制定明细类型
    /// </summary>
    public enum CustomizeDetailTypeEnum
    {
        /// <summary>
        /// 酒窖寄送
        /// </summary>
        [Description("酒窖寄送")]
        CellarDelivery=1,

        /// <summary>
        /// 酒窖单
        /// </summary>
        [Description("酒窖单")]
        Cellar =2,

        /// <summary>
        /// 转赠记录
        /// </summary>
        [Description("转赠记录")]
        Gift =5,
    }
}
