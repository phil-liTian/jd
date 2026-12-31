using System.Web;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.WebAPP.Controllers;
using Mc.ClientUser.WebAPP.Lib;
using Mc.ClientUser.WebAPP.Util;
using Mc.Mall.Code;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Raven.Rpc.Tracing.Helpers;
using OpenServiceCode = Mc.OPService.Code;

namespace Mc.ClientUser.WebAPP.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class GetALiUserIDAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 验证access_token是否不存在，不存在获取access_token~
        /// </summary>
        public bool IsCheckAccessTokenIsNotExist { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public GetALiUserIDAttribute(bool isCheckAccessTokenIsNotExist) : base()
        {
            IsCheckAccessTokenIsNotExist = isCheckAccessTokenIsNotExist;
            Order = 15;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public GetALiUserIDAttribute() : this(true)
        {
            Order = 15;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            if (!request.IsFromAli())//是否是阿里
            {
                return;
            }
            var business = filterContext.HttpContext.RequestServices.GetRequiredService<Business>();
            var comBus = filterContext.HttpContext.RequestServices.GetRequiredService<CommonBusiness>();
            //判断是否开启了“口碑会员卡”，并且配置了商圈APPID
            var mallID = HttpContextData.MallID;
            var mallConfig = comBus.GetMallConfig(mallID);
            var isFromAli = false;
            if (mallConfig.Code == CodeEnum.Success.GetValue() && mallConfig.Data != null && mallConfig.Data.CRMSNSTypeList != null)
            {
                isFromAli = mallConfig.Data.CRMSNSTypeList.Contains(Mall.Enum.SNSType.AliPay);
            }
            if (!isFromAli)
            {
                return;
            }

            if (mallConfig.Data.AliPaySNSTypeList == null)
            {
                mallConfig.Data.AliPaySNSTypeList = Enumerable.Empty<int>().ToList();
            }

            //判断是否开启了“支付宝口碑”
            var alipayKoubeiType = 1;
            var isAlipayKoubei = mallConfig.Data.AliPaySNSTypeList.Contains(alipayKoubeiType);

            //如果被标记了NotGetALiUserIDAttribute
            if (filterContext.HasMarkerAttribute<NotGetALiUserIDAttribute>())
            {
                return;
            }

            var curDomain = SiteCommon.GetCurrentDomain(request);
            var controller = filterContext.Controller as BaseController;
            var oid = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            var access_token = SiteCommon.GetCookie(SiteCommon.Cookie_ALi_Access_Token);
            var mobile = business.GetUserInfoCookie("mobile");

            var userName = string.Empty;
            var birthday = string.Empty;
            var sex = "0";
            var flag = false;

            if (!IsCheckAccessTokenIsNotExist)
            {
                if (string.IsNullOrWhiteSpace(access_token))
                {
                    flag = true;
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(oid))
                {
                    flag = true;
                }
            }

            //if (string.IsNullOrWhiteSpace(oid))
            if (flag)
            {
                Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("auth_code", request.GetValue("auth_code"));
                //自动创建用户
                if (!string.IsNullOrWhiteSpace(request.GetValue("auth_code")))
                {
                    SiteCommon.SetCookie("_text_auth_code", request.GetValue("auth_code"), BasicWebConfig.CookieCommonDomain);
                    //获取access_token 和 UserInfo
                    var mpToken = CommonBusiness.GetUserTokenAndInfo(mallID, request.GetValue("auth_code"), OPService.Enum.PlatForm.Ali);
                    if (mpToken == null || (mpToken.Code != (int)OpenServiceCode.CodeEnum.Success || mpToken.Data == null))
                    {
                        var cbMsg = "请联系商场工作人员";
                        if (mpToken.Code == (int)Mc.OPService.Code.CodeEnum.NoAuth_Mall)
                        {
                            cbMsg = mpToken.Message;
                        }
                        filterContext.Result = new RedirectResult(BasicWebConfig.SiteDomain_Home + HttpContextData.MallID + "/Error?msg=" + cbMsg);
                        return;
                    }
                    oid = mpToken.Data.OpenID;
                    access_token = mpToken.Data.Access_Token;

                    if (!string.IsNullOrWhiteSpace(mpToken.Data.Mobile))
                    {
                        mobile = mpToken.Data.Mobile;
                        business.SetUserInfoCookie("mobile=" + mobile);
                        userName = mpToken.Data.UserName;
                        business.SetUserInfoCookie("username=" + userName);
                        sex = mpToken.Data.Sex;
                        business.SetUserInfoCookie("sex=" + sex);
                        birthday = mpToken.Data.PersonBirthday;
                        business.SetUserInfoCookie("birthday=" + birthday);
                    }

                    //根据oid获取用户信息，并将用户 oid 和 access_token保存到cookie中
                    SiteCommon.SetCookie(SiteCommon.Cookie_WxAuthID, oid);
                    if (!string.IsNullOrWhiteSpace(access_token) && !string.IsNullOrWhiteSpace(mpToken.Data.Expires_In))
                    {
                        SiteCommon.SetCookie(SiteCommon.Cookie_ALi_Access_Token, access_token, BasicWebConfig.CookieCommonDomain, Convert.ToInt32(mpToken.Data.Expires_In) - 10);
                    }
                }
                else
                {
                    //此处回调地址必须与阿里平台内OAuth2.0网页授权的地址相同，否则会失败
                    var url = string.Format(CurrentSiteCommon.ALiGetCodeUserIDUrl(), HttpUtility.UrlEncode(SiteCommon.GetAbsoluteUri(request)));
                    filterContext.Result = new RedirectResult(url);
                    return;
                }
            }

            //根据token判断用户是否存在，存在则自动登录，不存在创建user
            var uid = business.GetUIDByToken();
            TracingHelper.AddTraceLogsExtensions("isAlipayKoubei", isAlipayKoubei);
            TracingHelper.AddTraceLogsExtensions("uid", uid);
            if (uid > 0)
            {
                if (IsCheckAccessTokenIsNotExist)
                {
                    //用户存在，判断是否有卡，有猫酷卡同步到支付宝，如果没有猫酷卡，跳猫酷卡
                    GetMallCardStatusRequest req = new Mc.ClientUser.Service.ContractModel.GetMallCardStatusRequest()
                    {
                        MallID = mallID,
                        OauthID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID),
                        SNSType = Mall.Enum.SNSType.AliPay,
                        UserID = uid
                    };
                    GetMallCardStatusResponseV2 authRes = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardStatusV2(req);

                    if (authRes.Code == CodeEnum.Success.GetValue())
                    {
                        if (authRes.Data.IsMember)//是猫酷会员
                        {
                            if (!authRes.Data.OnceExistISVMember)//（！）是否不是第一次开阿里会员卡
                            {
                                //如果是猫酷会员，则开支付宝会员
                                CommonBusiness.GetInstance.MallCardNotify(HttpContextData.MallID, authToken: SiteCommon.GetCookie(SiteCommon.Cookie_ALi_Access_Token), openID: oid, act: 1, snsType: Mall.Enum.SNSType.AliPay);
                            }
                        }
                    }
                }
            }
            else//用户不存在，自动登录，自动登录不成功，创建user
            {
                // 商场未开通了口碑
                if (!isAlipayKoubei)
                {
                    return;
                }

                string loginToken = "";
                long loginUID = 0;

                var businessSourceType = Enum.BusinessSourceType.Koubei;

                var resUser = CommonBusiness.GetInstance.Login(mallID, mobile, oid, Mall.Enum.LoginType.Other, Mall.Enum.SNSType.AliPay);
                if (resUser.Code != (int)CodeEnum.Success)
                {
                    var userInfo = "{\"UserName\":\"" + userName + "\",\"Birthday\":\"" + birthday + "\",\"Gender\":\"" + sex + "\"}";
                    var user = CommonBusiness.GetInstance.AddUserAndLogin(mallID, mobile, oid, Mall.Enum.SNSType.AliPay, Mall.Enum.DataSource.AliPay, userInfo, businessSourceID: businessSourceType.GetValue());
                    if (user.Code == CodeEnum.Success.GetValue())
                    {
                        loginToken = user.Data.Token + "," + user.Data.ProjectType;
                        loginUID = user.Data.UID;
                    }
                }
                else
                {
                    loginToken = resUser.Data.Token + "," + resUser.Data.ProjectType;
                    loginUID = resUser.Data.UID;
                }
                SiteCommon.SetCookie(SiteCommon.Cookie_TokenName, loginToken);
                SiteCommon.SetCookie(SiteCommon.Cookie_UID, loginUID.ToString());
                HttpContextData.Token = loginToken;

                if (IsCheckAccessTokenIsNotExist)
                {
                    //生成用户，判断是否有卡，有猫酷卡同步到支付宝，如果没有猫酷卡，跳猫酷卡
                    GetMallCardStatusRequest req = new Mc.ClientUser.Service.ContractModel.GetMallCardStatusRequest()
                    {
                        MallID = mallID,
                        OauthID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID),
                        SNSType = Mall.Enum.SNSType.AliPay,
                        UserID = loginUID
                    };
                    req.Header.Token = loginToken;
                    GetMallCardStatusResponseV2 authRes = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardStatusV2(req);
                    var isNotAuthCreateMember = false;//是否不自动创建会员
                    if (authRes.Data != null && authRes.Data.IsMember)//是猫酷会员
                    {
                        if (authRes.Data.IsISVMemberNormal)//是阿里会员
                        {
                            return;
                        }
                        else//不是阿里会员
                        {
                            //如果是猫酷会员，则开支付宝会员
                            CommonBusiness.GetInstance.MallCardNotify(HttpContextData.MallID, authToken: SiteCommon.GetCookie(SiteCommon.Cookie_ALi_Access_Token), openID: oid, act: 1, snsType: Mall.Enum.SNSType.AliPay);
                            return;
                        }
                    }
                    else//不是猫酷会员【TODO当不是猫酷会员但是是阿里会员时，猫酷会员无法关联到口碑会员】
                    {
                        //2.1、判断开卡字段是否包含在阿里提供的会员信息内，如果包含则直接开卡，如果不包含则跳转至开卡页面
                        var resUCS = CommonBusiness.GetInstance.GetMallCardSettingForOpenCard(HttpContextData.MallID);
                        if (resUCS.Code == CodeEnum.Success.GetValue())
                        {
                            var mallCardFieldsList = resUCS.Data.RequiredFieldsList.Where(x => x.IsMust == true).ToList();
                            if (mallCardFieldsList != null && mallCardFieldsList.Count > 0)
                            {
                                if (mallCardFieldsList.Count > 4)
                                {
                                    isNotAuthCreateMember = true;
                                }
                                else
                                {
                                    var fieldsList1 = mallCardFieldsList.FindAll(delegate (API.ContractModel.MallCardFieldsSettingCModel f) { return f.Name.ToLower() == "username" || f.Name.ToLower() == "gender" || f.Name.ToLower() == "birthday" || f.Name.ToLower() == "age"; });
                                    var fieldsList2 = mallCardFieldsList.FindAll(delegate (API.ContractModel.MallCardFieldsSettingCModel f) { return f.Name.ToLower() != "username" && f.Name.ToLower() != "gender" && f.Name.ToLower() != "birthday" && f.Name.ToLower() != "age"; });

                                    if (!(fieldsList1.Count > 0 && fieldsList2.Count <= 0))
                                    {
                                        isNotAuthCreateMember = true;
                                    }
                                }
                            }
                        }
                    }
                    //}

                    //3、异步开 猫酷 或 口碑会 员卡
                    if (isNotAuthCreateMember)//不自动创建会员卡
                    {
                        //return RedirectRegister();
                        var obcUrl = curDomain + HttpContextData.MallID + "/OBC?callbackUrl=" + HttpUtility.UrlEncode(SiteCommon.GetAbsoluteUri(request));
                        filterContext.Result = new RedirectResult(obcUrl);
                        return;
                    }
                    else
                    {
                        var mcSetting = getMallcooSetting(business);
                        var resOBC = CommonBusiness.GetInstance.OpenOrBindCard(mallID, mcSetting, SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID), business.GetUserInfoCookie("mobile"), Mall.Enum.SNSType.AliPay, SiteCommon.GetCookie(SiteCommon.Cookie_ALi_Access_Token), Mall.Enum.DataSource.AliPay, businessSourceID: businessSourceType.GetValue());
                        if (resOBC.Code == CodeEnum.Success.GetValue() || resOBC.Code == CodeEnum.UserIsMember.GetValue())
                        {
                            if (resOBC.Data != null)
                            {
                                var mc_loginToken = resOBC.Data.Token + "," + resOBC.Data.ProjectType;
                                var mc_loginUID = resOBC.Data.UID;
                                SiteCommon.SetCookie(SiteCommon.Cookie_TokenName, mc_loginToken);
                                SiteCommon.SetCookie(SiteCommon.Cookie_UID, mc_loginUID.ToString());
                                HttpContextData.Token = loginToken;
                            }
                        }
                    }
                }
            }
            base.OnActionExecuting(filterContext);
        }

        private string getMallcooSetting(Business business)
        {
            var mcSetting = string.Empty;
            var userInfo = SiteCommon.GetCookie(SiteCommon.Cookie_UserInfo);
            if (!string.IsNullOrWhiteSpace(userInfo))
            {
                mcSetting = "{";
                if (!string.IsNullOrWhiteSpace(business.GetUserInfoCookie("username")))
                {
                    mcSetting += "\"UserName\":\"" + business.GetUserInfoCookie("username") + "\"";
                }
                if (!string.IsNullOrWhiteSpace(business.GetUserInfoCookie("sex")))
                {
                    mcSetting += ",\"Gender\":\"" + business.GetUserInfoCookie("sex") + "\"";
                }
                if (!string.IsNullOrWhiteSpace(business.GetUserInfoCookie("birthday")))
                {
                    mcSetting += ",\"Birthday\":\"" + business.GetUserInfoCookie("birthday") + "\"";
                }
                mcSetting += "}";
            }
            return mcSetting;
        }
    }

    //不创建用户
    public class NotGetALiUserIDAttribute : ActionFilterAttribute
    {
        public NotGetALiUserIDAttribute()
            : base()
        {
            Order = 11;
        }
    }
}