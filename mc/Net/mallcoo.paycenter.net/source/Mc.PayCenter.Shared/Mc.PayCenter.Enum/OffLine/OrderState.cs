using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.OffLine
{
    public enum OrderState
    {
        [Description("已生成")]
        Created=1,
        [Description("待支付")]
        WaittingPay =2,
        [Description("已取消")]
        Canceled =3,
        [Description("已支付")]
        Payed =4,
        [Description("已退款")]
        Refunded =5,
    }
}
