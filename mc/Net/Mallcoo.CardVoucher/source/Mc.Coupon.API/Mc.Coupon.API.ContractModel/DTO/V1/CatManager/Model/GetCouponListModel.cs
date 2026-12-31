using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1
{
    /// <summary>
    /// 获取猫管家可以进行发券你的券列表
    /// </summary>
    public class GetCouponListModel
    {
        /// <summary>
        /// 卡券列表
        /// </summary>
        public List<GetCouponListEntity> CouponList { get; set; }

        ///总条数
        public long Count { get; set; }
    }
}
