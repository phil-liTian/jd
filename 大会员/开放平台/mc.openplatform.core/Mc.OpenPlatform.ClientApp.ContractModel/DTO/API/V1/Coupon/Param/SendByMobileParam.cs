using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// [通过手机号码发券接口]参数
    /// </summary>
    public class SendByMobileParam : BaseParam
    {
        /// <summary>
        /// 用户信息集合
        /// </summary>
        public List<GetCoupon_UserInfo> UserList { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public SendByMobileParam()
        {
            UserList = new List<GetCoupon_UserInfo>();
        }
    }
}
