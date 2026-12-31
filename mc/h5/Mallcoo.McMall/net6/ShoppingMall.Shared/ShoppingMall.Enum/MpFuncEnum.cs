using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    public enum MpFuncEnum
    {
        /// <summary>
        /// 自提重构，改变订单状态会导致C端提货码的按钮不能正常显示，固做再次做版本控制
        /// </summary>
        [Description("自提点，备货按钮")]
        PickUp=1
    }
}
