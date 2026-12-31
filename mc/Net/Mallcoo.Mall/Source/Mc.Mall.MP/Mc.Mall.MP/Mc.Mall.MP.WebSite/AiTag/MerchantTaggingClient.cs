using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Raven.Rpc.HttpProtocol;

namespace Mc.Mall.MP.WebSite.AiTag
{
    /// <summary>与站点其他服务客户端一致，使用 ServiceConfig.Init + RpcHttpClient。</summary>
    public sealed class MerchantTaggingClient
    {
        private static MerchantTaggingClient _instance;
        private readonly RpcHttpClient _client;
        private const string ChatNoStreamUrl = "/scenario/v2/chatNoStream";

        private MerchantTaggingClient(RpcHttpClient client)
        {
            _client = client;
        }

        public static MerchantTaggingClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new InvalidOperationException("请先初始化 MerchantTagging AIGC 客户端");
                }
                return _instance;
            }
        }

        public static void Init(RpcHttpClient client)
        {
            if (client == null)
            {
                throw new ArgumentNullException(nameof(client));
            }
            _instance = new MerchantTaggingClient(client);
        }

        public static RequestSpec CreateRequest(long mallId, long userId, string merchantId, string name, string alias,
            string firstCategory, string secondCategory, string description)
        {
            return MerchantTaggingRequestFactory.Create(mallId, userId, merchantId, name, alias,
                firstCategory, secondCategory, description);
        }

        /// <summary>单商户和批量共用一次 AIGC 调用，按商户 ID 返回生成结果。</summary>
        public async Task<Dictionary<string, MerchantTaggingOutcome>> GenerateAsync(RequestSpec request,
            IEnumerable<string> merchantIds)
        {
            var response = await _client.PostAsync<RequestSpec, ResultVO<BizResult<ResponseChoices>>>(ChatNoStreamUrl, request);
            return MerchantTaggingResult.ParseBatch(response, merchantIds);
        }
    }
}
