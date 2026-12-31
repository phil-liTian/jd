using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.API.CouponsStateChange
{
    /// <summary>
    /// 券信息【核销撤销接口专用】【参数】
    /// </summary>
    public class CouponInfo_CancelVerification_Param
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商家(商家帐号登录时传入)
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 撤销原因类型
        /// </summary>
        public List<CancelType> CancelTypeList { get; set; }

        /// <summary>
        /// 撤销核销原因描述
        /// </summary>
        public string CancelDesc { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public CouponInfo_CancelVerification_Param()
        {
            CancelTypeList = new List<CancelType>() ;
        }
    }
}
