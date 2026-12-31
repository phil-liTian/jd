using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// [通过用户ID发券接口]参数
    /// </summary>
    public class SendByOpenUserIDParam : BaseParam
    {
        /// <summary>
        /// 用户信息集合
        /// </summary>
        public List<GetCoupon_UserInfo> UserList { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public SendByOpenUserIDParam()
        {
            UserList = new List<GetCoupon_UserInfo>();
        }
    }
}
