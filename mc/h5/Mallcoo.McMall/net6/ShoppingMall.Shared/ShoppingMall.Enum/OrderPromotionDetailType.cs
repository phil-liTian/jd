using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    public enum OrderPromotionDetailType
    {
        //下单
        [Description("下单")]
        Order =1,
        //退单
        [Description("退单")]
        OrderBack =2,
    }
}
