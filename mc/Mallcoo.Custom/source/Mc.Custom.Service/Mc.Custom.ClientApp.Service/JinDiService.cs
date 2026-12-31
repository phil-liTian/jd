using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Repository.JinMao;
using Mc.Custom.ClientApp.Service.ContractModel.InnerAuth;
using Mc.Custom.ClientApp.Service.ContractModel.JinMao;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class JinDiService
    {
        public static async Task<ContractModel.ResponseModel<string>> TicketAuth(string ticket)
        {
            var res = await MallCoo.CustomApi.Service.Client.APIClient.GetInstance.TicketAuthCheck(new MallCoo.CustomApi.M.ContractModel.Request.JinDi.TicketAuthCheckRequest
            {
                MallID = 0,
                Ticket = ticket
            });
            if (res.Code == 1)
                return new ContractModel.ResponseModel<string> { Data = res.Data };
            return new ContractModel.ResponseModel<string> { Code = 0, Message = res.Message };
        }

        public static async Task<ContractModel.ResponseModel<MPUserModel>> ThirdMpUserInfo(string accountID)
         {
            var res = await MallCoo.CustomApi.Service.Client.APIClient.GetInstance.QueryThirdUser(new MallCoo.CustomApi.M.ContractModel.Request.JinDi.QueryThirdUserRequest
            {
                AccountID = accountID,
                MallID = 0
            });
            if (res.Code == 1)
                return new ContractModel.ResponseModel<MPUserModel>
                {
                    Data = new MPUserModel
                    {
                        AccountID = res.Data.AccountID,
                        AccountName = res.Data.AccountName,
                        MallIDList = res.Data.MallIDList,
                        Mobile = res.Data.Mobile,
                        OrgName = res.Data.OrgName,
                        OrgNo = res.Data.OrgNo,
                        RealName = res.Data.RealName,
                        RoleCode = res.Data.RoleCode,
                        UserType = res.Data.UserType,
                    }
                };
            return new ContractModel.ResponseModel<MPUserModel> { Code = 0, Message = res.Message };
        }
    }
}
