using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
{
    public class UserTokenCModel
    {
    }

    public class CheckTokenCModel 
    {
        /// <summary>
        /// 是否有效
        /// </summary>
        public bool IsValid { get; set; }
    }

    public class CheckTokenRequest : RequestModel 
    {
        /// <summary>
        /// Token
        /// </summary>
        public string Token { get; set; }
    }
    public class CheckTokenV2Request : RequestModel
    {
        /// <summary>
        /// Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 会员卡上的外部编号
        /// </summary>
        public string RefID { get; set; }
    }
    public class CheckTokenResponse : ResponseModel<CheckTokenCModel> 
    {
        
    }
}
