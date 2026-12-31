using Mc.Gift.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Client
{
    public partial class APIClient
    {
        /// <summary>
        /// 礼品分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GiftCategoryResponse> GetCategoryListAsync(GiftCategoryRequest request)
        {
            var res = await _client.PostAsync<GiftCategoryRequest, GiftCategoryResponse>(APIUrl.GetCategoryList, request);
            return res;
        }

        /// <summary>
        /// 礼品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GiftInfoListResponse> GetListAsync(GiftInfoListRequest request)
        {
            var res = await _client.PostAsync<GiftInfoListRequest, GiftInfoListResponse>(APIUrl.GetList, request);
            return res;
        }

        /// <summary>
        /// 礼品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GiftInfoDetailResponse> GetAsync(GiftInfoDetailRequest request)
        {
            var res = await _client.PostAsync<GiftInfoDetailRequest, GiftInfoDetailResponse>(APIUrl.Get, request);
            return res;
        }

        /// <summary>
        /// 运营平台积分兑礼
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ExchangeResponse> ExchangeForMp(ExchangeRequest request)
        {
            var res = await _client.PostAsync<ExchangeRequest, ExchangeResponse>(APIUrl.ExchangeForMp, request);
            return res;
        }

        /// <summary>
        /// 商场礼品兑换订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallGiftOrderListResponse> GetMallOrderList(MallGiftOrderListRequest request)
        {
            var res = await _client.PostAsync<MallGiftOrderListRequest, MallGiftOrderListResponse>(APIUrl.GetMallOrderList, request);
            return res;
        }

        /// <summary>
        /// 礼品列表v2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GiftListResponse> GetListV2Async(GiftListRequest request)
        {
            var res = await _client.PostAsync<GiftListRequest, GiftListResponse>(APIUrl.GetListV2, request);
            return res;
        }


        /// <summary>
        /// 根据礼品Id集合获取礼品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GiftInfoListByGiftInfoIdLstResponse> GetGiftInfosByGiftInfoIdLst(GiftInfoListByGiftInfoIdLstRequest request) 
        {
            var res = await _client.PostAsync<GiftInfoListByGiftInfoIdLstRequest, GiftInfoListByGiftInfoIdLstResponse>(APIUrl.GetGiftInfosByGiftInfoIdLst, request);
            return res;
        }


        /// <summary>
        /// 根据订单号和UID查询订单支付金额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetGiftOrderResponse> GetGiftOrderAmountByOrderNoAsync(GetGiftOrderRequest request)
        {
            var res = await _client.PostAsync<GetGiftOrderRequest, GetGiftOrderResponse>(APIUrl.GetGiftOrderAmountByOrderNo, request);
            return res;
        }

        /// <summary>
        /// 获取积分换礼的待办事项
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<TodoItemsModel>> GetTodoItemList(BaseMallIDRequest request)
        {
            var res = await _client.PostAsync<BaseMallIDRequest, ResponseModel<TodoItemsModel>>(APIUrl.GetTodoItemList, request);
            return res;
        }
    }
}
