using Mallcoo.LiteApp.ClientApp.WebSite.Models;
using Mc.Mobile.API.Util.Filters;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User.Param;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Area.API
{
    /// <summary>
    /// OAuth
    /// </summary>
    public class OAuthController : ApiRouteControllerBase
    {
        /// <summary>
        /// 生成临时票据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<CheckIsUserAuthoredResponse> GetTicket(GetTicketRequest request)
        {
            CheckIsUserAuthoredResponse result = new CheckIsUserAuthoredResponse();
            result.Data = new CheckIsUserAuthoredCModel();
            //检查接口权限
            CheckAPIAuthorityParam reqCA = new CheckAPIAuthorityParam()
            {
                AppID = request.AppID,
                PublicKey = request.PublicKey
            };
            var resCA = await Mc.OpenPlatform.Service.Client.APIClient.GetInstance.CheckAPIAuthorityAsync(reqCA);
            if (resCA.Code != 1)
            {
                result.Code = resCA.Code;
                result.Message = resCA.Message;
                return result;
            }
            var resCAdata = resCA.Data;
            //根据UserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）生成临时票据 如果用户不存在，则新增一条，同时新增Ticket返回
            GetTicketByDevIDParam reqTicket = new GetTicketByDevIDParam()
            {
                MallID = resCAdata.MallID,
                DevID = resCAdata.DevID,
                UserID = UID
            };
            var resTicket = await Mc.OpenPlatform.Service.Client.APIClient.GetInstance.GetTicketByDevIDAsync(reqTicket);
            if(resTicket.Code != 1)
            {
                result.Code = resTicket.Code;
                result.Message = resTicket.Message;
                return result;
            }
            result.Data.Ticket = resTicket.Data.Ticket;

            return result;
        }

        /// <summary>
        /// 检查对应的用户是否已做过授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<CheckIsUserAuthoredResponse> CheckIsUserAuthored(GetTicketRequest request)
        {
            CheckIsUserAuthoredResponse result = new CheckIsUserAuthoredResponse();
            result.Data = new CheckIsUserAuthoredCModel();
            //检查接口权限
            CheckAPIAuthorityParam reqCA = new CheckAPIAuthorityParam()
            {
                AppID = request.AppID,
                PublicKey = request.PublicKey
            };
            var resCA = await Mc.OpenPlatform.Service.Client.APIClient.GetInstance.CheckAPIAuthorityAsync(reqCA);
            if (resCA.Code != 1)
            {
                result.Code = resCA.Code;
                result.Message = resCA.Message;
                return result;
            }
            var resCAdata = resCA.Data;
            result.Data.DevLogo = resCAdata.DevLogo;
            result.Data.DevName = resCAdata.DevName;

            //根据UserID + DevID + MallID检查对应的用户是否已做过授权
            GetTicketByDevIDParam reqCIUA = new GetTicketByDevIDParam()
            {
                MallID = request.MallID,
                DevID = resCAdata.DevID,
                UserID = UID
            };
            var resCIUA=await Mc.OpenPlatform.Service.Client.APIClient.GetInstance.CheckIsUserAuthoredAsync(reqCIUA);
            if (resCIUA.Code != 1)
            {
                result.Code = resCIUA.Code;
                result.Message = resCIUA.Message;
                return result;
            }
            var isAuth = resCIUA.Data.IsAuth;
            result.Data.IsAuth = isAuth;

            //如果该用户已授权，则生成ticket
            if (isAuth)
            {
                //根据UserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）生成临时票据 如果用户不存在，则新增一条，同时新增Ticket返回
                GetTicketByDevIDParam reqTicket = new GetTicketByDevIDParam()
                {
                    MallID = resCAdata.MallID,
                    DevID = resCAdata.DevID,
                    UserID = UID
                };
                var resTicket = await Mc.OpenPlatform.Service.Client.APIClient.GetInstance.GetTicketByDevIDAsync(reqTicket);
                if (resTicket.Code != 1)
                {
                    result.Code = resTicket.Code;
                    result.Message = resTicket.Message;
                    return result;
                }
                result.Data.OpenUserID = resTicket.Data.OpenUserID;
                result.Data.Ticket = resTicket.Data.Ticket;
            }
            return result;
        }
    }
}