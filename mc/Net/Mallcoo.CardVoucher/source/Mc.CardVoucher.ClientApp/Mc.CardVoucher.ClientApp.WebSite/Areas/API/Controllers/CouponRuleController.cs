using System.Runtime.Caching;
using GL.Cache.ExpireTime;
using Mc.CardVoucher.ClientApp.Business;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;
using CouponRule = Mc.Coupon.API.ContractModel.DTO.V1.Rule;

namespace Mc.CardVoucher.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 券规则 API
    /// </summary>
    public class CouponRuleController : BaseApiController
    {
        private static MemoryCache cache = MemoryCache.Default;

        #region 获取投放的券规则基本信息列表
        /// <summary>
        /// 获取投放的券规则基本信息列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<LappResponse<List<CouponRule.GetRuleByPutIDsModel>>> GetRuleByPutIDs(GetRuleByPutIDsParam request)
        {
            var getRuleByPutIDsRequest = new CouponRule.GetRuleByPutIDsParam()
            {
                Header = request.Header,
                MallID = request.MallID,
                PICMIDList = request.PICMIDList
            };

            Coupon.API.ContractModel.APIResponse<List<CouponRule.GetRuleByPutIDsModel>> getRuleByPutIDsResponse = await CallGetRuleByPutIDs_Cache(getRuleByPutIDsRequest);

            LappResponse<List<CouponRule.GetRuleByPutIDsModel>> response = new LappResponse<List<CouponRule.GetRuleByPutIDsModel>>()
            {
                Code = (ClientCode.Code)getRuleByPutIDsResponse.Code,
                Message = getRuleByPutIDsResponse.Message,
                Data = getRuleByPutIDsResponse.Data
            };

            //2023-09-06 Data 过大，导致高并发时会超过高防最大带宽（300Mbps），故此处强制对结果集做裁剪
            if (response.Data != null && response.Data.Count > 0)
            {
                foreach (var rule in response.Data)
                {
                    if (rule.JoinShopList == null || rule.JoinShopList.Count <= 5)
                    {
                        continue;
                    }

                    rule.JoinShopList = rule.JoinShopList.Take(5).ToList();
                }
            }

            return response;
        }

        /// <summary>
        /// 调用券中心对应接口，并支持缓存
        /// </summary>
        /// <param name="getRuleByPutIDsRequest"></param>
        /// <returns></returns>
        private async Task<Coupon.API.ContractModel.APIResponse<List<CouponRule.GetRuleByPutIDsModel>>> CallGetRuleByPutIDs_Cache(CouponRule.GetRuleByPutIDsParam getRuleByPutIDsRequest)
        {
            if (getRuleByPutIDsRequest == null || getRuleByPutIDsRequest.PICMIDList == null || getRuleByPutIDsRequest.PICMIDList.Count == 0)
            {
                return new Coupon.API.ContractModel.APIResponse<List<CouponRule.GetRuleByPutIDsModel>>() { Code = Coupon.API.ClientCode.APIClientCode.ParamError, Message = Coupon.API.ClientCode.APIClientCode.ParamError.GetDesc() };
            }

            Coupon.API.ContractModel.APIResponse<List<CouponRule.GetRuleByPutIDsModel>> getRuleByPutIDsResponse;
            //从缓存中获取数据
            string cacheKey = GetGetRuleByPutIDsCacheKey(getRuleByPutIDsRequest.PICMIDList);
            getRuleByPutIDsResponse = cache.Get(cacheKey) as Coupon.API.ContractModel.APIResponse<List<CouponRule.GetRuleByPutIDsModel>>;

            if (getRuleByPutIDsResponse == null)
            {
                getRuleByPutIDsResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRuleByPutIDsAsync(getRuleByPutIDsRequest);

                //将数据存入缓存（5秒，多台尽量同时过期）
                if (getRuleByPutIDsResponse.Code == Coupon.API.ClientCode.APIClientCode.Success && getRuleByPutIDsResponse.Data != null && getRuleByPutIDsResponse.Data.Count > 0)
                {
                    DateTime expireTime = ExpireTimeUtil.GetNextExpireTime(5, IntervalType.Second);
                    cache.Set(cacheKey, getRuleByPutIDsResponse, expireTime);
                }
            }

            return getRuleByPutIDsResponse;
        }

        /// <summary>
        /// 获取投放的券规则基本信息列表 的缓存key 
        /// </summary>
        /// <param name="picmIDList"></param>
        /// <returns></returns>
        private string GetGetRuleByPutIDsCacheKey(List<long> picmIDList)
        {
            string requestStr = Newtonsoft.Json.JsonConvert.SerializeObject(picmIDList);
            return MD5Business.CalculateMD5(requestStr);
        }
        #endregion

        #region 获取券规则模板要展示的数据
        /// <summary>
        /// 获取券规则模板要展示的数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<LappResponse<CouponRule.CouponRuleTemplateModel>> GetRuleTemplate(GetRuleTemplateParam request)
        {
            var getRuleTemplateRequest = new CouponRule.GetRuleTemplateParam()
            {
                Header = request.Header,
                MallID = request.MallID,
                PICMID = request.PICMID,
                RuleID = request.RuleID
            };
            var getRuleTemplateResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRuleTemplateAsync(getRuleTemplateRequest);
            LappResponse<CouponRule.CouponRuleTemplateModel> response = new LappResponse<CouponRule.CouponRuleTemplateModel>()
            {
                Code = (ClientCode.Code)getRuleTemplateResponse.Code,
                Message = getRuleTemplateResponse.Message,
                Data = getRuleTemplateResponse.Data
            };

            #region 适用商户去重
            if (response.Data != null && response.Data.JoinShopList != null && response.Data.JoinShopList.Count > 1)
            {
                response.Data.JoinShopList = response.Data.JoinShopList.ToDistinctBy(x => new { x.ID }).ToList();
            }
            #endregion

            return response;
        }
        #endregion
    }
}