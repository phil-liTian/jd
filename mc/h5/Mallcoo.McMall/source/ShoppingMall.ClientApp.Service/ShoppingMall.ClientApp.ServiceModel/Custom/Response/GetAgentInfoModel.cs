using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 获取经销商信息
    /// </summary>
    public class GetAgentInfoModel
    {
        /// <summary>
        /// 经销商名称
        /// </summary>
        public string AgentName { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        public string Contacts { get; set; }

        /// <summary>
        /// 用户类型: 1-普通注册用户 | 2-分销员用户 | 3-经销商用户 | 4-厂商用户 | 5-平台用户 6|服务商 7|员工 8|私定官
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 经销商用户ID
        /// </summary>
        public long UID { get; set; }
    }
}
