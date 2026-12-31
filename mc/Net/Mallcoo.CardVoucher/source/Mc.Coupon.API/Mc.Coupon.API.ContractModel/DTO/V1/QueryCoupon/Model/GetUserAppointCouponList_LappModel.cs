using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 获取某商场下用户指定的券 出参
    /// </summary>
    public class GetUserAppointCouponList_LappModel
    {
        /// <summary>
        /// 实体集合
        /// </summary>
        public List<GetUserAppointCouponList_Lapp_Out> GetUserAppointCoupon_LappOutList { get; set; }
    }
}
