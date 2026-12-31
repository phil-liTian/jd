using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/****************************************************************

*   作者：景江涛
*   创建时间：2017/11/9 10:11:08
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Pay.Param
{
    public  class SyncOrderParam
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderID { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public int TotalDiscount { get; set; }
        /// <summary>
        /// 使用券列表
        /// </summary>
        public List<Entity.Coupon> CouponList { get; set; }
        /// <summary>
        /// 应付金额
        /// </summary>
        public int PayableAmount { get; set; }

    }


}
