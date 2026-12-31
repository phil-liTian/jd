using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Response
{
    /// <summary>
    /// 获取商场授权信息
    /// </summary>
    public class GetMallAuthorizeModel
    {
        /// <summary>
        /// 企业ID
        /// </summary>
        public string CorpId { get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        public string AgentId { get; set; }

        /// <summary>
        /// 应用Secret
        /// </summary>
        public string Secret { get; set; }
    }
}
