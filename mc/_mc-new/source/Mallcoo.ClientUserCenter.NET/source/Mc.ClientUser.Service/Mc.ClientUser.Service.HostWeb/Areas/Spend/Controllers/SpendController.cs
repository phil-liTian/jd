using Mc.ClientUser.Service.HostWeb.Controllers;
using Mc.ClientUser.Service.HostWeb.Filters;
using Mc.Consume.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Areas.Spend.Controllers
{
    public class SpendController : BaseApiController
    {
        /// <summary>
        /// 消费接库v2，支持多种支付方式，多种优惠方式
        /// </summary>
        /// <param name="requestV2"></param>
        /// <returns></returns>
        [HttpPost]
        [BlowMall]
        public async Task<ConsumeResponse> ConsumeV2(ConsumeRequestV2 requestV2)
        {
            var res = await Mc.Consume.Service.ConsumeService.ConsumeV2(requestV2);
            return res;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [BlowMall]
        public async Task<ConsumeResponse> Consume(ConsumeRequest request)
        {
            var res = await Mc.Consume.Service.ConsumeService.Consume(request);
            return res;
        }

        /// <summary>
        /// 获取消费积分记录（内部服务调用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetConsumeListResponse> GetConsumeList(GetConsumeListRequest request)
        {
            var res = await Mc.Consume.Service.ConsumeService.GetConsumeList(request);
            return res;
        }
        /// <summary>
        /// 获取消费积分记录（开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetConsumeListResponseForOpen> GetConsumeListForOpen(GetConsumeListRequestForOpen request)
        {
            var res = await Mc.Consume.Service.ConsumeService.GetConsumeListForOpen(request);
            return res;
        }
        /// <summary>
        /// 消费接口ForOpen
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //[HttpPost]
        //public async Task<ConsumeResponse> ConsumeForOpen(ConsumeRequest request)
        //{
        //    var res = await Mc.Consume.Service.ConsumeService.ConsumeForOpen(request);
        //    return res;
        //}

        /// <summary>
        /// 获取消费数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetConsumeResponse> GetConsume(GetConsumeRequest request)
        {
            var res = await Mc.Consume.Service.ConsumeService.GetConsume(request);
            return res;
        }

        /// <summary>
        /// 客服台积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ConsumeResponse> ModifyCsTicketBonus(ModifyCsTicketBonusRequest request)
        {
            var res = await Mc.Consume.Service.ConsumeService.ModifyCsTicketBonus(request);
            return res;
        }

        /// <summary>
        /// 获取消费数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetConsumeResponse> GetConsumeByTradeID(GetConsumeByTradeIDRequest request)
        {
            var res = await Mc.Consume.Service.ConsumeService.GetConsumeByTradeID(request);
            return res;
        }

        /// <summary>
        /// 拍照积分登记
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<AddPosTicketResponse> AddPosTicket(AddPosTicketRequest request)
        {
            var res = await Mc.Consume.Service.ConsumeService.AddPosTicket(request);
            return res;
        }
    }
}
