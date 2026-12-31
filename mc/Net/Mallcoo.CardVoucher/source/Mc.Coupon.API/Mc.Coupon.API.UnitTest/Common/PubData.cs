using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.UnitTest
{
    /// <summary>
    /// 测试公用数据
    /// </summary>
    public static class PubData
    {
        /// <summary>
        /// 核销券标准流程券码对象集合
        /// </summary>
        public static List<UseCoupon_Input> UseCoupon_Standard_VCodeList = null;


        /// <summary>
        /// 发券用户ID
        /// </summary>
        public static long Send_UserID = 0;
        /// <summary>
        /// 发券 三级事务ID
        /// </summary>
        public static string Send_BusinessID = string.Empty;
    }
}
