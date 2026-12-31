using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.CDRH;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class CDRHService
    {
        public async static Task<QueryVoucherInfoResponse> QueryVoucherInfo(QueryVoucherInfoRequest request)
        {
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1)
            {
                return new QueryVoucherInfoResponse() { Code = user.Code, Message = user.Message };
            }
            var res = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.Any((request.MallID), "QueryVoucherInfo", new List<string> {
                user.Data.Mobile
            })).ConfigureAwait(false);
            if (res.m == 1)
            {
                try
                {
                    var resData = JsonConvert.DeserializeObject<QueryVoucherInfo>(res.d.Response);
                    return new QueryVoucherInfoResponse() { Data = resData.infos };
                }
                catch
                {
                    return new QueryVoucherInfoResponse() { Code = -1, Message = "请求错误" };
                }
            }
            return new QueryVoucherInfoResponse() { Code = 0, Message = res._e };
        }
    }
}
