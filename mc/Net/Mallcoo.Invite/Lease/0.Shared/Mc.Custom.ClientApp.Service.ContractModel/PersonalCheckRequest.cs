using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    public class PersonalCheckRequest : BaseRequest
    {
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName;

        /// <summary>
        /// 身份证号
        /// </summary>
        public string IdCard;
    }
}
