using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class UserBonusCModel
    {
 
    }

    public class UserExpiredBounsTipsRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
    }

    /// <summary>
    /// 用户到期积分Response
    /// </summary>
    public class UserExpiredBounsTipsResponse : ResponseModel<UserExpiredBounsCModel>
    {
        
    }

    public class UserExpiredBounsCModel
    {
        /// <summary>
        /// 用户到期积分提示
        /// </summary>
        public string ExpiredBounsTips { get; set; }
    }
}
