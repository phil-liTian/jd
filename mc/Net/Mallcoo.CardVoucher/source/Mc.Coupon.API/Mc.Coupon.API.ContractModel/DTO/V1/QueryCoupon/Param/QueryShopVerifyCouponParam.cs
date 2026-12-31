using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 查询当前商场可以使用的券列表入参
    /// </summary>
    public class QueryShopVerifyCouponParam : BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 核销商户ID
        /// </summary>
        public long OperatorShopID { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 每页展示数量
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public QueryShopVerifyCouponParam()
        {
            PageSize = 10;
            PageIndex = 1;
        }
    }
}
