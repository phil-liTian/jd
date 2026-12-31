using Mc.Market.Client.Contract;
using Mc.Market.Client.Contract.Request;
using Mc.Market.Client.Contract.Response;
using Raven.Rpc.HttpProtocol;

namespace Mc.Market.Client
{
    /// <summary>
    /// 支付中心的客户端
    /// </summary>
    public class McMarketServiceClient
    {
        #region 初始化

        private static McMarketServiceClient _instance = null;
        private RpcHttpClient _client;

        #endregion

        #region 获取实例

        /// <summary>
        /// 获取实例
        /// </summary>
        public static McMarketServiceClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行" + nameof(McMarketServiceClient) + ".Init初始化方法");
                }
                return _instance;
            }
        }

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private McMarketServiceClient(RpcHttpClient client)
        {
            _client = client;
        }

        #endregion

        #region 初始化方法

        /// <summary>
        /// 初始化方法
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new McMarketServiceClient(client);
        }

        #endregion

        /// <summary>
        /// 单个商品判断其是否属于活动商品
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="goodsId"></param>
        /// <param name="businessType"></param>
        /// <returns></returns>
        public async Task<MarketResponseModel<ActivityGoodsCheckResponse>> CheckSingleActivityGoodsAsync(ActivityGoodsCheckRequest request)
        {
            string methodPath = "activityGoods/activityGoodsCheckSingle";
            return await _client.PostAsync<ActivityGoodsCheckRequest, MarketResponseModel<ActivityGoodsCheckResponse>>(methodPath, request);
        }

        /// <summary>
        /// 检查营销活动机会
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MarketResponseModel<MarketingCheckChanceResponse>> MarketingCheckChance(MarketingCheckChanceRequest request)
        {
            string methodPath = "chanceCheckController/chanceCheck";
            return await _client.PostAsync<MarketingCheckChanceRequest, MarketResponseModel<MarketingCheckChanceResponse>>(methodPath, request);
        }

        /// <summary>
        /// 营销活动下单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="goodsId"></param>
        /// <param name="businessType"></param>
        /// <returns></returns>
        public async Task<MarketResponseModel<CreatOrderResponse>> CreateOrderAsync(CreateOrderRequest request)
        {
            string methodPath = "order/createOrder";
            return await _client.PostAsync<CreateOrderRequest, MarketResponseModel<CreatOrderResponse>>(methodPath, request);
        }
        /// <summary>
        /// 异步回滚订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MarketResponseModel<RollBackOrderResponse>> RollBackOrderAsync(RollBackOrderRequest request)
        {
            string methodPath = "order/rollBack";
            return await _client.PostAsync<RollBackOrderRequest, MarketResponseModel<RollBackOrderResponse>>(methodPath, request);
        }

        /// <summary>
        /// 根据商品列表查询相关商品营销信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MarketResponseModel<GetActivityGoodsListTocResponse>> GetActivityGoodsListToc(GetActivityGoodsListTocRequest request)
        {
            string methodPath = "activityGoods/getActivityGoodsListToc";
            return await _client.PostAsync<GetActivityGoodsListTocRequest, MarketResponseModel<GetActivityGoodsListTocResponse>>(methodPath, request);
        }

        /// <summary>
        /// 查询商品涉及的活动信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MarketResponseModel<GetGoodsActivityInfoListToCResponse>> GetGoodsActivityInfoListToC(GetGoodsActivityInfoListToCRequest request)
        {
            string methodPath = "activityInfo/getGoodsActivityInfoListToC";
            return await _client.PostAsync<GetGoodsActivityInfoListToCRequest, MarketResponseModel<GetGoodsActivityInfoListToCResponse>>(methodPath, request);
        }


        /// <summary>
        /// 获取全局限量购机会型活动接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MarketResponseModel<GetQuotaChanceInfoListResponse>> GetGoodsLimitChanceActivityList(GetQuotaChanceInfoListRequest request)
        {
            string methodPath = "quota/getQuotaChanceInfoList";
            return await _client.PostAsync<GetQuotaChanceInfoListRequest, MarketResponseModel<GetQuotaChanceInfoListResponse>>(methodPath, request);
        }

        /// <summary>
        /// 获取全局限量购机会型活动接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public MarketResponseModel<AddQuotaChanceResponse> AddUserExtraBuyChance(AddQuotaChanceRequest request)
        {
            string methodPath = "quota/quotaChanceAdd";
            return   _client.Post<AddQuotaChanceRequest, MarketResponseModel<AddQuotaChanceResponse>>(methodPath, request);
        }
    }
}
