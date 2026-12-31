using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI
{
    /// <summary>
    /// [多券领取接口]参数
    /// </summary>
    public class GetMultiCouponParam : BaseParam
    {
        /// <summary>
        /// 用户信息集合
        /// </summary>
        public List<GetCoupon_UserInfo> UserList { get; set; }

        /// <summary>
        /// 领取平台
        /// </summary>
        public CouponChangePlatform ChangePlatform { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public GetMultiCouponParam()
        {
            UserList = new List<GetCoupon_UserInfo>();
        }
    }


    /// <summary>
    /// 发券参数
    /// </summary>
    public class SendCouponUserParam
    {
        /// <summary>
        /// 用户名称
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// Tracing
        /// </summary>
        public string TracID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

    }

}