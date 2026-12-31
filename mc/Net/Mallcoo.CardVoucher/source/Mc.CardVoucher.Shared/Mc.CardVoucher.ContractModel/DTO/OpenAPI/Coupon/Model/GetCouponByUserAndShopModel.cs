using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.OpenAPI.Coupon
{
    /// <summary>
    /// 获取当前用户在特点商户下可以核销的券列表接口[返回结果]
    /// </summary>
    public class GetCouponByUserAndShopModel
    {
        /// <summary>
        /// 券详情集合
        /// </summary>
        public List<GetCouponByUserAndShop_CouponInfo> CouponInfoList { get; set; }

        /// <summary>
        /// 当前查询条件下的数据总数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public GetCouponByUserAndShopModel()
        {
            CouponInfoList = new List<GetCouponByUserAndShop_CouponInfo>();
        }
    }
}
