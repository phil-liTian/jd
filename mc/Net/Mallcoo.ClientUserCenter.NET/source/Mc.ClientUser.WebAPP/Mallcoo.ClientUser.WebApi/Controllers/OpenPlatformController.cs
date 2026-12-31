using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.API.Repository;
using Mc.Mall.Code;
using Mc.Mall.Enum.OpenPlatform;
using Microsoft.AspNetCore.Mvc;


namespace Mc.ClientUser.API.HostCore.Controllers
{
    /// <summary>
    /// 开放平台
    /// </summary>
    public class OpenPlatformController : BaseApiController
    {
        private static OAuthTempTicketRepo oauthTempTicketRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OAuthTempTicketRepo>();
            }
        }


        #region 通过【Ticket + UserType】查询Ticket
        /// <summary>
        /// 查询Ticket
        /// </summary>
        /// <param name="Ticket">Ticket</param>
        /// <param name="type">用户类型</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<OAuthTempTicketResponse> GetOAuthTempTicket(string Ticket, UserType type = UserType.SP_Lapp)
        {
            OAuthTempTicketResponse res = new OAuthTempTicketResponse();
            var resTicket = await oauthTempTicketRepo.GetTicket(Ticket, type);
            if (resTicket != null)
            {
                res.Code = CodeEnum.Success.GetValue();
                res.Data = new OAuthTempTicketCModel()
                {
                    UserID = resTicket.UserID,
                    ProjectID = resTicket.ProjectID,
                    Ticket = resTicket.Ticket
                };
            }
            return res;
        }
        #endregion
    }
}
