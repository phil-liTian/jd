using Mc.Consume.Service.ContractModel;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Consume.Service.Client
{
    public partial class APIClient
    {
        private static APIClient _instance = null;
        private RpcHttpClient _client;
        //private Func<string> tokenFunc;

        /// <summary>
        /// 获取实例
        /// </summary>
        public static APIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行APIClient.Init初始化方法");
                }
                return _instance;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private APIClient(RpcHttpClient client)
        {
            _client = client;
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new APIClient(client);
        }

        /// <summary>
        /// 消费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ConsumeResponse Consume(ConsumeRequest request)
        {
            var res = _client.Post<ConsumeRequest, ConsumeResponse>(APIUrl.Consume, request);
            return res;
        }
        /// <summary>
        /// 消费接库v2，支持多种支付方式，多种优惠方式
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ConsumeResponse ConsumeV2(ConsumeRequestV2 request)
        {
            var res = _client.Post<ConsumeRequestV2, ConsumeResponse>(APIUrl.ConsumeV2, request);
            return res;
        }
        /// <summary>
        /// 消费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //public ConsumeResponse ConsumeForOpen(ConsumeRequest request)
        //{
        //    var res = _client.Post<ConsumeRequest, ConsumeResponse>(APIUrl.ConsumeForOpen, request);
        //    return res;
        //}

        /// <summary>
        /// 获取消费集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetConsumeListResponse GetConsumeList(GetConsumeListRequest request)
        {
            var res = _client.Post<GetConsumeListRequest, GetConsumeListResponse>(APIUrl.GetConsumeList, request);
            return res;
        }
        /// <summary>
        /// 获取消费数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetConsumeResponse> GetConsume(GetConsumeRequest request)
        {
            var res = _client.Post<GetConsumeRequest, GetConsumeResponse>(APIUrl.GetConsume, request);
            return res;
        }

        /// <summary>
        /// 客服台积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ConsumeResponse ModifyCsTicketBonus(ModifyCsTicketBonusRequest request)
        {
            var res = _client.Post<ModifyCsTicketBonusRequest, ConsumeResponse>(APIUrl.ModifyCsTicketBonus, request);
            return res;
        }

        /// <summary>
        /// 获取消费数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetConsumeResponse GetConsumeByTradeID(GetConsumeByTradeIDRequest request)
        {
            var res = _client.Post<GetConsumeByTradeIDRequest, GetConsumeResponse>(APIUrl.GetConsumeByTradeID, request);
            return res;
        }

        /// <summary>
        /// 拍照积分登记
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public AddPosTicketResponse AddPosTicket(AddPosTicketRequest request)
        {
            var res = _client.Post<AddPosTicketRequest, AddPosTicketResponse>(APIUrl.AddPosTicket, request);
            return res;
        }
    }
}
