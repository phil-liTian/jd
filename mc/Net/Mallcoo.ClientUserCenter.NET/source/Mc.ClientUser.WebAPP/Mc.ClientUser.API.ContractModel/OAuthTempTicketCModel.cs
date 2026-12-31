using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class OAuthTempTicketCModel
    {
        /// <summary>
        /// 临时票券
        /// </summary>
        public string Ticket { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 集团ID（项目ID）SP_Mall.ProjectConfig.ID
        /// </summary>
        public long ProjectID { get; set; }
    }

    public class OAuthTempTicketRequest : RequestModel
    {
        /// <summary>
        /// Ticket
        /// </summary>
        public string Ticket { get; set; }

        /// <summary>
        /// 用户类型
        /// </summary>
        public UserType type { get; set; }
    }

    public class OAuthTempTicketResponse : ResponseModel<OAuthTempTicketCModel>
    {

    }
}
