using Mc.Consume.Service.ContractModel;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using ApiCModel = Mc.ClientUser.API.ContractModel;

namespace Mc.ClientUser.API.HostCore.Controllers
{
    /// <summary>
    /// 消费
    /// </summary>
    public class ConsumeController: BaseApiController
    {
        /// <summary>
        /// 消费列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetConsumeListResponse> GetList(ApiCModel.GetConsumeListRequest request)
        {
            GetConsumeListRequest req = new GetConsumeListRequest()
            {
                MallID = request.MallID,
                UserID = UID,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize
            };
            GetConsumeListResponse result = await Mc.Consume.Service.Client.APIClient.GetInstance.GetConsumeListAsync(req);
            
            return result;
        }
    }
}
