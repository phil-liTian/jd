using Mallcoo.ClientUser.WebApi.TDIdentify;
using Mallcoo.Liteapp.Intercept.Filter;
using Mc.ClientUser.API.Business;
using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.API.HostCore.Models;
using Mc.ClientUser.API.HostCore.Models.Alipay;
using Mc.ClientUser.API.HostCore.Util;
using Mc.ClientUser.API.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Newtonsoft.Json;

namespace Mc.ClientUser.API.HostCore.Controllers
{
    public class WeixinMemberController : BaseApiController
    {
        private readonly IWeixinMemberService _wxMemberService;
        public WeixinMemberController() => _wxMemberService = new WeixinMemberService();

        private GraphicVcodeBusiness gvBusiness = new GraphicVcodeBusiness();

        /// <summary>
        /// 1.1 微信会员卡登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Obsolete("微信会员注册登录漏洞")]
        [Intercept]
        public async Task<EnvelopeResult<WxMemberLoginData>> Login(WxMemberLoginRequest request)
        {            
            if (request == null)
            {
                var result = EnvelopeResult<WxMemberLoginData>.Empty();
                return result.With(CodeEnum.ParamsError);
            }

            return await _wxMemberService.LoginAsync(request.WithMiniAppID(Request.GetMiniAppID()));
        }


        [HttpPost]
        [Obsolete("微信会员注册登录漏洞")]
        [Intercept]
        public async Task<EnvelopeResult<WxMemberLoginData>> Login_Encrypt(WxMemberLoginRequest request)
        {
            if (request == null)
            {
                var result = EnvelopeResult<WxMemberLoginData>.Empty();
                return result.With(CodeEnum.ParamsError);
            }

            var res = await _wxMemberService.LoginAsync(request.WithMiniAppID(Request.GetMiniAppID()));
            if (res != null && res.Data != null)
            {
                if (!string.IsNullOrEmpty(res.Data.Mobile))
                {
                    res.Data.Mobile = RSAUtraUtil.Encrypt_AES(res.Data.Mobile);
                }
                if (res.Data.OpenCardFieldList != null && res.Data.OpenCardFieldList.Count > 0)
                {
                    //将OpenCardFieldList转为json字符串后，加密返回
                    var openCardFieldListStr = JsonConvert.SerializeObject(res.Data.OpenCardFieldList);
                    var openCardFieldListStr_encrypted = RSAUtraUtil.Encrypt_AES(openCardFieldListStr);

                    res.Data.OpenCardFieldListStr = openCardFieldListStr_encrypted;
                    res.Data.OpenCardFieldList = null;
                }
            }

            return res;
        }

        /// <summary>
        /// 1.1 微信会员卡登录(通过AuthCode)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Intercept]
        public async Task<EnvelopeResult<WxMemberLoginData>> LoginV2(WxMemberLoginRequestV2 request)
        {
            if (request == null)
            {
                var result = EnvelopeResult<WxMemberLoginData>.Empty();
                return result.With(CodeEnum.ParamsError);
            }

            return await _wxMemberService.LoginV2Async(request.WithMiniAppID(Request.GetMiniAppID()));
        }

        [HttpPost]
        [Intercept]
        public async Task<EnvelopeResult<WxMemberLoginData>> LoginV2_Risk(WxMemberLoginRequestV2 request)
        {
            request.UseRiskControl=true;
            return await LoginV2(request);
        }

        [HttpPost]
        [Intercept]
        public async Task<EnvelopeResult<WxMemberLoginData>> LoginV2_Encrypt(WxMemberLoginRequestV2 request)
        {
            if (request == null)
            {
                var result = EnvelopeResult<WxMemberLoginData>.Empty();
                return result.With(CodeEnum.ParamsError);
            }
           
            var res= await _wxMemberService.LoginV2Async(request.WithMiniAppID(Request.GetMiniAppID()));
            if (res != null && res.Data != null)
            {
                if (!string.IsNullOrEmpty(res.Data.Mobile))
                {
                    res.Data.Mobile = RSAUtraUtil.Encrypt_AES(res.Data.Mobile);
                }
                if (res.Data.OpenCardFieldList!=null && res.Data.OpenCardFieldList.Count>0)
                {
                    //将OpenCardFieldList转为json字符串后，加密返回
                    var openCardFieldListStr = JsonConvert.SerializeObject(res.Data.OpenCardFieldList);
                    var openCardFieldListStr_encrypted= RSAUtraUtil.Encrypt_AES(openCardFieldListStr);

                    res.Data.OpenCardFieldListStr = openCardFieldListStr_encrypted;
                    res.Data.OpenCardFieldList = null;
                }
            }

            return res;
        }
        [HttpPost]
        [Intercept]
        public async Task<EnvelopeResult<WxMemberLoginData>> LoginV2_Encrypt_Risk(WxMemberLoginRequestV2 request)
        {
            request.UseRiskControl = true;
            return await LoginV2_Encrypt(request);
        }

        [HttpPost]
        [Intercept]
        public async Task<EnvelopeResult<WxMemberLoginData>> LoginV2_Encrypt_Slide(WxMemberLoginRequestV2 request)
        {
            if (request == null)
            {
                var result = EnvelopeResult<WxMemberLoginData>.Empty();
                return result.With(CodeEnum.ParamsError);
            }

            var res = await _wxMemberService.LoginV2Async(request.WithMiniAppID(Request.GetMiniAppID()),checkSlide:true);
            if (res != null && res.Data != null)
            {
                if (!string.IsNullOrEmpty(res.Data.Mobile))
                {
                    res.Data.Mobile = RSAUtraUtil.Encrypt_AES(res.Data.Mobile);
                }
                if (res.Data.OpenCardFieldList != null && res.Data.OpenCardFieldList.Count > 0)
                {
                    //将OpenCardFieldList转为json字符串后，加密返回
                    var openCardFieldListStr = JsonConvert.SerializeObject(res.Data.OpenCardFieldList);
                    var openCardFieldListStr_encrypted = RSAUtraUtil.Encrypt_AES(openCardFieldListStr);

                    res.Data.OpenCardFieldListStr = openCardFieldListStr_encrypted;
                    res.Data.OpenCardFieldList = null;
                }
            }

            return res;
        }

        [HttpPost]
        [Intercept]
        public async Task<EnvelopeResult<WxMemberLoginData>> LoginV2_Encrypt_Slide_Risk(WxMemberLoginRequestV2 request)
        {
            request.UseRiskControl = true;
            return await LoginV2_Encrypt_Slide(request);
        }

        /// <summary>
        /// 1.2 微信会员卡注册开卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Obsolete("微信会员注册登录漏洞")]
        [Intercept]
        public async Task<EnvelopeResult<OpenOrBindCardCModel>> OpenOrBindCard(WxMemberOpenCardRequest request)
            => await _wxMemberService.OpenOrBindCardAsync(request.WithMiniAppID(Request.GetMiniAppID()));

        /// <summary>
        /// 1.2 微信会员卡注册开卡(通过AuthCode)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Intercept]
        public async Task<EnvelopeResult<OpenOrBindCardCModel>> OpenOrBindCardV2(WxMemberOpenCardRequestV2 request)
            => await _wxMemberService.OpenOrBindCardV2Async(request.WithMiniAppID(Request.GetMiniAppID()));

        [HttpPost]
        [Intercept]
        public async Task<EnvelopeResult<OpenOrBindCardCModel>> OpenOrBindCardV2_Risk(WxMemberOpenCardRequestV2 request)
        {
            request.UseRiskControl = true;
            return await OpenOrBindCardV2(request);
        }

        [HttpPost]
        [Intercept]
        public async Task<EnvelopeResult<OpenOrBindCardCModel>> OpenOrBindCardV2_Encrypt(WxMemberOpenCardRequestV2 request)
        {
            if (!string.IsNullOrEmpty(request.userInfo))
            {
                request.userInfo = RSAUtraUtil.Decrypt_AES(request.userInfo);
            }

            return await OpenOrBindCardV2(request);
        }
        [HttpPost]
        [Intercept]
        public async Task<EnvelopeResult<OpenOrBindCardCModel>> OpenOrBindCardV2_Encrypt_Risk(WxMemberOpenCardRequestV2 request)
        {
            request.UseRiskControl = true;
            return await OpenOrBindCardV2_Encrypt(request);
        }

        /// <summary>
        /// 1.3 用户自动积分授权成功通知
        /// </summary>
        /// <returns></returns>
        [HttpPost, CheckUserToken]
        public async Task<EnvelopeResult> AutoIntegralAuth(AutoIntegralAuthRequest request)
        {
            request.UID = UID;
            return await _wxMemberService.AutoIntegralAuthAsync(request);
        }


        /// <summary>
        /// 1.4 用户自动积分授权查询
        /// </summary>
        /// <returns></returns>
        [HttpPost, CheckUserToken]
        public async Task<EnvelopeResult<AutoIntegralQueryData>> AutoIntegralQuery(AutoIntegralQueryRequest request)
        {
            request.UID = UID;
            return await _wxMemberService.AutoIntegralQueryAsync(request);
        }

        /// <summary>
        /// 1.5. 查询开卡状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost, CheckUserToken]
        public async Task<EnvelopeResult<WxMemberOpenCardStatusData>> GetOpenCardStatus(WxMemberOpenCardStatusRequest request)
        {
            return await _wxMemberService.GetOpenCardStatusAsync(request, UID);
        }

        /// <summary>
        /// 1.6 获取微信会员卡配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<WxMemberCardConfigModel>> GetConfig(GetWxMemberCardConfigRequest request)
        {
            if (request == null)
            {
                var result = EnvelopeResult<WxMemberCardConfigModel>.Empty();
                return result.With(CodeEnum.ParamsError);
            }
            return await _wxMemberService.GetConfigAsync(request);
        }

    }
}