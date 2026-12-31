using Mc.Custom.ClientApp.Service.ContractModel.MemberPlus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class XLCService
    {
        public async static Task<MemberPlusChangeStatusResponse> MemberPlusChangeStatus(MemberPlusChangeStatusModel request, ClientUser.Service.ContractModel.UserCModel userInfo = null)
        {
            var result = new MemberPlusChangeStatusResponse();
            if (userInfo == null)
            {
                var userInfoResult = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = request.Mallid,
                    UID = request.Userid
                });
                if (userInfoResult.Code != 1)
                {
                    result.Code = 0;
                    result.Message = userInfoResult.Message;
                    return result;
                }
                userInfo = userInfoResult.Data;
            }
            var anyResult = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.Any(request.Mallid, "MembershipChange", new List<string>() { request.RequestId, userInfo.Mobile, request.ChangeType + "", request.EventTime.ToString("yyyy-MM-dd HH:mm:ss"), request.FirstBuyTime.ToString("yyyy-MM-dd HH:mm:ss"), request.ExpireTime.ToString("yyyy-MM-dd HH:mm:ss"), request.Desc })).ConfigureAwait(false);
            if (anyResult.m != 1)
            {
                result.Code = 0;
                result.Message = anyResult._e;
            }
            return result;
        }
    }
}
