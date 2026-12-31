using Mc.Promotion.Service.ContractModel;
using Mc.Promotion.Service.ContractModel.Activity;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.Client
{
    /// <summary>
    /// 优惠活动接口客户端
    /// </summary>
    public partial class APIClient
    {
        #region 初始化

        private static APIClient _instance = null;
        private RpcHttpClient _client;

        #endregion

        #region 获取实例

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

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private APIClient(RpcHttpClient client)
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
            _instance = new APIClient(client);
        }

        #endregion

        /// <summary>
        /// 活动优惠分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PromotionCategoryListResponse> GetCategoryList(PromotionCategoryListRequest request)
        {
            var res = _client.Post<PromotionCategoryListRequest, PromotionCategoryListResponse>(APIUrl.GetCategoryList, request);
            return res;
        }

        /// <summary>
        /// 活动优惠列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PromotionListResponse GetList(PromotionListRequest request)
        {
            var res = _client.Post<PromotionListRequest, PromotionListResponse>(APIUrl.GetList, request);
            return res;
        }

        /// <summary>
        /// 活动优惠列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PromotionListWithTotalResponse GetListWithTotal(PromotionListWithTotalRequest request)
        {
            var res = _client.Post<PromotionListWithTotalRequest, PromotionListWithTotalResponse>(APIUrl.GetListWithTotal, request);
            return res;
        }

        /// <summary>
        /// 活动优惠详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PromotionResponse Get(PromotionRequest request)
        {
            var res = _client.Post<PromotionRequest, PromotionResponse>(APIUrl.Get, request);
            return res;
        }

        /// <summary>
        /// 获取商家优惠活动团购列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ActListResponse GetActList(GetActListRequest request)
        {
            var res = _client.Post<GetActListRequest, ActListResponse>(APIUrl.GetActList, request);
            return res;
        }
        /// <summary>
        /// 根据订单号查询订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetOrderByOrderNoResponse GetOrderByOrderNo(GetOrderByOrderNoRequest request)
        {
            var res = _client.Post<GetOrderByOrderNoRequest, GetOrderByOrderNoResponse>(APIUrl.GetOrderByOrderNo, request);
            return res;
        }
    }
}
