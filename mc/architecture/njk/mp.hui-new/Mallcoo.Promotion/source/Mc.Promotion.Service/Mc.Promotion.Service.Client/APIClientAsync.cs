using Mc.Promotion.Service.ContractModel;
using Mc.Promotion.Service.ContractModel.Activity;
using Mc.Promotion.Service.ContractModel.Promotion;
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
        /// <summary>
        /// 活动优惠分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PromotionCategoryListResponse> GetCategoryListAsync(PromotionCategoryListRequest request)
        {
            var res = await _client.PostAsync<PromotionCategoryListRequest, PromotionCategoryListResponse>(APIUrl.GetCategoryList, request);
            return res;
        }

        /// <summary>
        /// 活动优惠列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PromotionListResponse> GetListAsync(PromotionListRequest request)
        {
            var res = await _client.PostAsync<PromotionListRequest, PromotionListResponse>(APIUrl.GetList, request);
            return res;
        }

        /// <summary>
        /// 活动优惠列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PromotionListWithTotalResponse> GetListWithTotalAsync(PromotionListWithTotalRequest request)
        {
            var res = await _client.PostAsync<PromotionListWithTotalRequest, PromotionListWithTotalResponse>(APIUrl.GetListWithTotal, request);
            return res;
        }

        /// <summary>
        /// 活动优惠详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PromotionResponse> GetAsync(PromotionRequest request)
        {
            var res = await _client.PostAsync<PromotionRequest, PromotionResponse>(APIUrl.Get, request);
            return res;
        }

        /// <summary>
        /// 获取商家优惠活动团购列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ActListResponse> GetActListAsync(GetActListRequest request)
        {
            var res = await _client.PostAsync<GetActListRequest, ActListResponse>(APIUrl.GetActList, request);
            return res;
        }
        /// <summary>
        /// 活动ID查询接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ActivityBatchResponse> GetActivityBatchByIDList(GetActivityBatchByIDRequest request)
        {
            var res = await _client.PostAsync<GetActivityBatchByIDRequest, ActivityBatchResponse>(APIUrl.GetActivityBatchByIDList, request);
            return res;
        }
        /// <summary>
        /// 优惠ID查询接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PromotionBatchResponse> GetPromotionBatchByIDList(GetPromotionBatchByIDRequest request)
        {
            var res = await _client.PostAsync<GetPromotionBatchByIDRequest, PromotionBatchResponse>(APIUrl.GetPromotionBatchByIDList, request);
            return res;
        }

        /// <summary>
        /// 根据订单号查询订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetOrderByOrderNoResponse> GetOrderByOrderNoAsync(GetOrderByOrderNoRequest request)
        {
            var res = await _client.PostAsync<GetOrderByOrderNoRequest, GetOrderByOrderNoResponse>(APIUrl.GetOrderByOrderNo, request);
            return res;
        }
    }
}
