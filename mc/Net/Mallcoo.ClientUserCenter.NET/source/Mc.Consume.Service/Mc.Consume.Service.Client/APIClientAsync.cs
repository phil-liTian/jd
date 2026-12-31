using Mc.Consume.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Consume.Service.Client
{
    public partial class APIClient
    {
        /// <summary>
        /// 消费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ConsumeResponse> ConsumeAsync(ConsumeRequest request)
        {
            var res = await _client.PostAsync<ConsumeRequest, ConsumeResponse>(APIUrl.Consume, request);
            return res;
        }
        /// <summary>
        /// 消费接库v2，支持多种支付方式，多种优惠方式
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ConsumeResponse> ConsumeV2Async(ConsumeRequestV2 request)
        {
            var res = await _client.PostAsync<ConsumeRequestV2, ConsumeResponse>(APIUrl.ConsumeV2, request);
            return res;
        }
        /// <summary>
        /// 消费ForOpen
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //public async Task<ConsumeResponse> ConsumeForOpenAsync(ConsumeRequest request)
        //{
        //    var res = await _client.PostAsync<ConsumeRequest, ConsumeResponse>(APIUrl.ConsumeForOpen, request);
        //    return res;
        //}


        /// <summary>
        /// 获取消费集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetConsumeListResponse> GetConsumeListAsync(GetConsumeListRequest request)
        {
            var res = await _client.PostAsync<GetConsumeListRequest, GetConsumeListResponse>(APIUrl.GetConsumeList, request);
            return res;
        }
        /// <summary>
        /// 获取消费数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetConsumeResponse> GetConsumeAsync(GetConsumeRequest request)
        {
            var res = await _client.PostAsync<GetConsumeRequest, GetConsumeResponse>(APIUrl.GetConsume, request);
            return res;
        }

        /// <summary>
        /// 客服台积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ConsumeResponse> ModifyCsTicketBonusAsync(ModifyCsTicketBonusRequest request)
        {
            var res = await _client.PostAsync<ModifyCsTicketBonusRequest, ConsumeResponse>(APIUrl.ModifyCsTicketBonus, request);
            return res;
        }

        /// <summary>
        /// 获取消费数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetConsumeResponse> GetConsumeByTradeIDAsync(GetConsumeByTradeIDRequest request)
        {
            var res =await _client.PostAsync<GetConsumeByTradeIDRequest, GetConsumeResponse>(APIUrl.GetConsumeByTradeID, request);
            return res;
        }

        /// <summary>
        /// 拍照积分登记
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AddPosTicketResponse> AddPosTicketAsync(AddPosTicketRequest request)
        {
            var res =await _client.PostAsync<AddPosTicketRequest, AddPosTicketResponse>(APIUrl.AddPosTicket, request);
            return res;
        }
    }
}
