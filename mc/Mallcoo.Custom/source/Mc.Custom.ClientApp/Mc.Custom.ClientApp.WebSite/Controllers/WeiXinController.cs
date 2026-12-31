using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.Custom.ClientApp.Service.ContractModel.WeiXin;
using Mc.Custom.WeiXin;
using Mc.Custom.WeiXin.ContractModel;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class WeiXinController : BaseController
    {
        // GET: WeiXin
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Activate()
        {
            return View();
        }
        //[HttpPost]
        //public async Task<ActionResult> Activate(string encrypt_code, string card_id, string openid, string activate_ticket)
        //{
        //    try
        //    {
        //        //WX-解密Code
        //        var wxAccessToken = await WeiXinCommon.GetAccessTokenAsync(MallID);
        //        string card_code = await WeiXin.WeiXinCommon.DecryptCode(wxAccessToken, encrypt_code);

        //        //WX-获取用户填写的开卡信息
        //        var memberCardActivateInfo = await WeiXin.WeiXinCommon.GetMemberCardActivateInfo(wxAccessToken, activate_ticket);
        //        string mobile = memberCardActivateInfo.info.GetCommonFieldValue(WeiXin.MemberCardActivateInfoCommonFieldEnum.USER_FORM_INFO_FLAG_MOBILE.GetName());

        //        //获取开放平台参数
        //        var opApiConfig = await GetWeiXinCardBagOpenAPIConfig(MallID);
        //        if (opApiConfig == null)
        //        {
        //            return JsonResult(new { c = 0, e = "开放平台授权失败" });
        //        }

        //        //MC-开卡
        //        var openMallCardResult = await McOpenApi.GetInstance.OpenUserMallCardByMallCardTypeID<WeiXinOpenAPIOpenCardResponse>(mobile, null, openid, null, opApiConfig.AppID, opApiConfig.PublicKey, opApiConfig.PrivateKey);
        //        //成功或已为会员
        //        if (openMallCardResult.Code == 1 || openMallCardResult.Code == 307)
        //        {
        //            //MC-开卡信息提交成功
        //            await Task.Delay(1000);
        //            Entity.MallcooOpenPlatform.ContractModel.GetUserByMobileResult userInfo;
        //            for (int i = 0; i < 3; i++)
        //            {
        //                //MC-获取会员信息
        //                userInfo = await McOpenApi.GetInstance.GetUserByMobile(mobile, opApiConfig.AppID, opApiConfig.PublicKey, opApiConfig.PrivateKey);
        //                if (userInfo.Code == 1)
        //                {
        //                    //WX-三次请求微信激活接口
        //                    Senparc.Weixin.Entities.WxJsonResult wxResult;
        //                    for (int j = 0; j < 3; j++)
        //                    {
        //                        wxResult = await WeiXinCommon.ActivateMemberCard(wxAccessToken, userInfo.Data.MallCardNo, card_code, card_id, null, null, 0, null, userInfo.Data.MallCardName);
        //                        if (wxResult.errcode == Senparc.Weixin.ReturnCode.请求成功)
        //                        {
        //                            //获取微信开卡组件Url
        //                            var activateUrlResult = await Mc.Custom.Client.APIClient.GetInstance.GetWeiXinMemberCardActivateUrlAsync(new WeiXinMemberCardActivateUrlRequest() { MallID = MallID, card_id = card_id });
        //                            if (activateUrlResult.Code == 1 && activateUrlResult.Data != null)
        //                            {
        //                                string background_pic_url = null;
        //                                bool updateBonus = activateUrlResult.Data.supply_bonus;
        //                                if (activateUrlResult.Data.background_pic_urls != null && activateUrlResult.Data.background_pic_urls.ContainsKey(userInfo.Data.MallCardTypeID))
        //                                {
        //                                    background_pic_url = activateUrlResult.Data.background_pic_urls[userInfo.Data.MallCardTypeID];
        //                                }
        //                                if (background_pic_url != null || updateBonus)
        //                                {
        //                                    //调用微信更新用户会员卡信息接口更新卡面及积分
        //                                    await WeiXinCommon.UpdateUserMemberCard(wxAccessToken, card_code, card_id, userInfo.Data, background_pic_url: background_pic_url, updateBonus: updateBonus, useLevel: activateUrlResult.Data.custom_field_level);
        //                                }
        //                                //返回登录跳转地址
        //                                string loginUrl = $"https://{(WebConfig.EnvironmentType == "0" ? "m-t" : "m") }.mallcoo.cn/a/user/{MallID}/identity/verifytoken?ticket={openMallCardResult.Data.Ticket}&callbackurl1={HttpUtility.UrlEncode(activateUrlResult.Data.url)}&callbackurl2=";
        //                                return JsonResult(new { c = 1, d = loginUrl });
        //                            }
        //                        }
        //                        await Task.Delay(3000);
        //                    }
        //                    return JsonResult(new { c = 0, e = "微信激活失败" });
        //                }
        //                await Task.Delay(3000);
        //            }
        //        }
        //        return JsonResult(new { c = 0, d = openMallCardResult, e = openMallCardResult.Message });
        //    }
        //    catch (Exception ex)
        //    {
        //        return JsonResult(new { c = 0, d = ex, e = ex.Message });
        //    }
        //}

        public async Task<ActionResult> GetMallCardTypes()
        {
            var opApiConfig = await GetWeiXinCardBagOpenAPIConfig(MallID);
            if (opApiConfig == null)
            {
                return Content("开放平台授权失败");
            }

            var getMallCardTypeListResult = await McOpenApi.GetInstance.GetMallCardTypeList(opApiConfig.AppID, opApiConfig.PublicKey, opApiConfig.PrivateKey);
            return Json(getMallCardTypeListResult, JsonRequestBehavior.AllowGet);
        }

        //private async Task<string> GetMallCardTypeName(long cardTypeID, long mallID)
        //{
        //    string mallCardTypeName = MallCardType.GetMallCardTypeName(mallID, cardTypeID);
        //    if (string.IsNullOrEmpty(mallCardTypeName))
        //    {
        //        var opApiConfig = await GetWeiXinCardBagOpenAPIConfig(MallID);
        //        if (opApiConfig == null)
        //        {
        //            return "开放平台授权失败";
        //        }

        //        var getMallCardTypeListResult = await McOpenApi.GetInstance.GetMallCardTypeList(opApiConfig.AppID, opApiConfig.PublicKey, opApiConfig.PrivateKey);
        //        MallCardType.SetMallCardType(MallID, getMallCardTypeListResult.Data);
        //        mallCardTypeName = MallCardType.GetMallCardTypeName(mallID, cardTypeID);

        //    }
        //    return mallCardTypeName;
        //}

        public async Task<ActionResult> GetUserMobile(string card_id, string code)
        {
            var wxAccessToken = await WeiXinCommon.GetAccessTokenAsync(MallID);
            var mobile = await WeiXinCommon.GetWeiXinMemberCardActivateCommonFieldAsync(WeiXinEnumMemberCard_CommonField_NameType.USER_FORM_INFO_FLAG_MOBILE, wxAccessToken, code, card_id);
            return Content(mobile);
        }
        public async Task<ActionResult> GetUserInfo(string card_id, string code)
        {
            var wxAccessToken = await WeiXinCommon.GetAccessTokenAsync(MallID);
            return JsonResult(await WeiXinCommon.GetWeiXinMemberCardActivateInfoAsync(wxAccessToken, code, card_id), JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> GetUserInfoByMobile(string mobile)
        {
            var opApiConfig = await GetWeiXinCardBagOpenAPIConfig(MallID);
            if (opApiConfig == null)
            {
                return JsonResult(new { c = 0, e = "开放平台授权失败" });
            }
            return JsonResult(await WeiXinCommon.GetMallUserInfoAsync(MallID, mobile, opApiConfig.AppID, opApiConfig.PublicKey, opApiConfig.PrivateKey), JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> OpenMallCard(string mobile, string openid)
        {
            var opApiConfig = await GetWeiXinCardBagOpenAPIConfig(MallID);
            if (opApiConfig == null)
            {
                return JsonResult(new { c = 0, e = "开放平台授权失败" });
            }
            //MC-开卡
            var openMallCardResult = await McOpenApi.GetInstance.OpenUserMallCardByMallCardTypeID<WeiXinOpenAPIOpenCardResponse>(mobile, 0, openid, null, opApiConfig.AppID, opApiConfig.PublicKey, opApiConfig.PrivateKey);
            return JsonResult(openMallCardResult, JsonRequestBehavior.AllowGet);
        }
        /// <summary>
        /// 获取微信扩展配置信息的开放平台信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private async Task<WeixinCardBagOpenAPIConfig> GetWeiXinCardBagOpenAPIConfig(long mallID)
        {
            WeixinCardBagOpenAPIConfig result = null;

            #region 开放平台授权参数
            var oauthConfig = await Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = mallID,
                ConfigKey = WeiXinCommon.OpenAPIConfigKey
            });
            if (oauthConfig.Code == 0)
            {
                return null;
            }
            var oauthConfigs = oauthConfig.Data.ConfigValue.Split('#');
            if (oauthConfigs.Length == 3)
            {
                result = new WeixinCardBagOpenAPIConfig
                {
                    AppID = oauthConfigs[0],
                    PublicKey = oauthConfigs[1],
                    PrivateKey = oauthConfigs[2]
                };
            }
            #endregion

            return result;
        }
    }
}