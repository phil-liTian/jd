using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// App调用接口
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class APPController : BaseApiController
    {
        /// <summary>
        /// App推送消息消费者信息Service
        /// </summary>
        private readonly AppPMCService appSer;
        private readonly AppVersionService avService;
        private readonly APPAdvertisementService appAdvertisementService;

        public APPController(AppPMCService appSer, AppVersionService avService, APPAdvertisementService appAdvertisementService)
        {
            this.appSer = appSer;
            this.avService = avService;
            this.appAdvertisementService = appAdvertisementService;
        }

        /// <summary>
        /// App推送消息消费者信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public Task<AppPushMsgConsumerRModel> SetPushMsgConsumer(AppPushMsgConsumerModel request)
        {
            return appSer.CheckData(request, UID);
        }
        [CheckUserToken]
        [HttpPost]
        //public async Task<ResponseModel<int>> GetUnReaderCount(MessageRequest request)
        public async Task<GetCountResponse> GetUnReaderCount(MessageRequest request)
        {
            return await appSer.GetCount(request, UID);
        }
        [CheckUserToken]
        [HttpPost]
        public async Task<GetMessageHistoryPageResponse> GetMessages(MessageListRequest request)
        {
            return await appSer.GetMessages(request, UID);
        }
        [CheckUserToken]
        [HttpPost]
        public async Task<GetDataIsTrueResponse> ReadMessage(MessageReadRequest request)
        {
            return await appSer.ReadMessage(request, UID);
        }
        [CheckUserToken]
        [HttpPost]
        public async Task<GetDataIsTrueResponse> ClearUnReadMsg(MessageRequest request)
        {
            return await appSer.ClearUnReadMsg(request, UID);
        }
        [CheckUserToken]
        [HttpPost]
        public async Task<GetDataIsTrueResponse> RemoveMsg(MessageReadRequest request)
        {
            return await appSer.RemoveMsg(request, UID);
        }
        [CheckUserToken]
        [HttpPost]
        public async Task<GetDataIsTrueResponse> RemoveMsgs(BatchMsgReadRequest request)
        {
            return await appSer.RemoveMsgs(request, UID);
        }
        [CheckUserToken]
        [HttpPost]
        public async Task<GetDataIsTrueResponse> ReadMsgs(BatchMsgReadRequest request)
        {
            return await appSer.ReadMsgs(request, UID);
        }

        #region 版本管理
        /// <summary>
        /// 根据AppType（AppID）获取 AppVersion
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetAppVersionResponse> GetAppVersion(GetAppVersionRequest request)
        {
            return avService.GetAppVersion(request.appId, request.ds);
        }
        #endregion

        #region app广告
        [HttpPost]
        public async Task<APPAdvertisementResponse> GetAPPAdvertisement(GetAPPAdvertisementRequest request)
        {
            return await appAdvertisementService.GetAPPAdvertisement(request);
        }
        #endregion
    }
}
