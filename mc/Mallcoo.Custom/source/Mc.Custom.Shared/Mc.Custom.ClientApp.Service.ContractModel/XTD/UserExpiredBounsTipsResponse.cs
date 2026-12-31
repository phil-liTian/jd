using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    public class UserExpiredBounsTipsResponse : ResponseModel<UserExpiredBounsCModel>
    {
    }

    public class UserExpiredBounsCModel
    {
        /// <summary>
        /// 用户到期积分提示
        /// </summary>
        public string ExpiredBounsTips { get; set; }
        /// <summary>
        /// 用户到期积分组件跳转链接
        /// </summary>
        public string ExpiredBounsTipsUrl { get; set; }
    }
}
