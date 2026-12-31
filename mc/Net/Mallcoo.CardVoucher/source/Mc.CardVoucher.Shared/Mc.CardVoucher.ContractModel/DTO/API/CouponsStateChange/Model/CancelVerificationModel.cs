using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.API.CouponsStateChange
{
    /// <summary>
    /// [核销撤销接口]返回结果
    /// </summary>
    public class CancelVerificationModel
    {
        /// <summary>
        /// 撤销券操作结果集合
        /// </summary>
        public List<CouponInfo_CancelVerification_Model> CouponInfoList { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public CancelVerificationModel()
        {
            CouponInfoList = new List<CouponInfo_CancelVerification_Model>();
        }
    }
}
