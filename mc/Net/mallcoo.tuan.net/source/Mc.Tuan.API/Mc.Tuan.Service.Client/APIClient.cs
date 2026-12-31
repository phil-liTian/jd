using Mc.Tuan.API.ContractModel;
using Mc.Tuan.API.ContractModel.Dto;
using Mc.Tuan.API.ContractModel.Order;
using Mc.Tuan.API.ContractModel.Refund;
using Mc.Tuan.API.ContractModel.TuanDetail;
using Mc.Tuan.API.ContractModel.TuanList;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Tuan.Service.Client
{
    /// <summary>
    /// 团购客户端接口
    /// </summary>
    public class APIClient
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
                    throw new Exception("请先执行AuthAPIClient.Init初始化方法");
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

        #region 团购接口

        /// <summary>
        /// 获取团购列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<TuanListResult> GetListAsync(GetTuanList param)
        {
            return await _client.PostAsync<GetTuanList, TuanListResult>(APIUrl.GetList, param);
        }

        /// <summary>
        /// 通过商场列表获取团购列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<TuanListResult> GetTuanListByMallIdsAsync(GetTuanListByMallIdsRequest param)
        {
            return await _client.PostAsync<GetTuanListByMallIdsRequest, TuanListResult>(APIUrl.GetTuanListByMallIds, param);
        }

        /// <summary>
        /// 获取团购列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<TuanListResult> GetShopTuanListAsync(GetShopTuanListRequest param)
        {
            return await _client.PostAsync<GetShopTuanListRequest, TuanListResult>(APIUrl.GetShopTuanList, param);
        }

        /// <summary>
        /// 获取团购分类
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<CategoryDto>>> GetCategorysAsync(GetCategoryList param)
        {
            return await _client.PostAsync<object, ResponseModel<List<CategoryDto>>>(APIUrl.GetCategorys, param);
        }
        /// <summary>
        /// 获取团购分类
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<TuanResultDto> GetTuan(TuanDetailRequest param)
        {
            return await _client.PostAsync<TuanDetailRequest, TuanResultDto>(APIUrl.GetTuan, param);
        }
        /// <summary>
        /// 券过期通知接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> CouponExpiredNotify(CouponExpiredNotify request)
        {
            return await _client.PostAsync<CouponExpiredNotify, ResponseModel>(APIUrl.CouponExpiredNotify, request);
        }
        /// <summary>
        /// 根据TuanIds获取团购列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<TuanListResult> GetTuanListByIdsAsync(GetTuanListByIdsRequest param)
        {
            return await _client.PostAsync<GetTuanListByIdsRequest, TuanListResult>(APIUrl.GetTuanListByIds, param);
        }
        #endregion

        #region 订单接口

        /// <summary>
        /// 查询订单列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<OrderListModel,int>> OrderList(OrderListParam param)
        {
            return await _client.PostAsync<OrderListParam, Raven.Rpc.IContractModel.ResponseModel<OrderListModel,int>>(APIUrl.OrderList, param);
        }


        /// <summary>
        /// 查询团购订单明细
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<OrderDetailResponse, int>> QueryOrderDetailAsync(OrderDetailParam param)
        {
            return await _client.PostAsync<OrderDetailParam, Raven.Rpc.IContractModel.ResponseModel<OrderDetailResponse, int>>(APIUrl.QueryOrderDetail, param);
        }

        #endregion

        #region 团购退单接口

        /// <summary>
        /// 查询审核中的团购退单数量和跳转地址
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AuditingOrderCountResponse> AuditingOrderCount(AuditingOrderCountRequest request)
        {
            return await _client.PostAsync<AuditingOrderCountRequest, AuditingOrderCountResponse>(APIUrl.AuditingOrderCount, request);
        }

        #endregion


        #region 营销活动


        /// <summary>
        /// 获取商品限购机会活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetGoodsLimitActivityListResult> GetGoodsLimitChanceActivityList(GetGoodsLimitActivityListRequest request)
        {
            return await _client.PostAsync<GetGoodsLimitActivityListRequest, GetGoodsLimitActivityListResult>(APIUrl.GetGoodsLimitChanceActivityList, request);
        }

        /// <summary>
        /// 添加营销活动用户额外购买机会
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AddUserExtraBuyChance(AddUserBuyChanceRequest request)
        {
            return await _client.PostAsync<AddUserBuyChanceRequest, ResponseModel>(APIUrl.AddUserExtraBuyChance, request);
        }

        /// <summary>
        /// 根据Ids获取商品限购机会活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TuanActivityListResult> GetTuanActivityListByIds(GetActivityListByIdsRequest request)
        {
            return await _client.PostAsync<GetActivityListByIdsRequest, TuanActivityListResult>(APIUrl.GetTuanActivityListByIds, request);
        }


        #endregion
    }
}
