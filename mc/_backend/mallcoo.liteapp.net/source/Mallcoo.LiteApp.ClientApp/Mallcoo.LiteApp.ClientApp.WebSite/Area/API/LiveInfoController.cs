using Mallcoo.LiteApp.ClientApp.WebSite.Models;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Area.API
{
    /// <summary>
    ///小程序直播数据列表
    /// </summary>
    [Route("api/LiveInfo")]
    public class LiveInfoController : ApiControllerBase
    {
        [HttpPost]
        [Route("PageList")]
        public async Task<Models.ResponseModel<LiveInfoPageListModel>> GetLiveInfoPageList(PageLiveInfoListRequest request)
        {
            Models.ResponseModel<LiveInfoPageListModel> result = new Models.ResponseModel<LiveInfoPageListModel>();
            var response = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetPageLiveinfoListAsync(request);
            result = new Models.ResponseModel<LiveInfoPageListModel>()
            {
                Code = (int)response.Code,
                Message = response.Message,
                Data = new LiveInfoPageListModel()
                {
                    TotalCount = response.Data == null ? 0 : response.Data.TotalCount,
                    Data = response.Data == null ? null : response.Data.Data
                }
            };
            return result;
        }

        [HttpPost]
        [Route("GoodsIsLive")]
        public async Task<Models.ResponseModel<GoodsIsLiveModel>> GetGoodsIsLive(GoodsIsLiveRequest request)
        {
            Models.ResponseModel<GoodsIsLiveModel> result = new Models.ResponseModel<GoodsIsLiveModel>();
            var response = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetGoodsIsLiveAsync(request);
            result = new Models.ResponseModel<GoodsIsLiveModel>()
            {
                Code = (int)response.Code,
                Message = response.Message,
                Data = new GoodsIsLiveModel()
                {
                     IsLive = response.Data == null ? false : response.Data.IsLive,
                     RoomId = response.Data == null ? 0 : response.Data.RoomId
                }
            };
            return result;
        }
    }
}