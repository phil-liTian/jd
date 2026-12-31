using Mallcoo.LiteApp.API.Service;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.API.HostCore.Area.Controllers
{
    [Route("LiveInfo")]
    public class LiveInfoController : ApiControllerBase
    {
        private LiveInfoService _liveInfoService;


        public LiveInfoController()
        {
            _liveInfoService = new LiveInfoService();
        }

        [HttpPost]
        [Route("PageList")]
        public async Task<APIResponse<PageLiveInfoListModel>> GetPageLiveInfoList(PageLiveInfoListRequest request)
        {
            APIResponse<PageLiveInfoListModel> response = new APIResponse<PageLiveInfoListModel>()
            {
                Code = ApiReponseCode.Success,
                Data = new PageLiveInfoListModel()
            };
            var pageData = await _liveInfoService.GetPageLiveInfoList(request.AppId, request.MallId, request.PageSize, request.PageIndex);

            response.Data = pageData;
            return response;
        }

        [HttpPost]
        [Route("GoodsIsLive")]
        public async Task<APIResponse<GoodsIsLiveModel>> GetGoodsIsLive(GoodsIsLiveRequest request)
        {
            APIResponse<GoodsIsLiveModel> response = new APIResponse<GoodsIsLiveModel>();
            var goodsIsLiveData = await _liveInfoService.GetGoodsIsLive(request.AppId, request.MallId, request.SystemId, request.GoodsId);
            response.Data = goodsIsLiveData;
            return response;
        }

    }
}
