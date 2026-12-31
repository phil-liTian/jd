using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.SHHQGModel;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    [CheckUserToken]
    public class SHHQGVirtualCardController : BaseApiController
    {
        private HQGVirtualCardService VirtualCardService => new HQGVirtualCardService();
        /// <summary>
        /// 储值卡列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<QueryBindVirtualCardRespose> QueryVirtualCardIsBind(QueryVirtualCardRequest request)
        {
            request.UserID = UID;
            return await VirtualCardService.QueryVirtualCardIsBind(request);
        }
        /// <summary>
        /// 绑定成功页面
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<QueryVirtualCardRespose> QueryVirtualCardIsBindByCardCode(QueryVirtualCardRequest request)
        {
            request.UserID = UID;
            return await VirtualCardService.QueryVirtualCardIsBindByCardCode(request);
        }
        /// <summary>
        /// 绑定储值卡页面
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<QueryVirtualCardRespose> QueryVirtualCardAndBind(QueryVirtualCardRequest request)
        {
            request.UserID = UID;
            return await VirtualCardService.QueryVirtualCardAndBind(request);
        }

        /// <summary>
        /// 查询卡信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<QueryVirtualCardRespose> QueryVirtualCard(QueryVirtualCardRequest request)
        {
            request.UserID = UID;
            return await VirtualCardService.QueryVirtualCard(request);
        }

        /// <summary>
        /// 获取支付信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<QueryVirtualCardPayRespose> QueryVirtualCardPay(QueryVirtualCardRequest request)
        {
            request.UserID = UID;
            return await HQGVirtualCardService.QueryVirtualCardPay(request);
        }

        /// <summary>
        /// 储值卡详情
        /// 消费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<QueryConsumeLogResponse> QueryConsumeLog(QueryConsumeLogRequest request)
        {
            request.UserID = UID;
            return await HQGVirtualCardService.QueryConsumeLog(request);
        }
        /// <summary>
        /// 储值卡详情
        /// 退还
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<QueryReturnLogResponse> QueryReturnLog(QueryConsumeLogRequest request)
        {
            request.UserID = UID;
            return await HQGVirtualCardService.QueryReturnLog(request);
        }
        /// <summary>
        /// 解绑储值卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<QueryVirtualCardRespose> VirtualCardDeleteBind(QueryVirtualCardRequest request)
        {
            request.UserID = UID;
            return await VirtualCardService.VirtualCardDeleteBind(request);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<QueryVConsumeResultRespose> QueryVConsumeResult(QueryVConsumeResultRequest request)
        {
            request.UserID = UID;
            return await HQGVirtualCardService.QueryVConsumeResult(request);
        }
    }
}
