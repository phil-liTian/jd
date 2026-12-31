using System.Web;
using Mc.ClientUser.Auth.CacheClient;
using Mc.ClientUser.WebAPP.Filters;
using Mc.ClientUser.WebAPP.Lib;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Enum;
using Mc.Mobile.WebSite.Util;
using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.ClientUser.WebAPP.Controllers
{
    /// <summary>
    /// 用户
    /// !!!!!!!!!!!!!!不要把所有业务都加在这个controller里
    /// </summary>
    [Route("~/{mid}/[action]")]
    [Route("~/{mid}/[controller]/[action]")]
    public class UserController : BaseController
    {

        private static char[] split = new[] { ',' };
        private readonly CommonBusiness comm;
        private readonly UserAuthClient userAuthClient;

        public UserController(UserAuthClient userAuthClient, CommonBusiness commonBusiness)
        {
            this.comm = commonBusiness;
            this.userAuthClient = userAuthClient;
        }

        /// <summary>
        /// 跳转获取token 页
        /// </summary>
        /// <returns></returns>
        [Route("~/{mid}/")]
        public ActionResult Index()
        {
            var redirectUrl = Request.GetValue("redirectUrl");
            if (string.IsNullOrWhiteSpace(redirectUrl))
            {
                return View();
            }
            else
            {
                return Redirect(redirectUrl);
            }
        }

        ///// <summary>
        ///// 获取weixin openid
        ///// </summary>
        ///// <returns></returns>
        //[GetMPOpenID(false)]
        ////[OnlyGetMPOpenIDAttribute]
        //public ActionResult AcceptWeiXinOpenID()
        //{
        //    var redirectUrl = Request.GetValue("redirectUrl");
        //    if (string.IsNullOrWhiteSpace(redirectUrl))
        //    {
        //        return RedirectToAction(nameof(Center));
        //    }
        //    else
        //    {
        //        return Redirect(redirectUrl);
        //    }
        //}


        #region 账户设置
        /// <summary>
        /// 账户设置
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult Info()
        {
            return View();
        }

        /// <summary>
        /// 头像
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult Avatar()
        {
            return View();
        }

        /// <summary>
        /// 昵称
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult NickName()
        {
            return View();
        }

        /// <summary>
        /// 密码
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult Password()
        {
            return View();
        }

        /// <summary>
        /// 通过手机号找到（修改）密码
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult PasswordRest()
        {
            return View();
        }

        /// <summary>
        /// 修改手机号
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult ChangeMobile()
        {
            return View();
        }

        public ActionResult ChangeMobileCheck()
        {
            return View();
        }

        public ActionResult ChangeMobileModify()
        {
            return View();
        }
        #endregion

        #region 忘记密码
        /// <summary>
        /// 忘记密码
        /// </summary>
        /// <returns></returns>
        [OnlyGetMPOpenID]
        public ActionResult PasswordForget()
        {
            return View();
        }
        #endregion

        #region 我的
        [GetMPOpenID(false)]
        public ActionResult Center()
        {
            var skipLogin = !string.IsNullOrWhiteSpace(Request.Query?["__sl"].ToString()) ? Request.Query["__sl"].ToString() : "0";
            if (skipLogin == "1" && string.IsNullOrWhiteSpace(SiteCommon.GetCookie(SiteCommon.Cookie_TokenName)))
            {
                return RedirectToAction("Register", "User", new { redirectUrl = SiteCommon.GetCurrentDomain(Request) + MallID + "/center?__sl=" + skipLogin });
            }

            HomeIndexAllResponse result = Get();
            if (result.Code == 1 && result.Data != null)
            {
                //是否是第三方首页
                var isThirdIndexUrl = false;
                if (result.Data.IndexPage.PageTemplateStyle == PageTemplateStyle.UcThirdIndex && !string.IsNullOrWhiteSpace(result.Data.IndexPage.ThirdIndexUrl))
                {
                    isThirdIndexUrl = true;
                }
                ViewBag.IsThirdIndexUrl = isThirdIndexUrl;

                ViewBag.PageData = result.Data;
                ViewBag.UserCenter = JsonConvert.SerializeObject(result.Data);
            }

            return View();
        }

        /// <summary>
        /// 会员中心配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [GetMPOpenID(false)]
        private HomeIndexAllResponse Get()
        {
            HomeIndexAllResponse response = new HomeIndexAllResponse();
            response.Data = new Mc.Mall.ClientApp.Service.ContractModel.HomeModel();

            PlatForm pf = PlatForm.WeiXin;
            //cache
            var cache = Mc.Mall.Cache.IndexPageCache.Instance.GetJsonHome(MallID, pf, Mall.Enum.PageBuild.PageType.UCPage);
            if (cache != null)
            {
                var ipString = JsonConvert.SerializeObject(cache);
                response.Data = JsonConvert.DeserializeObject<Mc.Mall.ClientApp.Service.ContractModel.HomeModel>(ipString);
            }
            else//读取数据库内的数据
            {
                //response = comm.GetUserCenterHtml(MallID, pf, Mall.Enum.PageBuild.PageType.UCPage);
                Mall.Service.ContractModel.GetPageJsonRequest request = new Mall.Service.ContractModel.GetPageJsonRequest();
                request.MallID = MallID;
                request.Platform = pf;
                request.PageType = Mall.Enum.PageBuild.PageType.UCPage;
                var result = Mc.Mall.Client.APIClient.GetInstance.GetPage(request);
                var ipString = Newtonsoft.Json.JsonConvert.SerializeObject(result);
                response = Newtonsoft.Json.JsonConvert.DeserializeObject<Mall.ClientApp.Service.ContractModel.HomeIndexAllResponse>(ipString);

                if (response.Code == 1 && response.Data != null)
                {
                    var hiString = JsonConvert.SerializeObject(response.Data);
                    var homeCE = JsonConvert.DeserializeObject<CacheEntity.IndexPageTotal_CE>(hiString);
                    homeCE.MallID = MallID;
                    homeCE.PlatForm = pf;
                    homeCE.PageType = Mall.Enum.PageBuild.PageType.UCPage;

                    Mc.Mall.Cache.IndexPageCache.Instance.SetJsonHome(homeCE);//存cache
                }
            }

            if (response == null || response.Code != 1 || response.Data == null)
            {
                return response;
            }

            return response;
        }

        /// <summary>
        /// 完善会员信息
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        //[CheckHadCard]
        public ActionResult CardInfo()
        {
            return View();
        }

        /// <summary>
        /// 关联口碑会员卡
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        [CheckHadCardForALi]
        public ActionResult LinkAliMemberCard()
        {
            var oauthID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            var res = CommonBusiness.GetInstance.MallCardNotify(HttpContextData.MallID, authToken: SiteCommon.GetCookie(SiteCommon.Cookie_ALi_Access_Token), openID: oauthID, act: 1, snsType: SNSType.AliPay);
            return Redirect("alipays://platformapi/startapp?appId=20000021");
        }
        #endregion

        #region 注册
        /// <summary>
        /// 注册
        /// </summary>
        /// <returns></returns>
        [OnlyGetMPOpenID]
        public ActionResult Register(string redirectUrl)
        {
            //ViewData["IsROC"] = false;
            //ViewData["IsHAP"] = false;
            //ResponseModel<MallCardSettingCModel> result = CommonBusiness.GetMallCardSetting(MallID);
            //if (result.Code == CodeEnum.Success.GetValue())
            //{
            //    ViewData["IsROC"] = result.Data.IsRegisterOpenCard;
            //    ViewData["IsHAP"] = result.Data.HaveAppPassword;
            //}
            if (!string.IsNullOrWhiteSpace(redirectUrl))
            {
                var redUrl = HttpUtility.UrlEncode(redirectUrl);
                ViewBag.RedirectUrl = Mc.Web.Util.XSSHelper.XSSFilter(redUrl);
            }
            return View();
        }

        /// <summary>
        /// 验证手机号是否存在
        /// </summary>
        /// <returns></returns>
        [OnlyGetMPOpenID]
        public ActionResult CheckMobile()
        {
            return View();
        }

        /// <summary>
        /// 开卡 或者 绑卡
        /// </summary>
        /// <returns></returns>
        [OnlyGetMPOpenID]
        public ActionResult OpenOrBindCard(string callbackUrl)
        {
            if (!string.IsNullOrWhiteSpace(callbackUrl))
            {
                ViewBag.CallbackUrl = callbackUrl;
            }
            return View();
        }

        /// <summary>
        /// 选卡
        /// </summary>
        /// <returns></returns>
        [OnlyGetMPOpenID]
        public ActionResult ChooseCard()
        {
            return View();
        }

        /// <summary>
        /// 设置密码
        /// </summary>
        /// <returns></returns>
        [OnlyGetMPOpenID]
        public ActionResult Pwd()
        {
            return View();
        }

        /// <summary>
        /// 注册成功
        /// </summary>
        /// <returns></returns>
        [OnlyGetMPOpenID]
        [NotGetALiUserID]
        public ActionResult RegisterSuccess(string redirectUrl)
        {
            if (!string.IsNullOrWhiteSpace(redirectUrl))
            {
                ViewBag.CallbackUrl = redirectUrl;
            }
            //else if (!string.IsNullOrWhiteSpace(callbackUrl))
            //{
            //    backUrl = callbackUrl;
            //}
            //if (string.IsNullOrWhiteSpace(backUrl))
            //{
            //    backUrl = BasicWebConfig.SiteDomain_Home + MallID;
            //}
            //if (isGoSuccessPage == "0")
            //{
            //    return Redirect(backUrl);
            //}
            return View();
        }

        /// <summary>
        /// 用户协议
        /// </summary>
        /// <returns></returns>
        [OnlyGetMPOpenID]
        public ActionResult Agreement()
        {
            return View();
        }

        /// <summary>
        /// 用户协议
        /// </summary>
        /// <returns></returns>
        public ActionResult UserAgreement()
        {
            return View();
        }
        #endregion

        #region 换卡
        /// <summary>
        /// 换卡
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        [NotGetALiUserID]
        public ActionResult ChangeCard()
        {
            return View();
        }

        public ActionResult ChangeCardInside()
        {
            return View();
        }
        #endregion

        #region 绑定手机号
        /// <summary>
        /// 绑定手机号
        /// </summary>
        /// <returns></returns>
        public ActionResult BindMobile(string redirectUrl)
        {
            if (!string.IsNullOrWhiteSpace(redirectUrl))
            {
                ViewBag.RedirectUrl = Mc.Web.Util.XSSHelper.XSSFilter(redirectUrl);
            }
            return View();
        }
        #endregion

        #region 开卡 or 绑卡
        /// <summary>
        /// 开卡 or 绑卡
        /// </summary>
        /// <returns></returns>
        [NotGetALiUserID]
        public ActionResult OBC(string callbackUrl)
        {
            if (!string.IsNullOrWhiteSpace(callbackUrl))
            {
                ViewBag.CallbackUrl = callbackUrl;
            }
            return View();
        }

        /// <summary>
        /// 重新开卡
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        [NotGetALiUserID]
        public ActionResult ReOpenCard()
        {
            return View();
        }
        #endregion

        #region 自助积分

        /// <summary>
        /// 自助积分
        /// <param name="scanType">扫码类别（1：拍照积分，2：扫码积分，3：两者都有）</param>
        /// </summary>
        /// <returns></returns>
        [CheckLogin(businessSourceID:"19")]
        [CheckHadCard(businessSourceID: "19")]
        [CheckHadCardForALi(businessSourceID: "19")]
        public ActionResult SelfIntegral(int? scanType)
        {
            if (!scanType.HasValue)
            {
                scanType = -1;   //3
            }
            ViewBag.scanType = scanType;
            return View();
        }

        /// <summary>
        /// 上传成功提示页面
        /// </summary>
        /// <returns></returns>
        public ActionResult SelfIntegralOK()
        {
            return View();
        }

        /// <summary>
        /// 拍照申请记录
        /// </summary>
        /// <returns></returns>
        [CheckLogin(businessSourceID: "19")]
        [CheckHadCard(businessSourceID: "19")]
        [CheckHadCardForALi(businessSourceID: "19")]
        public ActionResult ApplyRecord()
        {
            return View();
        }
        [CheckLogin(businessSourceID: "19")]
        [CheckHadCard(businessSourceID: "19")]
        [CheckHadCardForALi(businessSourceID: "19")]
        public ActionResult ApplyRecordDetals(int? id)
        {
            if (!id.HasValue)
            {
                return Content("参数错误");
            }
            ViewBag.applyID = id;
            return View();
        }
        /// <summary>
        /// 自助积分指南
        /// </summary>
        /// <returns></returns>
        [CheckHadCard(businessSourceID: "19")]
        [CheckHadCardForALi(businessSourceID: "19")]
        [CheckLogin(businessSourceID: "19")]
        public ActionResult SelfIntegralGuide()
        {
            return View();
        }

        /// <summary>
        /// 提交用户资料信息
        /// </summary>
        /// <returns></returns>
        [CheckHadCard]
        [CheckHadCardForALi]
        [CheckLogin]
        public ActionResult UserInfoSubmit(string PosTicketPhoto, string scanType)
        {
            ViewBag.imgUrl = PosTicketPhoto;
            ViewBag.scanType = scanType;
            return View();
        }
        #endregion

        #region 收货地址管理
        [CheckLogin]
        public ActionResult ShippingAddressList()
        {
            return View();
        }
        [CheckLogin]
        public ActionResult ShippingAddressSelect()
        {
            return View();
        }

        [CheckLogin]
        public ActionResult ShippingAddressSubmit()
        {
            return View();
        }
        #endregion

        #region 注销账号
        [CheckLogin]
        public ActionResult UserAccountLoginOff()
        {
            return View();
        }

        /// <summary>
        /// 注销后清除Cookie
        /// </summary>
        /// <returns></returns>
        public ActionResult UserClearCookieAll()
        {
            var RdtCenterUrl = BasicWebConfig.SiteDomain_UserCenter + HttpContextData.MallID + "/center";
            //清除本地cookie
            SiteCommon.ClearCookieAll();
            return Redirect(RdtCenterUrl);
        }
        #endregion
    }
}