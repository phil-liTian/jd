using Mc.Custom.Entity.InnerAuth;
using Mc.Custom.MP.Repository.InnerAuth;
using Mc.Custom.MP.WebSite;
using Mc.Custom.MP.WebSite.Common;
using Mc.Custom.MP.WebSite.Models.ThirdAuth;
using Mc.Custom.MP.WebSite.Util;
using Mc.MPUserIdentity.AuthService.Client;
using MongoDB.Driver;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 第三方授权登陆
    /// </summary>
    public class ThirdAuthController : Controller
    {
        private static BindMPUserRepository bindMPUserRepository =>
                MongoDB.Repository.RepositoryContainer.Resolve<BindMPUserRepository>();

        #region 商户购券授权登录
        /// <summary>
        /// 第三方授权
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> Index(string user_data, string redirect_url = "http://www.mallcoo.cn", string fail_url = "http://www.mallcoo.cn")
        {
            var decodeData = string.Empty;
            // 1.解析用户信息
            #region 解析用户信息
            try
            {
                user_data = user_data.Replace("%2B", "+");
                decodeData = JYAESEncrypt.AESDecrypt(user_data, "AD42F6697B035B75", "AD42F6697B035B75");
                if (string.IsNullOrEmpty(decodeData))
                    return View("Fail", new ErrorModel { msg = "无效的商户数据", url = fail_url });
            }
            catch (Exception ex)
            {
                // 失败页面
                return View("Fail", new ErrorModel { msg = ex.Message, url = fail_url });
            }
            // 
            var jyData = Newtonsoft.Json.JsonConvert.DeserializeObject<JYUserModel>(decodeData);
            if (jyData == null)
                // 失败页面
                return View("Fail", new ErrorModel { msg = "商户数据有误", url = fail_url });
            var thirdUser = new ThirdUserModel
            {
                accountID = jyData.MerchantID,
                accountName = jyData.Merchantname,
                mobile = jyData.Mobile,
                prjName = jyData.Propertyname,
                unitNo = jyData.UnitNo,
                redirectUrl = redirect_url
            };
            #endregion
            // 2.是否已关联猫酷用户
            var bindUsers = await bindMPUserRepository.GetListAsync(e => e.AccountID == thirdUser.accountID
                && e.Status == Enum.InnerAuth.BindUserStatus.Bind);
            if (bindUsers.Count == 0)
            {
                // 未关联，跳转到绑定页面
                return View("Bind", thirdUser);
            }

            // 3.已关联猫酷用户是否登录 
            if (WebSiteAuth.IsLogin())
            {
                // 3.1 登陆用户是否为关联用户
                var login_user = WebSiteAuth.GetLoginUser();
                if (login_user != null && bindUsers.Any(e => e.UID == login_user.ID))
                {
                    // 是关联用户直接跳转到redirect_url
                    return Redirect(redirect_url);
                }
            }
            // 4 静默登录
            return Redirect(await DefaultLoginUrl(bindUsers.FirstOrDefault(), redirect_url));
        }

        public ActionResult Bind()
        {
            return View(new BindUserModel());
        }
        public ActionResult Fail()
        {
            return View(new ErrorModel { msg = "无效的商户数据", url = "http://www.baidu.com" });
        }

        /// <summary>
        /// 登陆账户校验
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult CheckMcAccount(BindUserModel model)
        {
            if (string.IsNullOrEmpty(model.UserName) || string.IsNullOrEmpty(model.Password))
                return Json(new { success = false, err = "用户名或密码不能为空" });
            model.Password = model.Password.PasswordEncryption();
            var loginRes = AuthAPIClient.GetInstance.LoginCMSUser(model.UserName, model.Password);
            if (loginRes == null)
                return Json(new { success = false, err = "用户名或密码不正确" });
            var mcUser = new ThirdUserModel
            {
                accountName = loginRes.ShopName,
                mobile = loginRes.Mobile,
                nickName = loginRes.NickName,
                prjName = loginRes.MallName
            };
            return Json(new { success = true, d = mcUser });
        }


        public async Task<JsonResult> DoBind(BindUserModel model)
        {
            if (string.IsNullOrEmpty(model.UserName) || string.IsNullOrEmpty(model.Password))
                return Json(new { success = false, err = "用户名或密码不能为空" });
            model.Password = model.Password.PasswordEncryption();
            var loginRes = AuthAPIClient.GetInstance.LoginCMSUser(model.UserName, model.Password);
            if (loginRes == null)
                return Json(new { success = false, err = "用户名或密码不正确" });
            // 调用第三方接口确认绑定关系
            var b_u = new
            {
                Propertyname = model.prjName,
                MerchantID = model.accountID,
                Merchantname = model.accountName,
                Bsid = loginRes.ID,
                UnitNo = model.unitNo,
                Mobile = model.mobile,
                OperationType = "Bind",
                Recordstatus = "success"
            };
            var bin_res = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = 10653,
                Method = "GetMKBindMerchantResult",
                Args = new List<string> { JsonConvert.SerializeObject(b_u) }
            });
            if (bin_res.Code != 1)
            {
                return Json(new { success = false });
            }
            var binduser = new BindMPUser
            {
                Password = model.Password,
                UserName = model.UserName,
                AccountID = model.accountID,
                AccountName = model.accountName,
                MallIDList = loginRes.MallIDList,
                MallName = loginRes.MallName,
                ShopIDList = loginRes.ShopIDList,
                ShopName = loginRes.ShopName,
                Mobile = model.mobile,
                PrjName = model.prjName,
                UID = loginRes.ID,
                CreatorID = loginRes.ID,
                CreateTime = DateTime.Now,
                Creator = loginRes.RealName,
                Status = Enum.InnerAuth.BindUserStatus.Bind,
            };
            await bindMPUserRepository.InsertAsync(binduser);
            // 3.2 静默登录
            return Json(new { success = true, url = await DefaultLoginUrl(binduser, model.redirectUrl) });
        }

        public ActionResult DefaultLogin(string redirect_url, int code = 0)
        {
            if (code == 103)//用户修改了密码
            {
                return View("Fail", new ErrorModel { msg = "用户名或密码不正确", url = redirect_url });
            }
            if (code > 100)
            {
                return View("Fail", new ErrorModel { msg = "猫酷授权登陆失败",url = redirect_url });
            }
            if (string.IsNullOrEmpty(redirect_url))
            {
                return View("Fail", new ErrorModel { msg = "redirect_url不能为空" });
            }
            if (WebSiteAuth.IsLogin())
            {
                // 3.1 登陆用户是否为关联用户
                var login_user = WebSiteAuth.GetLoginUser();
                if (login_user != null)
                {
                    // 3.2 静默登录
                    if (!redirect_url.Contains("Ticket"))
                    {
                        var ticket = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{login_user.ID}_{login_user.Mobile}"));
                        if (redirect_url.Contains("?"))
                        {
                            redirect_url += "&Ticket=" + ticket;
                        }
                        else
                        {
                            redirect_url += "?Ticket=" + ticket;
                        }
                    }
                    // 是关联用户直接跳转到redirect_url
                    return Redirect(redirect_url);
                }
            }
            return Redirect(redirect_url);
        }

        public async Task<string> DefaultLoginUrl(BindMPUser binduser, string backUrl = "",string backHostUrl = "")
        {
            if (string.IsNullOrEmpty(backHostUrl))
            {
                backUrl = HttpUtility.UrlEncode(WebConfig.SiteDomain_Current + "ThirdAuth/DefaultLogin?redirect_url=" + HttpUtility.UrlEncode(backUrl));
            }
            else
            {
                backUrl = HttpUtility.UrlEncode(backHostUrl + "?redirect_url=" + HttpUtility.UrlEncode(backUrl));
            }
            var appid = "599c026e55cc892b186a749a";
            var privatekey = "368a13a076a3eb8f";
            var publickey = "7rNeBI";
            var authConfig = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigByKeyAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest { 
                ConfigKey = "ThirdAuthOpenPlateformParam"
            });
            if (authConfig.Code == 1 && authConfig.Data != null && !string.IsNullOrEmpty(authConfig.Data.ConfigValue))
            {
                var cf_vals = authConfig.Data.ConfigValue.Split('#');
                if(cf_vals.Length==3)
                {
                    appid = cf_vals[0];
                    privatekey = cf_vals[1];
                    publickey = cf_vals[2];
                }
            }

            var timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            var jsonData = JsonConvert.SerializeObject(new { Name = binduser.UserName, Pwd = binduser.Password });
            var encryptString = "{publicKey:" + publickey + ",timeStamp:" + timeStamp + ",data:" + jsonData + ",privateKey:" + privatekey + "}";
            var sign = Mc.Web.Util.EncryptHelper.MD5EncryptTo16(encryptString);

            return WebConfig.IAuth_MP + $"Home/DefaultLogin?appID={appid}&publicKey={publickey}&timeStamp={timeStamp}&name={binduser.UserName}&pwd={binduser.Password}&sign={sign}&callBack={backUrl}";
        }
        #endregion

        #region 悦管家授权登录
        /// <summary>
        /// 自动登录或授权绑定
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> Auth(string shop_data, 
            string redirect_url = "http://www.mallcoo.cn")
        {
            string[] datas;
            #region 解析用户信息
            // sap用户ID+sap商户ID+猫酷商场ID+猫酷商户ID
            try
            {
                datas = Encoding.UTF8.GetString(Convert.FromBase64String(shop_data)).Split('_');
                if (datas.Length != 4)
                    return View("Fail", new ErrorModel { msg = "授权登录参数有误", url = redirect_url });
            }
            catch
            {
                return View("Fail", new ErrorModel { msg = "授权参数有误", url = redirect_url });
            }
            var shop = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest { 
                MallID = long.Parse(datas[2]),
                MainID = datas[1]
            });
            if(shop.Data == null)
            {
                return View("Fail", new ErrorModel { msg = "未关联有效的猫酷商户", url = redirect_url });
            }
            var thirdUser = new ThirdUserModel
            {
                accountID = datas[0]+datas[1],
                redirectUrl = redirect_url,
                remark = shop_data,
                prjName = shop.Data.MallName,
                shopName = shop.Data.ShopName
            };
            #endregion
            // 2.是否已关联猫酷用户
            var bindUsers = await bindMPUserRepository.GetListAsync(e =>e.MallIDList.Contains(long.Parse(datas[2])) 
                && e.AccountID == thirdUser.accountID
                && e.Status == Enum.InnerAuth.BindUserStatus.Bind);
            if (bindUsers.Count == 0 || !IsMpUserEffect(bindUsers.FirstOrDefault()))
            {
                // 关联对应的商户账户
                var shopList = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetUserListByMID(new MPUserIdentity.ContractModel.GetUserListByMIDParam
                {
                    MallID = shop.Data.MallID,
                    ShopID = shop.Data.ShopID,
                    PageIndex = 1,
                    PageSize = 100,
                    Status = 1
                });
                
                if (shopList.Code != MPUserIdentity.Code.CodeEnum.Success)
                {
                    shopList.Data = new MPUserIdentity.ContractModel.BasePageModel<MPUserIdentity.ContractModel.CMSUserSModel>
                    {
                        DataList = new List<MPUserIdentity.ContractModel.CMSUserSModel>()
                    };
                }
                ViewBag.ShopList = shopList.Data.DataList.Select(e => new {
                    label = e.Name,
                    value = e.ID
                });

                // 未关联，跳转到绑定页面
                ViewBag.RedirectUrl = redirect_url;
                return View(thirdUser);
            }

            // 3.已关联猫酷用户是否登录 
            if (WebSiteAuth.IsLogin())
            {
                // 3.1 登陆用户是否为关联用户
                var login_user = WebSiteAuth.GetLoginUser();
                if (login_user != null && bindUsers.Any(e => e.UID == login_user.ID))
                {
                    // 3.2 静默登录
                    return Redirect(WebConfig.SiteDomain_Current + "ThirdAuth/DefaultYGJLogin?redirect_url="+ HttpUtility.UrlEncode(redirect_url));
                }
            }

            // 4 静默登录
            return Redirect(await DefaultLoginUrl(bindUsers.FirstOrDefault(), redirect_url, WebConfig.SiteDomain_Current + "ThirdAuth/DefaultYGJLogin"));
        }

        private const string DESKEY = "$Ln1Dp@2";

        private string EncryptTicket(string ticket,string userName)
        {
            // 用户token  + 时间戳(用于校验用户token的时效性)
            var token = HttpContext.Request.Cookies[MPUserIdentity.AuthService.Client.WebSiteAuth.SessionCookieName]?.Value ?? "";
            ticket = $"{ticket}_{token}_{DateTime.Now.ToTimestamp()}_{userName}";
            // 加密
            var desVal =  ticket.DES64Encrypt(DESKEY, PaddingMode.Zeros);
            // 转base64
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(desVal));
        }

        private bool IsMpUserEffect(BindMPUser bind_user)
        {
            var mp_user = AuthAPIClient.GetInstance.LoginCMSUser(bind_user.UserName, bind_user.Password);
            if (mp_user == null || mp_user.ID == 0)
            {
                // 密码变更
                return false;
            }
            return true;
        }

        public async Task<ActionResult> UnAuth(string shop_data,
            string redirect_url = "http://www.mallcoo.cn")
        {
            // sap用户ID+sap商户ID+猫酷商场ID+猫酷商户ID
            var datas = Encoding.UTF8.GetString(Convert.FromBase64String(shop_data)).Split('_');
            if (datas.Length != 4)
                return View("Fail", new ErrorModel { msg = "解绑参数有误", url = redirect_url });
            var thirdUser = new ThirdUserModel
            {
                accountID = datas[0] + datas[1],
                redirectUrl = redirect_url,
                remark = shop_data,
            };

            var accountID = datas[0] + datas[1];
            // 2.解绑
            await bindMPUserRepository.FindOneAndUpdateAsync(e => e.MallIDList.Contains(long.Parse(datas[2]))
                && e.AccountID == accountID, BindMPUserRepository.Update.Set(e=>e.Status, Enum.InnerAuth.BindUserStatus.UnBind)
                .Set(e => e.UpdateTime, DateTime.Now));
            // 退出登录
            try
            {
                AuthAPIClient.GetInstance.Logout();
            }
            catch { }

            return Redirect(WebConfig.SiteDomain_Current + "ThirdAuth/DefaultYGJLogin?redirect_url=" + HttpUtility.UrlEncode(redirect_url));
        }


        public async Task<JsonResult> DoShopAccountBind(BindUserModel model)
        {
            if (string.IsNullOrEmpty(model.UserName) || string.IsNullOrEmpty(model.Password))
                return Json(new { success = false, err = "用户名或密码不能为空" });
            model.Password = model.Password.PasswordEncryption();
            var loginRes = AuthAPIClient.GetInstance.LoginCMSUser(model.UserName, model.Password);
            if (loginRes == null)
                return Json(new { success = false, err = "用户名或密码不正确" });

            // sap用户ID+sap商户ID+猫酷商场ID+猫酷商户ID
            var datas = Encoding.UTF8.GetString(Convert.FromBase64String(model.remark)).Split('_');

            var binduser = new BindMPUser
            {
                Password = model.Password,
                UserName = model.UserName,
                AccountID = datas[0] + datas[1],
                AccountName = model.UserName,
                MallIDList = loginRes.MallIDList,
                MallName = loginRes.MallName,
                ShopIDList = loginRes.ShopIDList,
                ShopName = loginRes.ShopName,
                Mobile = model.mobile,
                PrjName = loginRes.MallName,
                UID = loginRes.ID,
                CreatorID = loginRes.ID,
                CreateTime = DateTime.Now,
                Creator = loginRes.RealName,
                Status = Enum.InnerAuth.BindUserStatus.Bind,
            };
            await bindMPUserRepository.FindOneAndUpdateAsync(e=>e.AccountID == binduser.AccountID&&e.UID == binduser.UID, binduser,isUpsert:true);
            // 3.2 静默登录
            return Json(new { success = true, url = await DefaultLoginUrl(binduser, model.redirectUrl, WebConfig.SiteDomain_Current + "ThirdAuth/DefaultYGJLogin") });
        }

        public ActionResult DefaultYGJLogin(string redirect_url, int code = 0)
        {
            if (code > 100)
            {
                return View("Fail", new ErrorModel { msg = "猫酷授权登陆失败", url = redirect_url });
            }
            if (string.IsNullOrEmpty(redirect_url))
            {
                return View("Fail", new ErrorModel { msg = "redirect_url不能为空" });
            }
            if (WebSiteAuth.IsLogin())
            {
                // 3.1 登陆用户是否为关联用户
                var login_user = WebSiteAuth.GetLoginUser();
                if (login_user != null)
                {
                    // 3.2 静默登录
                    if (!redirect_url.Contains("Ticket"))
                    {
                        var ticket = $"{login_user.ID}_{login_user.Mobile}";
                        if (redirect_url.Contains("?"))
                        {
                            redirect_url += "&Ticket=" + EncryptTicket(ticket, login_user.Name);
                        }
                        else
                        {
                            redirect_url += "?Ticket=" + EncryptTicket(ticket, login_user.Name);
                        }
                    }
                }
            }
            ViewBag.RedirectUrl = HttpUtility.UrlEncode(redirect_url);
            return View();
        }
        #endregion

        #region 联登定制
        /// <summary>
        /// 无锡愉悦天成MP
        /// </summary>
        /// <param name="ticket"></param>
        /// <param name="_iaid"></param>
        /// <returns></returns>
        public ActionResult YYTC(string ticket, string _iaid = "JyxIbt")
        {
            return Redirect(WebConfig.IAuth_MP + $"auth/Index2/?_iaid={_iaid}&ticket={ticket}");
        }

        /// <summary>
        /// 联登中间页
        /// </summary>
        /// <param name="ticket"></param>
        /// <param name="_iaid"></param>
        /// <returns></returns>
        public ActionResult Temp(string code, string _iaid = "JyxIbt")
        {
            return Redirect(WebConfig.IAuth_MP + $"auth/Index2/?_iaid={_iaid}&ticket={code}");
        }

        /// <summary>
        /// 无锡愉悦天成CRM
        /// </summary>
        /// <param name="ticket"></param>
        /// <param name="_iaid"></param>
        /// <returns></returns>
        public async Task<ActionResult> YYTCCRM(string ticket, string _iaid = "JyxIbt")
        {
            var callback = "https%3A%2F%2Fmp-t.mallcoo.cn%2Fa%2Fopen%2Fmpuser%2Fv4%2Foauth%2Fbaseinfo%3Fappid%3D607044e6812f2c2644f3e118%26publickey%3DktvPDt%26iauthid%3DJyxIbt%26callbackurl%3Dhttp%253A%252F%252Fcrm-t.mallcoo.cn%252Fa%252Fpassport%252Fmplogincallback%253Fcallback%253Dhttps%25253A%25252F%25252Fcrm-t.mallcoo.cn%25252Fa%25252Fcrm%25252Fgroup%25252Flist";
            var backUrl = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigByKeyAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                ConfigKey = "YYTCCRM_UNION_CALLBACK"
            });
            if(backUrl.Code==1 && !string.IsNullOrEmpty(backUrl.Data?.ConfigValue))
            {
                callback = backUrl.Data?.ConfigValue;
            }
            return Redirect(WebConfig.IAuth_MP + $"auth/Index2/?_iaid={_iaid}&ticket={ticket}&callbackMP={callback}");
        }

        /// <summary>
        /// 钉钉联登
        /// </summary>
        /// <param name="ticket"></param>
        /// <param name="_iaid"></param>
        /// <returns></returns>
        public ActionResult DDLogin(string corpId = "ding1c03732ce62d1b25", string _iaid = "fo4-IX")
        {
            ViewBag.RedirectUrl = WebConfig.IAuth_MP + $"auth/Index2/?_iaid={_iaid}";
            ViewBag.CorpId = corpId;
            return View();
        }

        /// <summary>
        /// 中南集团泛微联登
        /// </summary>
        /// <param name="ticket"></param>
        /// <param name="_iaid"></param>
        /// <returns></returns>
        public ActionResult WeaverSso(string userAccount, string token,string callTime, string _iaid = "mHUfsO")
        {
            return Redirect(WebConfig.IAuth_MP + $"auth/Index2/?_iaid={_iaid}&ticket={token}_{callTime}_{userAccount}");
        }


        /// <summary>
        /// 君超中心-猫管家登录选择定制
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> JcAuth(long shop_id,
            string redirect_url = "http://www.mallcoo.cn",string fail_url = "",long mall_id=13147)
        {

            var shop = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest
            {
                MallID = mall_id,
                ShopID = shop_id
            });
            if (shop.Data == null)
            {
                return View("Fail", new ErrorModel { msg = "未关联有效的猫酷商户", url = redirect_url });
            }

            var thirdUser = new ThirdUserModel
            {
                redirectUrl = redirect_url,
                prjName = shop.Data.MallName,
                shopName = shop.Data.ShopName
            };

            // 关联对应的商户账户
            var shopList = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetUserListByMID(new MPUserIdentity.ContractModel.GetUserListByMIDParam
            {
                MallID = shop.Data.MallID,
                ShopID = shop.Data.ShopID,
                PageIndex = 1,
                PageSize = 100,
                Status = 1
            });

            if (shopList.Code != MPUserIdentity.Code.CodeEnum.Success)
            {
                shopList.Data = new MPUserIdentity.ContractModel.BasePageModel<MPUserIdentity.ContractModel.CMSUserSModel>
                {
                    DataList = new List<MPUserIdentity.ContractModel.CMSUserSModel>()
                };
            }

            // 已关联猫酷用户是否登录 
            if (WebSiteAuth.IsLogin())
            {
                // 登陆用户是否为关联用户
                var login_user = WebSiteAuth.GetLoginUser();
                if (login_user != null && shopList.Data.DataList.Any(e => e.ID == login_user.ID))
                {
                    // 直接跳转
                    return Redirect(redirect_url);
                }
            }

            ViewBag.ShopList = shopList.Data.DataList.Select(e => new {
                label = e.Name,
                value = e.ID
            });
            ViewBag.RedirectUrl = HttpUtility.UrlEncode(WebConfig.SiteDomain_Current + "ThirdAuth/JcAuth?shop_id=" + shop_id
                    + "&mall_id=" + mall_id + "&redirect_url=" + HttpUtility.UrlEncode(redirect_url) + "&fail_url=" + HttpUtility.UrlEncode(fail_url));
            ViewBag.FailUrl = fail_url;
            return View(thirdUser);
        }

        /// <summary>
        /// 君超中心-猫管家登录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<JsonResult> DoJcMpUserLogin(BindUserModel model)
        {
            if (string.IsNullOrEmpty(model.UserName) || string.IsNullOrEmpty(model.Password))
                return Json(new { success = false, err = "用户名或密码不能为空" });
            model.Password = model.Password.PasswordEncryption();
            var loginRes = AuthAPIClient.GetInstance.LoginCMSUser(model.UserName, model.Password);
            if (loginRes == null)
                return Json(new { success = false, err = "用户名或密码不正确" });
            // 登录
            var bind_mp_user = new BindMPUser
            {
                UserName = model.UserName,
                Password = model.Password,
            };
            model.redirectUrl = HttpUtility.UrlDecode(model.redirectUrl);
            return Json(new { success = true,url = await DefaultLoginUrl(bind_mp_user, 
                model.redirectUrl) });
        }
        #endregion
    }
}