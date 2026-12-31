using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI
{
    /// <summary>
    /// 获取当前用户在特点商户下可以核销的券列表接口[参数]
    /// </summary>
    public class GetCouponByUserAndShopParam : BaseParam_Page
    {
        /// <summary>
        /// 券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
    }
}
