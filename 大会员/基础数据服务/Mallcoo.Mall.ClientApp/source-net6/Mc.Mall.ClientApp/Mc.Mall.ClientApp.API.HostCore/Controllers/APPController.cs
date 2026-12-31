using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// App调用接口
    /// </summary>
    /// <remarks>
    /// 消息中心1.0（msg.service.mallcoo.cn）已下线，消息相关接口保留路由、入参、返回结构不变，
    /// 统一返回空数据 + 成功，避免客户端报错。
    /// </remarks>
    [ApiController]
    [Route("[controller]/[action]")]
    public class APPController : BaseApiController
    {
        private readonly AppVersionService avService;
        private readonly APPAdvertisementService appAdvertisementService;

        public APPController(AppVersionService avService, APPAdvertisementService appAdvertisementService)
        {
            this.avService = avService;
            this.appAdvertisementService = appAdvertisementService;
        }

        /// <summary>
        /// App推送消息消费者信息
        /// </summary>
        /// <remarks>
        /// 消息中心1.0已下线，不再注册推送消费者，直接返回成功。
        /// </remarks>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public Task<AppPushMsgConsumerRModel> SetPushMsgConsumer(AppPushMsgConsumerModel request)
        {
            return Task.FromResult(new AppPushMsgConsumerRModel { Data = true });
        }

        /// <summary>
        /// 获取用户APP消息未读条数
        /// </summary>
        /// <remarks>
        /// 消息中心1.0已下线，恒返回0条未读。
        /// </remarks>
        [CheckUserToken]
        [HttpPost]
        //public async Task<ResponseModel<int>> GetUnReaderCount(MessageRequest request)
        public Task<GetCountResponse> GetUnReaderCount(MessageRequest request)
        {
            return Task.FromResult(new GetCountResponse { Data = 0 });
        }

        /// <summary>
        /// 获取消息列表
        /// </summary>
        /// <remarks>
        /// 消息中心1.0已下线，恒返回空列表。
        /// </remarks>
        [CheckUserToken]
        [HttpPost]
        public Task<GetMessageHistoryPageResponse> GetMessages(MessageListRequest request)
        {
            return Task.FromResult(new GetMessageHistoryPageResponse
            {
                Data = MessageResultHelper.EmptyPage(request.IsPaging, request.PageIndex, request.PageSize)
            });
        }

        /// <summary>
        /// 标记消息已读
        /// </summary>
        /// <remarks>
        /// 消息中心1.0已下线，无实际动作，直接返回成功。
        /// </remarks>
        [CheckUserToken]
        [HttpPost]
        public Task<GetDataIsTrueResponse> ReadMessage(MessageReadRequest request)
        {
            return Task.FromResult(new GetDataIsTrueResponse { Data = true });
        }

        /// <summary>
        /// 清空未读
        /// </summary>
        /// <remarks>
        /// 消息中心1.0已下线，无实际动作，直接返回成功。
        /// </remarks>
        [CheckUserToken]
        [HttpPost]
        public Task<GetDataIsTrueResponse> ClearUnReadMsg(MessageRequest request)
        {
            return Task.FromResult(new GetDataIsTrueResponse { Data = true });
        }

        /// <summary>
        /// 删除单条消息
        /// </summary>
        /// <remarks>
        /// 消息中心1.0已下线，无实际动作，直接返回成功。
        /// </remarks>
        [CheckUserToken]
        [HttpPost]
        public Task<GetDataIsTrueResponse> RemoveMsg(MessageReadRequest request)
        {
            return Task.FromResult(new GetDataIsTrueResponse { Data = true });
        }

        /// <summary>
        /// 批量删除消息
        /// </summary>
        /// <remarks>
        /// 消息中心1.0已下线，无实际动作，直接返回成功。
        /// </remarks>
        [CheckUserToken]
        [HttpPost]
        public Task<GetDataIsTrueResponse> RemoveMsgs(BatchMsgReadRequest request)
        {
            return Task.FromResult(new GetDataIsTrueResponse { Data = true });
        }

        /// <summary>
        /// 批量标记已读
        /// </summary>
        /// <remarks>
        /// 消息中心1.0已下线，无实际动作，直接返回成功。
        /// </remarks>
        [CheckUserToken]
        [HttpPost]
        public Task<GetDataIsTrueResponse> ReadMsgs(BatchMsgReadRequest request)
        {
            return Task.FromResult(new GetDataIsTrueResponse { Data = true });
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
