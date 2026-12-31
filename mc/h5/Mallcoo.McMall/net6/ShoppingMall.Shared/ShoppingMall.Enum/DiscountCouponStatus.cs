using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    public enum DiscountCouponStatus:int
    {
        /// <summary>
        /// 上线
        /// </summary>
        Online=1,
        /// <summary>
        /// 下线
        /// </summary>
        OffLine=2,
        /// <summary>
        /// 删除
        /// </summary>
        deleted=99
    }
}
