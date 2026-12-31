using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User.Model
{
    /// <summary>
    /// 返回用户AuthTempTicket
    /// </summary>
    public class GetAuthTempTicketModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 用户在当前【开发者账号+项目（集团）】下的唯一标识(相当于用户ID)
        /// </summary>
        public string OpenUserID { get; set; }
        /// <summary>
        /// 临时票据
        /// </summary>
        public string Ticket { get; set; }
    }

    public class GetAuthTempTicketResponse : ResponseModel<GetAuthTempTicketModel>
    {

    }
}