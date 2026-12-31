using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Request
{
    /// <summary>
    /// 判断用户是否添加过指定企业微信号
    /// </summary>
    public class CheckMcUserIsFollowerRequest: EnterpriceWXBaseRequest
    {
        /// <summary>
        /// 猫酷用户ID
        /// </summary>
        public long MCUserID { get; set; }

        /// <summary>
        /// 企业微信号配置ID
        /// </summary>
        public long BusinessConfigId { get;set; }
    }
}
