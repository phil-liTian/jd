using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 券核销接口[返回结果]
    /// </summary>
    public class UseCouponModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 核销详情集合
        /// </summary>
        public List<UseCoupon_Out> UseInfoList { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public UseCouponModel()
        {
            UseInfoList = new List<UseCoupon_Out>();
        }
    }
}
