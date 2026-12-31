using Mc.Coupon.Weixin.WebApi.ContractModel;
using Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon;
using Mc.Coupon.Weixin.WebApi.ContractModel.V1.Stocks;
using Mc.Settlement.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.WebApi.Client.V1
{
    /// <summary>
    /// 券接口客户端
    /// </summary>
    public partial class WxCouponAPIClient
    {
        #region 接口测试
        /// <summary>
        /// 接口测试
        /// </summary>
        /// <returns></returns>
        public string TestInvoke()
        {
            return _client.Get<string>(APIUrl.TestInvoke);
        }
        #endregion

        #region 发券

        /// <summary>
        /// 发券【异步】
        /// </summary>
        /// <param name="param"></param>
        /// <returns>可能会返回的Code有：1、3、7、625、638、670、671、70001</returns>
        public async Task<APIResponse<List<SendCouponModel>>> SendCoupon(SendCouponParam param)
        {
            return await _client.PostAsync<object, APIResponse<List<SendCouponModel>>>(APIUrl.SendCoupon, param);
        }
        #endregion

        /// <summary>
        /// 获取单张券详情
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<InnerCouponDetailModel>> CouponDataSync(InnerCouponDetailParam request)
        {
            return await _client.PostAsync<object, APIResponse<InnerCouponDetailModel>>(APIUrl.CouponDataSync, request);
        }

        /// <summary>
        /// 券领取（微信代金券无次功能，默认返回成功）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse ReceiveByVCode(ReceiveByVCodeParam request)
        {
            return _client.Post<object, APIResponse>(APIUrl.Receive, request);
        }

        /// <summary>
        /// 券合并（微信代金券无次功能，默认返回成功）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse Merge(ReceiveByVCodeParam request)
        {
            return _client.Post<object, APIResponse>(APIUrl.Merge, request);
        }

        /// <summary>
        /// 清结算反查
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckTransactionStatusResponse> SettlementCheck(CheckTransactionStatusRequest request)
        {
            return await _client.PostAsync<object, CheckTransactionStatusResponse>(APIUrl.SettlementCheck, request);
        }

        /// <summary>
        /// 查询券规则列表（分页）
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<InnerGetRulesModel>> GetRules(GetRulesParam request)
        {
            return await _client.PostAsync<object, APIResponse<InnerGetRulesModel>>(APIUrl.GetRules, request);
        }

        /// <summary>
        /// 根据ID查询券规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<InnerRuleInfoModel>>> GetRuleListByIDs(GetRuleListByIDsParam request)
        {
            return await _client.PostAsync<object, APIResponse<List<InnerRuleInfoModel>>>(APIUrl.GetRuleListByIDs, request);
        }

        /// <summary>
        /// 同步券模板信息到券规则表
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse> AsyncStockList(AsyncStocksParam request)
        {
            return await _client.PostAsync<object, APIResponse>(APIUrl.AsyncStockList, request);
        }

        /// <summary>
        /// 同步商户信息到券规则表
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse> AsyncStockJoinShop(AsyncStockJoinShopParam request)
        {
            return await _client.PostAsync<object, APIResponse>(APIUrl.AsyncStockJoinShop, request);
        }

        /// <summary>
        /// 下载微信券使用明细上传到OSS
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<DownloadResponse>> DownLoadStockFlow(DownloadParm request)
        {
            return await _client.PostAsync<DownloadParm, APIResponse<DownloadResponse>>(APIUrl.DownLoadStockFlow, request);
        }




        /// <summary>
        /// 更新最近微信新建的券
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse> AsyncStockByRecently()
        {
            return await _client.PostAsync<APIResponse>(APIUrl.AsyncStockByRecently, new Dictionary<string, string>());
        }

        /// <summary>
        /// 更新指定商场的所有券模板
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse> AsyncStockByMall(AsyncStockByMallParam request)
        {
            return await _client.PostAsync<AsyncStockByMallParam, APIResponse>(APIUrl.AsyncStockByMall, request);
        }
    }
}
