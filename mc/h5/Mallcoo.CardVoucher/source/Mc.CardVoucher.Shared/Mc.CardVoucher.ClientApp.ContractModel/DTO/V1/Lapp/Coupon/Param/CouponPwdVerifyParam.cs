using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon.Param
{
    /// <summary>
    /// 券核销条件
    /// </summary>
    /// <summary>
    public class CouponPwdVerifyParam : LappBasePagingParam
    {
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string vcode { get; set; }

        /// <summary>
        /// 核销口令
        /// </summary>
        public string pwd { get; set; }

        /// <summary>
        /// 变更平台
        /// </summary>
        public int ChangeChannel { get; set; }
    }
}
