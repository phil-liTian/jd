using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.OpenAPI;
using Mc.CardVoucher.ContractModel.DTO.OpenAPI.Coupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Service.Client
{
    #region 卡券系统【开放平台专用】接口客户端

    /// <summary>
    /// 卡券系统【开放平台专用】接口客户端
    /// </summary>
    public partial class CouponOpenAPIClient
    {
        #region 获取券模板与对应投放库存信息接口【第三方平台专用】

        #region 获取券模板与对应投放库存信息接口【第三方平台专用】[异步]

        /// <summary>
        /// 获取券模板与对应投放库存信息接口【第三方平台专用】[异步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<List<GetPutInCouponRuleManageModel>>> GetPutInCouponRuleManage(GetPutInCouponRuleManageParam param)
        {
            return _client.PostAsync<object, Response<List<GetPutInCouponRuleManageModel>>>(OpenAPIUrl.GetPutInCouponRuleManage, param);
        }

        #endregion

        #region 获取券模板与对应投放库存信息接口【第三方平台专用】[同步]

        /// <summary>
        /// 获取券模板与对应投放库存信息接口【第三方平台专用】[同步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response<List<GetPutInCouponRuleManageModel>> GetPutInCouponRuleManageSync(GetPutInCouponRuleManageParam param)
        {
            return _client.Post<object, Response<List<GetPutInCouponRuleManageModel>>>(OpenAPIUrl.GetPutInCouponRuleManage, param);
        }

        #endregion

        #endregion

        #region 多券领取接口【第三方平台专用】

        #region 多券领取接口【第三方平台专用】[异步]

        /// <summary>
        /// 多券领取接口【第三方平台专用】[异步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<List<GetCouponModel>>> GetMultiCoupon(GetMultiCouponParam param)
        {
            return _client.PostAsync<object, Response<List<GetCouponModel>>>(OpenAPIUrl.GetMultiCoupon, param);
        }

        #endregion

        #region 多券领取接口【第三方平台专用】[同步]

        /// <summary>
        /// 多券领取接口【第三方平台专用】[同步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response<List<GetCouponModel>> GetMultiCouponSync(GetMultiCouponParam param)
        {
            return _client.Post<object, Response<List<GetCouponModel>>>(OpenAPIUrl.GetMultiCoupon, param);
        }

        #endregion

        #endregion

        #region 券核销接口【第三方平台专用】

        #region 券核销接口【第三方平台专用】[异步]

        /// <summary>
        /// 券核销接口【第三方平台专用】[异步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<UseCouponModel>> UseCoupon(UseCouponParam param)
        {
            return _client.PostAsync<object, Response<UseCouponModel>>(OpenAPIUrl.UseCoupon, param);
        }

        #endregion

        #region 券核销接口【第三方平台专用】[同步]

        /// <summary>
        /// 券核销接口【第三方平台专用】[同步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response<UseCouponModel> UseCouponSync(UseCouponParam param)
        {
            return _client.Post<object, Response<UseCouponModel>>(OpenAPIUrl.UseCoupon, param);
        }

        #endregion 

        #endregion

        #region 核销撤销接口【第三方平台专用】

        #region 核销撤销接口【第三方平台专用】[异步]

        /// <summary>
        /// 核销撤销接口【第三方平台专用】[异步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<Response<CancelUseModel>> CancelUse(CancelUseParam param)
        {
            return _client.PostAsync<object, Response<CancelUseModel>>(OpenAPIUrl.CancelUse, param);
        }

        #endregion

        #region 核销撤销接口【第三方平台专用】[同步]

        /// <summary>
        /// 核销撤销接口【第三方平台专用】[同步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Response<CancelUseModel> CancelUseSync(CancelUseParam param)
        {
            return _client.Post<object, Response<CancelUseModel>>(OpenAPIUrl.CancelUse, param);
        }

        #endregion 

        #endregion

        #region 获取当前用户在特点商户下可以核销的券列表接口【第三方平台专用】

        #region 获取当前用户在特点商户下可以核销的券列表接口【第三方平台专用】[异步]

        /// <summary>
        /// 获取当前用户在特点商户下可以核销的券列表接口【第三方平台专用】[异步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<OpenAPIResponse<GetCouponByUserAndShopModel>> GetCouponByUserAndShop(GetCouponByUserAndShopParam param)
        {
            return _client.PostAsync<object, OpenAPIResponse<GetCouponByUserAndShopModel>>(OpenAPIUrl.GetCouponByUserAndShop, param);
        }

        #endregion

        #region 获取当前用户在特点商户下可以核销的券列表接口【第三方平台专用】[同步]

        /// <summary>
        /// 获取当前用户在特点商户下可以核销的券列表接口【第三方平台专用】[同步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public OpenAPIResponse<GetCouponByUserAndShopModel> GetCouponByUserAndShopSync(GetCouponByUserAndShopParam param)
        {
            return _client.Post<object, OpenAPIResponse<GetCouponByUserAndShopModel>>(OpenAPIUrl.GetCouponByUserAndShop, param);
        }

        #endregion 

        #endregion

        #region 通过券码获取券信息接口【第三方平台专用】

        #region 通过券码获取券信息接口【第三方平台专用】[异步]

        /// <summary>
        /// 通过券码获取券信息接口【第三方平台专用】[异步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Task<OpenAPIResponse<GetCouponByVCodeModel>> GetCouponByVCode(GetCouponByVCodeParam param)
        {
            return _client.PostAsync<object, OpenAPIResponse<GetCouponByVCodeModel>>(OpenAPIUrl.GetCouponByVCode, param);
        }

        #endregion

        #region 通过券码获取券信息接口【第三方平台专用】[同步]

        /// <summary>
        /// 通过券码获取券信息接口【第三方平台专用】[同步]
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public OpenAPIResponse<GetCouponByVCodeModel> GetCouponByVCodeSync(GetCouponByVCodeParam param)
        {
            return _client.Post<object, OpenAPIResponse<GetCouponByVCodeModel>>(OpenAPIUrl.GetCouponByVCode, param);
        }

        #endregion 

        #endregion
    }

    #endregion
}
