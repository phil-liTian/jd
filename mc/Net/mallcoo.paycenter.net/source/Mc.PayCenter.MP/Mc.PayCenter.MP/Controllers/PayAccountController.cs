using Mc.MPUserIdentity.Enum;
using Mc.OPService.ContractModel;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Entity.PlatformAccountConfig;
using Mc.PayCenter.Entity.Task;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Models;
using Mc.PayCenter.MP.Models.AccountConfig;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.SDK.AliPay;
using Mc.PayCenter.Service;
using Mc.PayCenter.Service.ChannelPay;
using Mc.PayCenter.Service.PayAccountConfig;
using Mc.PayCenter.Service.WxBusiness;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Encrypt;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Org.BouncyCastle.Asn1.Ocsp;
using Raven.AspNetCore.WebApiExtensions.Tracing;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Security.Policy;
using System.Text.RegularExpressions;
using System.Web;
using ZXing;
using ZXing.QrCode;
using ZXing.QrCode.Internal;

namespace Mc.PayCenter.MP.Controllers
{
    public class PayAccountController : BaseController
    {
        PayAccountService _service = GlobalAppContext.ServiceProvider.GetRequiredService<PayAccountService>();

        AppAccountService _appService = AppAccountService.Instance;
        RouteConfigService _routeService = GlobalAppContext.ServiceProvider.GetRequiredService<RouteConfigService>();
        SPMallService _mallService = GlobalAppContext.ServiceProvider.GetRequiredService<SPMallService>();
        static ServiceAccountService _serviceAccountService = GlobalAppContext.ServiceProvider.GetRequiredService<ServiceAccountService>();
        static PayAccountVersionService _versionService = GlobalAppContext.ServiceProvider.GetRequiredService<PayAccountVersionService>();
        static MallSpecialChannelService _specialChannelService = new MallSpecialChannelService();
        static PayChannelService _channelService = new PayChannelService();



        static PayAccountConfigExtTaskService _accountExtService = GlobalAppContext.ServiceProvider.GetRequiredService<PayAccountConfigExtTaskService>();
        static CreateApplyMentOrderTaskService _applyMentOrderTaskService = GlobalAppContext.ServiceProvider.GetRequiredService<CreateApplyMentOrderTaskService>();



        private FundOverseaService fundOverseaService = GlobalAppContext.ServiceProvider.GetRequiredService<FundOverseaService>();

        /// <summary>
        /// 任务
        /// </summary>
        private ExecuteShopStateTaskService executeShopStateTaskService = new ExecuteShopStateTaskService();

        PlatformAccountService _platformService = GlobalAppContext.ServiceProvider.GetRequiredService<PlatformAccountService>();

        //进件业务Service
        ShopApplyService _shopApplyService = GlobalAppContext.ServiceProvider.GetRequiredService<ShopApplyService>();

        //商户支付账号Service
        ShopPayAccountService _shopPayAccountService = GlobalAppContext.ServiceProvider.GetRequiredService<ShopPayAccountService>();

        private string depositAmount = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DepositAmount"];

        /// <summary>
        /// 任务
        /// </summary>
        private ExportTaskService exportTaskSer = new ExportTaskService();

        public ActionResult Index()
        {
            return Content("");
        }

        // GET: PayAccount
        public async Task<ActionResult> List()
        {
            ViewBag.AppList = await _appService.GetAll();
            //ViewBag.RuleList = await _routeService.GetAll();
            ViewBag.AppList = await _appService.GetAll();
            if (Identity.CMSUser.IdentityType == CMSUserType.InnerUser)
                ViewBag.MallList = _mallService.GetAll();
            else
                ViewBag.MallList = _mallService.GetMallListByIDList(Identity.CMSUser.MallIDList);
            ViewBag.AccountTypeDic = await AccountTypeDic();
            return View();
        }
        public async Task<ActionResult> Add(string id = "", long typeId = 0)
        {
            var account = new PayAccountConfig
            {
                CreateTime = DateTime.Now,
                CreateUserId = Identity.CMSUser.ID,
                Creator = Identity.CMSUser.NickName,
            };
            string action = "新增";
            if (!string.IsNullOrEmpty(id))
            {
                account = await _service.GetById(id);
                action = "编辑";
                ViewBag.Title = "编辑支付账号";

                //获取规则名称
                if (!string.IsNullOrEmpty(account.ID) && account.AccountType == AccountType.Customer)
                {
                    var rule = await _routeService.GetById(account.RuleId);
                    ViewBag.RuleName = rule?.RuleName;
                }

                try
                {
                    //传递支付业务，获取appids列表
                    Mc.OPService.ContractModel.GetAppIdsRequest request = new Mc.OPService.ContractModel.GetAppIdsRequest()
                    {

                        PlatForm = Mc.OPService.Enum.PlatForm.Ali,
                        AppType = OPService.Enum.AliAppBizType.Pay,
                        MallID = account.MallId
                    };
                    var response = await Mc.OPService.Client.APIClient.GetInstance.GetAppIdsAsync(request);

                    if (response.Code == Mc.OPService.Code.CodeEnum.Success && response.Data != null && response.Data.Count > 0)
                    {
                        ViewBag.AliAppIds = response.Data;
                    }
                }
                catch { }
            }
            else
            {
                AccountType type = AccountType.None;
                if (typeId != 0)
                {
                    if (typeId < 0)
                    {
                        type = (AccountType)Math.Abs(typeId);
                        ViewBag.Title = $"{action}{type.Description()}";
                    }
                    else
                    {
                        type = AccountType.Customer;
                        ViewBag.AppRuleList = await _routeService.GetAll();
                    }
                    ViewBag.Title = $"{action}{type.Description()}";
                    account.AccountType = type;
                }
                account.Paramers = new List<RouteParamer>();
            }
            //获取商场列表
            if (account.AccountType != AccountType.Project)
            {
                if (Identity.CMSUser.IdentityType == CMSUserType.InnerUser)
                    ViewBag.MallList = _mallService.GetAll();
                else
                    ViewBag.MallList = _mallService.GetMallListByIDList(Identity.CMSUser.MallIDList);
            }
            //获取应用列表
            if (account.AccountType == AccountType.Customer || account.AccountType == AccountType.MallApp)
            {
                ViewBag.AppList = await _appService.GetAll();
            }

            //获取渠道
            var SpecialChannels = await GetSpecialChannels(account.MallId);
            ViewBag.SpecialChannels = SpecialChannels;

            //获取所有的渠道参数配置列表
            ViewBag.ChannelParamsConfigs = (await _channelService.GetAllChannelParamsConfig()).ToList();
            //获取所有的渠道列表
            ViewBag.AllChannelInfos = await _channelService.GetAllChannelInfos();
            return View("AddCustomerAccount", account);
        }

        /// <summary>
        /// 数据
        /// </summary>
        /// <param name="model"></param>
        /// <param name="jsFunc">方法</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据多少</param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(PayAccountSearchModel model, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var accountType = AccountType.None;
            if (model.RuleId < 0)
            {
                accountType = (AccountType)Math.Abs(model.RuleId);
                model.RuleId = 0;
            }
            else
            {
                accountType = (AccountType)model.RuleId;
            }
            List<long> mallList = null;
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser)
                mallList = Identity.CMSUser.MallIDList;
            var tupleItem = await _service.GetPage(mallList, accountType, model.MallId, model.ProjectId, model.RuleId, model.AppId, pageIndex, pageSize);
            var list = tupleItem.Item1;
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> Add(PayAccountAddModel model)
        {
            try
            {
                var account = model.ToConfig();
                account.CreateTime = DateTime.Now;
                //取登录名
                account.Creator = Identity.CMSUser.Name;
                account.CreateUserId = Identity.CMSUser.ID;
                if (!string.IsNullOrEmpty(model.WxMpCert))
                {
                    account.AccountGroup.MpPay.Certificate = Convert.FromBase64String(model.WxMpCert);
                }
                if (!string.IsNullOrEmpty(model.WxOpenCert))
                {
                    account.AccountGroup.OpenPay.Certificate = Convert.FromBase64String(model.WxOpenCert);
                }
                if (!string.IsNullOrEmpty(model.UnionCert))
                {
                    account.AccountGroup.UnionPay.CertBytes = Convert.FromBase64String(model.UnionCert);
                }
                if (!string.IsNullOrWhiteSpace(model.WxMinCert))
                {
                    account.AccountGroup.WxMinPayAccount.Certificate = Convert.FromBase64String(model.WxMinCert);
                }
                if (!string.IsNullOrWhiteSpace(model.JdCert))
                {
                    account.AccountGroup.JdPayAccount.Certificate = Convert.FromBase64String(model.JdCert);
                    account.AccountGroup.JdPayAccount.CertificateString = model.JdCert;
                }
                if (!string.IsNullOrWhiteSpace(model.JdNoSecApiCert))
                {
                    account.AccountGroup.JdNoSecPayAccount.Certificate = Convert.FromBase64String(model.JdNoSecApiCert);
                    account.AccountGroup.JdNoSecPayAccount.CertificateString = model.JdNoSecApiCert;
                }
                if (!string.IsNullOrWhiteSpace(model.JdNoSecAgreeMentCert))
                {
                    account.AccountGroup.JdNoSecPayAccount.AgreementCert = Convert.FromBase64String(model.JdNoSecAgreeMentCert);
                    account.AccountGroup.JdNoSecPayAccount.AgreementCertString = model.JdNoSecAgreeMentCert;
                }

                if (!string.IsNullOrWhiteSpace(model.JsbPrivateCert))
                {
                    account.AccountGroup.JsbPayAccount.Certificate = Convert.FromBase64String(model.JsbPrivateCert);
                    account.AccountGroup.JsbPayAccount.CertificateString = model.JsbPrivateCert;
                }

                if (!string.IsNullOrWhiteSpace(model.JsbBankPubCert))
                {
                    account.AccountGroup.JsbPayAccount.BankPubCert = Convert.FromBase64String(model.JsbBankPubCert);
                    account.AccountGroup.JsbPayAccount.BankPubCertString = model.JsbBankPubCert;
                }

                if (!string.IsNullOrWhiteSpace(model.InJoyWxMinPrivateCert))
                {
                    account.AccountGroup.InJoyWxminPay.PrivateCert = Convert.FromBase64String(model.InJoyWxMinPrivateCert);
                }

                if (!string.IsNullOrWhiteSpace(model.InJoyWxMinPublicCert))
                {
                    account.AccountGroup.InJoyWxminPay.PublicCert = Convert.FromBase64String(model.InJoyWxMinPublicCert);
                }

                if (!string.IsNullOrWhiteSpace(model.YsfMinPrivateCert))
                {
                    account.AccountGroup.YSFMinPayAccount.PrivateCert = Convert.FromBase64String(model.YsfMinPrivateCert);
                }

                if (!string.IsNullOrWhiteSpace(model.YsfMinMinPublicCert))
                {
                    account.AccountGroup.YSFMinPayAccount.PubCert = Convert.FromBase64String(model.YsfMinMinPublicCert);
                }

                if (model.AccountGroup.MpPay.IsSubAccount && model.ServiceAccountId > 0)
                {
                    var serviceAccount = await _serviceAccountService.GetById(model.ServiceAccountId);
                    if (serviceAccount == null)
                        //throw new McPayMpException("未找到服务商账号");

                        throw new McPayMpException(ResponseCode.ServiceAccountNotFound);

                    account.AccountGroup.MpPay.ParentAppId = serviceAccount.ParentAppId;
                    account.AccountGroup.MpPay.ParentMchId = serviceAccount.ParentMchId;
                    account.AccountGroup.MpPay.ParentPayKey = serviceAccount.ParentPayKey;
                    account.AccountGroup.MpPay.CertificatePwd = serviceAccount.CertificatePwd;
                    account.AccountGroup.MpPay.Certificate = serviceAccount.Certificate;
                    account.AccountGroup.MpPay.PayKey = serviceAccount.ParentPayKey;
                }
                if (model.AccountGroup.WxMinPayAccount.IsSubAccount && model.MinServiceAccountId > 0)
                {
                    var serviceAccount = await _serviceAccountService.GetById(model.MinServiceAccountId);
                    if (serviceAccount == null)
                        //throw new Exception("未找到小程序服务商账号");
                        throw new McPayMpException(ResponseCode.MinServiceAccountNotFound);

                    account.AccountGroup.WxMinPayAccount.ParentAppId = serviceAccount.ParentAppId;
                    account.AccountGroup.WxMinPayAccount.ParentMchId = serviceAccount.ParentMchId;
                    account.AccountGroup.WxMinPayAccount.ParentPayKey = serviceAccount.ParentPayKey;
                    account.AccountGroup.WxMinPayAccount.CertificatePwd = serviceAccount.CertificatePwd;
                    account.AccountGroup.WxMinPayAccount.Certificate = serviceAccount.Certificate;
                    account.AccountGroup.WxMinPayAccount.PayKey = serviceAccount.ParentPayKey;
                }

                //小程序账号组的问题
                if (model.AccountGroup.WxMinPayAccounts != null && model.AccountGroup.WxMinPayAccounts.Count > 0)
                {
                    //先做证书的处理
                    foreach (var item in model.AccountGroup.WxMinPayAccounts)
                    {
                        if (!string.IsNullOrEmpty(item.CertificateString))
                        {
                            item.Certificate = Convert.FromBase64String(item.CertificateString);
                        }
                        //判断是否是子账户
                        if (item.IsSubAccount && model.MinServiceAccountId > 0)
                        {
                            var serviceAccount = await _serviceAccountService.GetById(model.MinServiceAccountId);
                            if (serviceAccount == null)
                                //throw new Exception("未找到小程序服务商账号");
                                throw new McPayMpException(ResponseCode.MinServiceAccountNotFound);

                            item.ParentAppId = serviceAccount.ParentAppId;
                            item.ParentMchId = serviceAccount.ParentMchId;
                            item.ParentPayKey = serviceAccount.ParentPayKey;
                            item.CertificatePwd = serviceAccount.CertificatePwd;
                            item.Certificate = serviceAccount.Certificate;
                            item.PayKey = serviceAccount.ParentPayKey;
                        }
                    }
                }

                #region 公共支付账号

                account.AccountGroup.CommonPayAccountList = new List<CommonPayAccount>();
                if (model.CommonPayAccountList != null && model.CommonPayAccountList.Count > 0)
                {
                    foreach (var itemAccount in model.CommonPayAccountList)
                    {
                        CommonPayAccount commonPayAccount = new CommonPayAccount();
                        commonPayAccount.Channel = itemAccount.ChannelId;

                        Dictionary<string, object> dicPayAccount = new Dictionary<string, object>();
                        foreach (var itemParams in itemAccount.ParamsItems)
                        {
                            if (itemParams.ParamsSourceType == ParamsSourceType.Cert)
                            {
                                if (itemParams.ParamsValue != null)
                                {
                                    dicPayAccount.Add(itemParams.ParamsLabel, Convert.FromBase64String(itemParams.ParamsValue));
                                }
                                else
                                {
                                    dicPayAccount.Add(itemParams.ParamsLabel, null);
                                }
                            }
                            else if (itemParams.ParamsSourceType == ParamsSourceType.Text)
                            {
                                dicPayAccount.Add(itemParams.ParamsLabel, itemParams.ParamsValue);
                                if (itemParams.ParamsUseType == ParamsUseType.MchId)
                                {
                                    commonPayAccount.MerchantNo = itemParams.ParamsValue;
                                }
                                else if (itemParams.ParamsUseType == ParamsUseType.AppId)
                                {
                                    commonPayAccount.AppId = itemParams.ParamsValue;
                                }
                            }
                            else if (itemParams.ParamsSourceType == ParamsSourceType.ListBool)
                            {
                                dicPayAccount.Add(itemParams.ParamsLabel, Convert.ToBoolean(itemParams.ParamsValue));
                            }
                        }
                        string accountJson = JsonConvert.SerializeObject(dicPayAccount);
                        commonPayAccount.AccountDocument = MongoDB.Bson.Serialization.BsonSerializer.Deserialize<BsonDocument>(accountJson);
                        account.AccountGroup.CommonPayAccountList.Add(commonPayAccount);
                    }
                }

                #endregion

                //插入PayAccountConfigExtTask
                var cmbEditAccount = account.AccountGroup.CmbPayAccount;
                if (cmbEditAccount != null && !string.IsNullOrEmpty(cmbEditAccount.BranchNo) && !string.IsNullOrEmpty(cmbEditAccount.MerchantNo))
                {
                    PayAccountConfigExtTask extTask = new PayAccountConfigExtTask
                    {
                        Interval = 30,
                        NextExeTime = DateTime.Now.AddSeconds(30),
                        AccountId = account.ID
                    };
                    await _accountExtService.InsertTask(extTask);
                }

                //插入PayAccountConfigExtTask
                var wxMpEditAccount = account.AccountGroup.MpPay;
                if (wxMpEditAccount != null && wxMpEditAccount.IsSubAccount == true && !string.IsNullOrEmpty(wxMpEditAccount.ParentPayKey) && !string.IsNullOrEmpty(wxMpEditAccount.ParentMchId))
                {
                    WxServicePlatformCertRenewTask renewTask = new WxServicePlatformCertRenewTask
                    {
                        Interval = 15,
                        NextExeTime = DateTime.Now.AddSeconds(10),
                        AccountId = account.ID,
                        Channel = (int)PayChannel.WxPointNoSec,
                        CreateTime = DateTime.Now
                    };
                    await _accountExtService.InsertWxServicePlatformCertRenewTask(renewTask);
                }

                await _service.SaveAccount(account);
                return Json(new { Code = 1, Message = "ok" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 0, Message = ex.Message });
            }
        }


        [HttpPost]
        public async Task<ActionResult> Remove(string id)
        {
            try
            {

                var account = await _service.GetById(id);
                if (account == null)
                {
                    return Json(new { Code = 0, Message = "账号不存在" });
                }

                //判断商场权限
                if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(account.MallId))
                {
                    throw new McPayMpException(ResponseCode.NotHasAuthorization);
                }
                await _service.Remove(id);
                return Json(new { Code = 1, Message = "ok" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 0, Message = ex.Message });
            }
        }

        public async Task<ActionResult> CompareVersion(string id, int version)
        {
            var currentId = $"{id}_{version}";
            var lastId = $"{id}_{version - 1}";
            var currentVersion = await _versionService.GetById(currentId);
            var lastVersion = await _versionService.GetById(lastId);
            ViewBag.CurrentVersion = currentVersion;
            ViewBag.LastVersion = lastVersion;
            return View();
        }
        [HttpGet]
        public ActionResult AuthorizeState(string appid)
        {
            try
            {
                var request = new IsPayMpAuthorizedRequest
                {
                    AppID = appid
                };
                var res = Mc.OPService.Client.APIClient.GetInstance.IsPayMpAuthorized(request);
                return Json(ResponseModelHelper.TransformOPServiceResponseToOldResponse(res));
            }
            catch (Exception ex)
            {
                return Json(new { Code = 0, Message = ex.Message });
            }
        }
        /// <summary>
        /// 获取支付宝小程序授权状态
        /// </summary>
        /// <param name="appid"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult> AliMinAuthorizeState(string appid)
        {
            bool isAuthorized = false;
            try
            {
                Mc.OPService.ContractModel.AccessTokenRequest request = new Mc.OPService.ContractModel.AccessTokenRequest()
                {
                    appID = appid,
                    PlatForm = Mc.OPService.Enum.PlatForm.Ali
                };

                var response = await Mc.OPService.Client.APIClient.GetInstance.GetMiniAccessTokenAsync(request);

                if (response.Code == Mc.OPService.Code.CodeEnum.Success && !string.IsNullOrEmpty(response.Data))
                {
                    isAuthorized = true;
                }

                return Json(new { Code = 1, IsAuthorized = isAuthorized, Message = "" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 0, IsAuthorized = false, Message = ex.Message });
            }
        }
        /// <summary>
        /// 获取支付宝小程序appId
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> GetAliMinAppIds(long mallId)
        {
            GetAliAppIdsResponse result = new GetAliAppIdsResponse()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new GetAliAppIdsModel()
                {
                    AppIds = new List<string>()
                }
            };
            if (mallId <= 0)
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.ParameterError.Description();
                return Json(result);
            }
            try
            {
                //传递支付业务，获取appids列表
                Mc.OPService.ContractModel.GetAppIdsRequest request = new Mc.OPService.ContractModel.GetAppIdsRequest()
                {
                    PlatForm = Mc.OPService.Enum.PlatForm.Ali,
                    AppType = OPService.Enum.AliAppBizType.Pay,
                    MallID = mallId
                };
                var response = await Mc.OPService.Client.APIClient.GetInstance.GetAppIdsAsync(request);

                if (response.Code == Mc.OPService.Code.CodeEnum.Success && response.Data != null && response.Data.Count > 0)
                {
                    result.Data.AppIds.AddRange(response.Data);
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { Code = 0, IsAuthorized = false, Message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult> ValidateAccountId(AccountType accountType, long mallId, int appid = 0)
        {
            try
            {
                var accountId = "";
                if (accountType == AccountType.Mall)
                    accountId = $"Mall_{mallId}";
                else if (accountType == AccountType.MallApp)
                    accountId = $"MallApp_{mallId}_{appid}";
                var ret = await _service.Exist(accountId);
                return Json(new { Code = 1, Exist = ret, AccountId = accountId });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 0, Message = ex.Message });
            }
        }

        public async Task<ActionResult> SpecialChannels(long mallId)
        {
            try
            {
                var channels = await GetSpecialChannels(mallId);
                return Json(new { Code = 1, Data = channels });
            }
            catch (Exception ex)
            {
                return Json(new { Code = -1, Message = ex.Message });
            }
        }

        async Task<List<int>> GetSpecialChannels(long mallId)
        {
            if (mallId > 0)
            {
                var special = await _channelService.GetGroups(mallId, 0);
                var gids = special.Select(a => a.ID);
                var channels = await _channelService.GetChannelByGids(gids);
                return channels.Select(a => a.EnumValue).ToList();
            }
            return new List<int>();
        }
        /// <summary>
        /// 获取路由参数
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetRouteParamerList(int appId)
        {
            GetRouteParamerListResponse response = new GetRouteParamerListResponse()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new GetRouteParamerListModel()
            };
            if (appId <= 0)
            {
                response.Code = (int)ResponseCode.PrivateKeyError;
                response.Message = ResponseCode.PrivateKeyError.Description();
                return Json(response);
            }
            try
            {
                var routeRule = await _routeService.GetByAppId(appId);
                if (routeRule != null && routeRule.Paramers != null && routeRule.Paramers.Count > 0)
                {
                    response.Data.RuleId = routeRule.ID;
                    response.Data.Paramers = new List<RouteParamer>();
                    response.Data.Paramers.AddRange(routeRule.Paramers.Select(a => new RouteParamer { Name = a.Key, DisplayName = a.Value, ParamValue = "" }));
                }
                return Json(response);
            }
            catch (Exception ex)
            {
                response.Code = (int)ResponseCode.Error;
                response.Message = ex.Message;
                return Json(response);
            }
        }



        #region 商户支付账号

        [CheckPermission(PayCenterPermissionList.ApplyMentEdit)]
        // GET: PayAccount
        public async Task<ActionResult> ShopList()
        {
            if (Identity.CMSUser.IdentityType == CMSUserType.InnerUser)
                ViewBag.MallList = _mallService.GetAll();
            else
                ViewBag.MallList = _mallService.GetMallListByIDList(Identity.CMSUser.MallIDList);
            ViewBag.AccountTypeDic = await AccountTypeDic();

            ViewBag.InvoiceCenterDomain = System.Configuration.ConfigurationManager.AppSettings["InvoiceCenterDomain"];
            return View();
        }
        /// <summary>
        /// 分页查询数据
        /// </summary>
        /// <param name="model"></param>
        /// <param name="jsFunc">方法</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据多少</param>
        /// <returns></returns>
        public async Task<ActionResult> ShopListView(ShopPayAccountSearchModel model, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tupleItem = await _service.GetShopPayAccountPage(model.MallId, model.ShopName, model.AccountType, model.OrgType, model.ApplyMentStatus, model.MchId, model.ShopId, model.ApplyChannel,
                model.PayBusinessStatus, model.ShopStatus, pageIndex, pageSize);
            var list = tupleItem.Item1;
            if (list.Count > 0)
            {
                //查询
                var accountIds = list.Select(x => x.ID).ToList();
                ViewBag.orderlist = await _service.GetOrderByShopAccountIds(accountIds);
            }
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }


        #region 电商收付通进件

        /// <summary>
        /// 编辑商户
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActionResult> ShopEdit(int type, long mid = 0, long accountId = 0)
        {
            if (type <= 0 || (type == 1 && accountId <= 0) || (mid <= 0 && accountId <= 0))
            {
                //throw new Exception("参数有误");
                throw new McPayMpException(ResponseCode.ParameterError);
            }

            if (type == (int)MerchantAccountType.Mall && !CheckLoginUtil.IsHasPermission(PayCenterPermissionList.AddApplyMallAccount))
            {
                throw new McPayMpException(ResponseCode.NotHasAuthorization);
            }
            else if (type == (int)MerchantAccountType.MallcooPlatform && !CheckLoginUtil.IsHasPermission(PayCenterPermissionList.AddApplyMallcooPlatformAccount))
            {
                throw new McPayMpException(ResponseCode.NotHasAuthorization);
            }

            ShopAccount account = new ShopAccount();
            ShopApplyMentsInfo applyMentInfo = new ShopApplyMentsInfo();

            Mc.Mall.GeneralEntity.Mall mallInfo = new Mall.GeneralEntity.Mall();
            //已创建支付账号
            if (accountId > 0)
            {
                account = await _service.QueryShopAccountById(accountId);
                if (account != null && account.ID > 0)
                {
                    if (account.ShopStatus != Enum.ShopPayAccount.ShopState.Normal)
                    {
                        //throw new Exception("商户支付账号异常");
                        throw new McPayMpException(ResponseCode.ShopPayAccountIsError);
                    }

                    applyMentInfo = await _service.GetInfoByShopAccountId(account.ID);
                    if ((int)account.AccountType != type)
                    {
                        //throw new Exception("账号类型错误");
                        throw new McPayMpException(ResponseCode.ShopPayAccountTypeIsError);
                    }
                    //商场类型，同一个商场账号只能进件一种微信渠道
                    if (type == 2)
                    {
                        //获取进件记录
                        var shopRecordList = await _shopPayAccountService.GetApplyRecordByAccountId(accountId);
                        if (shopRecordList != null && shopRecordList.Any(p => p.ApplyChannel == ApplyChannelType.WxBusinessCirclePay))
                        {
                            //同一个账号只能进件一种微信渠道
                            throw new McPayMpException(ResponseCode.SameAccountOnlyAllowApplyOneChannel);
                        }
                    }
                }
                else
                {
                    //商户支付账号不存在
                    throw new McPayMpException(ResponseCode.ShopPayAccountIsNotExist);
                }
                ViewBag.AccountId = accountId;

                #region 账号验证

                PlatformAccount platformAccount = new PlatformAccount();

                #region 电商平台账号验证
                //电商平台账号验证
                if (type == 3)
                {
                    if (account.PlatformAccountID <= 0)
                    {
                        //猫酷平台账号未绑定电商平台账号
                        throw new McPayMpException(ResponseCode.PlatformAccountIsNotBindShopPayAccount);
                    }
                    platformAccount = await _platformService.GetById(account.PlatformAccountID);
                    ViewBag.CurrenMallId = mid;
                }
                else
                {
                    if (mid <= 0)
                    {
                        //throw new Exception("参数有误");
                        throw new McPayMpException(ResponseCode.ParameterError);
                    }
                    mallInfo = _mallService.GetMallByID(mid);
                    if (mallInfo == null || mallInfo.ID <= 0)
                    {
                        //商场不存在
                        throw new McPayMpException(ResponseCode.MallIdError);
                    }
                    platformAccount = await _platformService.GetPlatformAccountByMallIdAndType(mid, ApplyCategories.WxBusiness);
                    ViewBag.CurrenMallId = account.MallId;
                }
                //验证
                if (platformAccount == null || platformAccount.ID <= 0 || platformAccount.Status != Enum.PlatformAccount.AccountState.Enabled
                    || (platformAccount.BusinessType.HasValue && platformAccount.BusinessType != ApplyCategories.WxBusiness))
                {
                    //支付账号绑定电商平台账号失败
                    throw new McPayMpException(ResponseCode.PlatformAccountBindIsError);
                }
                #endregion

                //证书验证
                try
                {
                    //验证证书合法性
                    X509Certificate2 x509 = X509Certificate2Store.GetX509Certificate2(platformAccount.Certificate, platformAccount.CertificatePwd);
                    if (x509 == null || x509.PrivateKey == null)
                    {
                        //throw new Exception("电商平台账号商户证书不合法");
                        throw new McPayMpException(ResponseCode.MerchantCertIsIllegal);
                    }
                }
                catch
                {
                    //throw new Exception("证书和证书密码不匹配");
                    throw new McPayMpException(ResponseCode.CertificateAndPasswordIsNotMatch);
                }

                #endregion

                if (applyMentInfo != null && applyMentInfo.ID > 0)
                {
                    ViewBag.LinkUrl = applyMentInfo.StoreUrl;
                    ViewBag.MerchantName = applyMentInfo.StoreName;
                    int accountTypeNum = (int)applyMentInfo.AccountType;
                    ViewBag.AccountType = accountTypeNum.ToString();
                    ViewBag.AccountDesc = applyMentInfo.AccountType.Description();
                }
                else
                {
                    if (type == 1)
                    {
                        ViewBag.MerchantName = account.ShopName;
                        ViewBag.AccountDesc = "商户";
                        ViewBag.LinkUrl = WebConfig.Site_CClient + "shopping/" + account.MallId + "/product/list?shopID=" + account.ShopID;
                        ViewBag.AccountType = "1";
                    }
                    if (type == 2)
                    {
                        ViewBag.MerchantName = mallInfo.Name;
                        ViewBag.AccountDesc = "商场";
                        ViewBag.LinkUrl = WebConfig.Site_CClient + "home/" + mid;
                        ViewBag.AccountType = "2";
                    }
                    else if (type == 3)
                    {
                        ViewBag.MerchantName = "猫酷平台";
                        ViewBag.AccountDesc = "猫酷平台";
                        ViewBag.LinkUrl = WebConfig.Site_CClient + "shopping/" + mid + "/product/list";
                        ViewBag.AccountType = "3";
                    }
                }
                //进件工单
                var applyMentOrder = await _service.GetShopApplyMentOrderByShopAccountId(accountId);
                ViewBag.ApplyMentOrder = applyMentOrder;
            }
            else
            {
                if (mid <= 0 || type == 1)
                {
                    //参数有误
                    throw new McPayMpException(ResponseCode.ParameterError);
                }
                ViewBag.CurrenMallId = mid;
                var mall = _mallService.GetMallByID(mid);
                if (mall == null || mall.ID <= 0)
                {
                    //商场不存在
                    throw new McPayMpException(ResponseCode.MallIdError);
                }

                var platformAccount = await _platformService.GetPlatformAccountByMallIdAndType(mid, ApplyCategories.WxBusiness);
                if (platformAccount == null || platformAccount.ID <= 0 || platformAccount.Status != Enum.PlatformAccount.AccountState.Enabled
                    || (platformAccount.BusinessType.HasValue && platformAccount.BusinessType != ApplyCategories.WxBusiness))
                {
                    //当前商场绑定电商平台账号失败
                    throw new McPayMpException(ResponseCode.MallIsNotBind);
                }
                try
                {
                    //验证证书合法性
                    X509Certificate2 x509 = X509Certificate2Store.GetX509Certificate2(platformAccount.Certificate, platformAccount.CertificatePwd);
                    if (x509 == null || x509.PrivateKey == null)
                    {
                        //电商平台账号商户证书不合法
                        throw new McPayMpException(ResponseCode.MerchantCertIsIllegal);
                    }
                }
                catch
                {
                    //证书和证书密码不匹配
                    throw new McPayMpException(ResponseCode.CertificateAndPasswordIsNotMatch);
                }

                if (type == 2)
                {
                    ViewBag.MerchantName = mall.Name;
                    ViewBag.AccountDesc = "商场";
                    ViewBag.LinkUrl = WebConfig.Site_CClient + "home/" + mid;
                    ViewBag.AccountType = "2";
                }
                else if (type == 3)
                {
                    ViewBag.MerchantName = "猫酷平台";
                    ViewBag.AccountDesc = "猫酷平台";
                    ViewBag.LinkUrl = WebConfig.Site_CClient + "shopping/" + mid + "/product/list";
                    ViewBag.AccountType = "3";
                }
                ViewBag.AccountId = 0;
            }

            ViewBag.ApplyMentInfo = applyMentInfo;
            ViewBag.ShopAccount = account;

            if (type != 3)
            {
                List<int> allowOrgTypeIds = new List<int>();
                //获取商场支付渠道配置
                var wxPayNewMallConfig = await _shopPayAccountService.GetEnabledConfigByMallIdAndCategories(mid, ApplyCategories.WxBusiness);


                if (wxPayNewMallConfig != null && wxPayNewMallConfig.Extend != null)
                {
                    WxPayNewBaseExt wxPayNewExt = BsonSerializer.Deserialize<WxPayNewBaseExt>(wxPayNewMallConfig.Extend);

                    //已选中的应用
                    if (wxPayNewExt != null && wxPayNewExt.OrgIds != null && wxPayNewExt.OrgIds.Count > 0)
                    {
                        allowOrgTypeIds = wxPayNewExt.OrgIds;
                    }
                }
                var orgInfoList = GetOrgInfoList(allowOrgTypeIds, false);
                ViewBag.ApplyOrgTypeInfoList = orgInfoList;
            }
            else
            {
                ViewBag.ApplyOrgTypeInfoList = null;
            }
            return View();
        }

        [CheckPermission(PayCenterPermissionList.ApplyMentEdit)]
        [HttpPost]
        public async Task<JsonResult> DoEditShop(string formData, int initVersion, bool isSubmit)
        {
            var flag = true;
            string errMsg = "保存成功";
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    formData = HttpUtility.UrlDecode(formData);
                    var applyMentsInfo = JsonConvert.DeserializeObject<ShopApplyMentsInfo>(formData);
                    Dictionary<long, string> dic = null;
                    //进件验证
                    if (applyMentsInfo.ID > 0)
                    {
                        var primaryInfo = await _service.GetShopApplyMentInfo(applyMentsInfo.ID);
                        if (primaryInfo == null)
                        {
                            //该进件信息不存在
                            throw new McPayMpException(ResponseCode.ApplyMentInfoNotFound);
                        }
                        if (primaryInfo.Version != initVersion)
                        {
                            //该进件信息已变更，请刷新页面
                            throw new McPayMpException(ResponseCode.ApplyMentInfoIsChangedPleaseRefresh);
                        }
                    }
                    else
                    {
                        if (applyMentsInfo.AccountId > 0)
                        {
                            var primaryInfo = await _service.GetInfoByShopAccountId(applyMentsInfo.AccountId);
                            if (primaryInfo != null)
                            {
                                //该进件信息已变更，请刷新页面
                                throw new McPayMpException(ResponseCode.ApplyMentInfoIsChangedPleaseRefresh);
                            }
                        }
                    }

                    if (applyMentsInfo.AccountType == MerchantAccountType.Mall && !CheckLoginUtil.IsHasPermission(PayCenterPermissionList.AddApplyMallAccount))
                    {
                        throw new McPayMpException(ResponseCode.NotHasAuthorization);
                    }
                    else if (applyMentsInfo.AccountType == MerchantAccountType.MallcooPlatform && !CheckLoginUtil.IsHasPermission(PayCenterPermissionList.AddApplyMallcooPlatformAccount))
                    {
                        throw new McPayMpException(ResponseCode.NotHasAuthorization);
                    }

                    var platformAccount = new PlatformAccount();
                    //绑定验证
                    if (applyMentsInfo.AccountId > 0)
                    {
                        if (applyMentsInfo.AccountType == MerchantAccountType.MallcooPlatform)
                        {
                            var shopAccount = await _service.QueryShopAccountById(applyMentsInfo.AccountId);

                            if (shopAccount == null || shopAccount.ShopStatus != Enum.ShopPayAccount.ShopState.Normal)
                            {
                                return Json(new
                                {
                                    success = !flag,
                                    err = "支付账号不存在"
                                });
                            }
                            else
                            {
                                if (shopAccount.PlatformAccountID <= 0)
                                {
                                    return Json(new
                                    {
                                        success = !flag,
                                        err = "猫酷平台账号没有绑定电商平台账号"
                                    });
                                }
                                else
                                {
                                    platformAccount = await _platformService.GetById(shopAccount.PlatformAccountID);
                                    if (platformAccount == null || platformAccount.ID <= 0 || platformAccount.Status != Enum.PlatformAccount.AccountState.Enabled ||
                                        (platformAccount.BusinessType.HasValue && platformAccount.BusinessType != ApplyCategories.WxBusiness))
                                    {
                                        return Json(new
                                        {
                                            success = !flag,
                                            err = "猫酷平台账号没有绑定电商平台账号"
                                        });
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        platformAccount = await _platformService.GetPlatformAccountByMallIdAndType(applyMentsInfo.MallId, ApplyCategories.WxBusiness);

                        if (platformAccount == null || platformAccount.ID <= 0 || platformAccount.Status != Enum.PlatformAccount.AccountState.Enabled
                            || (platformAccount.BusinessType.HasValue && platformAccount.BusinessType != ApplyCategories.WxBusiness))
                        {
                            return Json(new
                            {
                                success = !flag,
                                err = "本商场没有绑定电商平台账号"
                            });
                        }
                    }

                    //更新商户支付账号
                    ShopAccount account;
                    ShopApplyMentOrder applyMentOrder;
                    if (applyMentsInfo.AccountId <= 0)
                    {
                        account = new ShopAccount
                        {
                            ShopID = applyMentsInfo.ShopId,
                            AccountType = applyMentsInfo.AccountType,
                            CreateTime = DateTime.Now,
                            UpdateTime = DateTime.Now,
                            Updator = Identity.CMSUser.Updator,
                            UpdatorId = Identity.CMSUser.CreatorID,
                            Version = 0,
                            ShopName = applyMentsInfo.StoreName,
                            MallId = applyMentsInfo.AccountType == MerchantAccountType.MallcooPlatform ? 0 : applyMentsInfo.MallId,
                            PlatformAccountID = applyMentsInfo.AccountType == MerchantAccountType.MallcooPlatform ? platformAccount.ID : 0,
                            ShopStatus = Enum.ShopPayAccount.ShopState.Normal
                        };

                        if (applyMentsInfo.AccountType != MerchantAccountType.MallcooPlatform)
                        {
                            var mallInfo = _mallService.GetMallByID(applyMentsInfo.MallId);
                            account.MallName = mallInfo != null ? mallInfo.Name : "";
                        }
                        await _service.InsertShopAccount(account);

                        if (account.ID > 0 && isSubmit)
                        {
                            //创建进件记录
                            ShopApplyRecord record = new ShopApplyRecord
                            {
                                MallId = account.MallId,
                                ShopAccountId = account.ID,
                                ShopId = applyMentsInfo.ShopId,
                                ApplyMentStatus = ApplyMentStatus.Applying,
                                ShopShortName = applyMentsInfo.ShopShortName,
                                OrganizationType = (int)applyMentsInfo.OrganizationType,
                                ApplyChannel = ApplyChannelType.WxPayNew,

                                Name = account.ShopName,
                                AccountType = account.AccountType,
                                ChannelMerchantNum = "",
                                ChannelShopNum = "",
                                ChannelSettleNum = "",
                                ChannelMchId = "",

                                UpdateTime = DateTime.Now,
                                UpdatorId = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name,
                                ID = $"{account.ID}_{(int)ApplyChannelType.WxPayNew}"
                            };
                            await _shopPayAccountService.UpdateChannelApplyRecord(record);
                        }
                    }
                    else
                    {
                        account = await _service.QueryShopAccountById(applyMentsInfo.AccountId);
                        applyMentOrder = await _service.GetShopApplyMentOrderByShopAccountId(account.ID);
                        if (applyMentOrder == null || applyMentOrder.WxMerchantState == MerchantState.Frozen || applyMentOrder.WxMerchantState == MerchantState.Rejected ||
                            applyMentOrder.WxMerchantState == MerchantState.Canceled)
                        {
                            //保存商户信息
                            account.ShopName = applyMentsInfo.StoreName;
                            account.PlatformAccountID = platformAccount.ID;
                            await _shopPayAccountService.SaveShopAccount(account);
                            //创建进件记录
                            ShopApplyRecord record = new ShopApplyRecord
                            {
                                MallId = account.MallId,
                                ShopAccountId = account.ID,
                                ShopId = applyMentsInfo.ShopId,
                                ApplyMentStatus = isSubmit ? ApplyMentStatus.Applying : ApplyMentStatus.WaitApply,
                                ShopShortName = applyMentsInfo.ShopShortName,
                                OrganizationType = (int)applyMentsInfo.OrganizationType,
                                ApplyChannel = ApplyChannelType.WxPayNew,

                                Name = account.ShopName,
                                AccountType = account.AccountType,
                                ChannelMerchantNum = "",
                                ChannelShopNum = "",
                                ChannelSettleNum = "",
                                ChannelMchId = "",

                                UpdateTime = DateTime.Now,
                                UpdatorId = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name,
                                ID = $"{account.ID}_{(int)ApplyChannelType.WxPayNew}"
                            };
                            await _shopPayAccountService.UpdateChannelApplyRecord(record);
                        }
                    }
                    if (applyMentsInfo.ID > 0)//编辑
                    {

                        applyMentsInfo.UpdatorId = Identity.CMSUser.ID;
                        applyMentsInfo.Updator = Identity.CMSUser.Name;//创建人
                        applyMentsInfo.UpdateTime = DateTime.Now;
                        applyMentsInfo.ApplyMentChannel = ApplyMentChannel.WeiXin;

                        applyMentOrder = await _service.GetShopApplyMentOrderByShopAccountId(account.ID);
                        if (applyMentOrder != null)
                        {
                            if (applyMentOrder.WxMerchantState == MerchantState.Finish)
                            {
                                if (isSubmit)
                                {
                                    var res = await Mc.PayCenter.Client.PayService.Instance.ModifySettlementInfoAsync(new Protocol.ModifySettleMentRequest
                                    {
                                        ShopAccountId = applyMentOrder.ShopAccountId,
                                        MallId = account.MallId,
                                        AccountType = applyMentOrder.AccountType,
                                        account_bank = applyMentsInfo.AccountBank,
                                        account_number = applyMentsInfo.AccountNumber,
                                        account_type = applyMentsInfo.BankAccountType,
                                        bank_address_code = applyMentsInfo.BankAddressCode,
                                        BankInfoType = applyMentsInfo.BankInfoType,
                                        sub_mchid = applyMentOrder.MchId,
                                        bank_branch_id = applyMentsInfo.BankBranchId,
                                        bank_name = applyMentsInfo.BankName
                                    });
                                    if (res != null && res.Data != null && res.Data.IsModifySuccess)
                                    {
                                        var updateResult = await _service.UpdateSettleMentInfo(applyMentsInfo);
                                        return Json(new { success = flag, err = "修改结算信息成功" });
                                    }
                                    else
                                    {
                                        return Json(new { success = flag, err = res.Message });
                                    }
                                }
                                else
                                {
                                    var updateResult = await _service.UpdateSettleMentInfo(applyMentsInfo);
                                    return Json(new { success = flag, err = "结算信息保存草稿成功" });
                                }
                            }
                            else
                            {
                                if (applyMentOrder.WxMerchantState != MerchantState.Frozen && applyMentOrder.WxMerchantState != MerchantState.Rejected &&
                                    applyMentOrder.WxMerchantState != MerchantState.Canceled)
                                    return Json(new { success = flag, err = "进件申请中，不能编辑，请去进件工单查询进度" });
                            }
                        }
                        //跟新进件信息
                        dic = await _service.UpdateShopApplyMent(applyMentsInfo);
                    }
                    else//新增
                    {
                        applyMentsInfo.CreateUserId = Identity.CMSUser.ID;//创建人id
                        applyMentsInfo.Creator = Identity.CMSUser.Name;//创建人
                        applyMentsInfo.ApplyMentChannel = ApplyMentChannel.WeiXin;
                        applyMentsInfo.AccountId = account.ID;
                        applyMentsInfo.CreateTime = DateTime.Now;
                        if (!isSubmit)
                        {
                            applyMentsInfo.WxMerchantState = MerchantState.None;
                        }
                        else
                        {
                            applyMentsInfo.WxMerchantState = MerchantState.Checking;
                        }
                        dic = await _service.InsertShopApplyMent(applyMentsInfo);
                    }

                    if (isSubmit && applyMentsInfo.ID > 0)
                    {
                        CreateApplyMentOrderTask applyTask = new CreateApplyMentOrderTask
                        {
                            Interval = 10,
                            NextExeTime = DateTime.Now.AddSeconds(5),
                            ApplyMentId = applyMentsInfo.ID,
                            ApplyUserId = Identity.CMSUser.ID,
                            ApplyUserName = Identity.CMSUser.Name,
                            ShopId = applyMentsInfo.ShopId,
                            Channel = ApplyMentChannel.WeiXin,
                            ShopAccountId = applyMentsInfo.AccountId
                        };
                        await _applyMentOrderTaskService.InsertTask(applyTask);
                        errMsg = "申请已提交，请稍后去进件工单查询进件进度";
                    }
                    var failResAdd = dic.Where(x => x.Value != "").ToDictionary(k => k.Key, v => v.Value);
                    if (failResAdd.Count > 0)
                    {
                        string err = "";
                        flag = false;
                        foreach (var t in failResAdd)
                        {
                            err += string.Format("保存进件信息失败({0})失败：{1}；<br/>", t.Key, t.Value);
                        }
                        return Json(new
                        {
                            success = flag,//!flag,
                            err = err, //"该团购已被禁用<br/>" + err
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = !flag,
                    err = ex.Message
                });
            }
            return Json(new { success = flag, err = errMsg });
        }



        /// <summary>
        /// 获取微信多媒体Id
        /// </summary>
        /// <param name="imgUrl"></param>
        /// <param name="mallId"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> GetImgWxMediaId(string imgUrl, long mallId, long accountId)
        {
            if (!string.IsNullOrEmpty(imgUrl))
            {
                try
                {
                    var res = await Mc.PayCenter.Client.PayService.Instance.WxMediaUploadAsync(new Protocol.MediaUploadRequest
                    {

                        ImgUrl = imgUrl,
                        MallId = mallId,
                        ShopAccountId = accountId
                    });

                    if (res != null && res.Data != null && !string.IsNullOrEmpty(res.Data.MediaId))
                    {
                        return Json(new { Code = 1, MediaId = res.Data.MediaId, Message = "" });
                    }
                    else
                    {
                        return Json(new { Code = -1, MediaId = "", Message = res.Message });

                    }
                }
                catch (Exception ex)
                {
                    var tt = ex.Message;
                    return Json(new { Code = -1, MediaId = "", Message = ex.Message });
                }
            }
            else
            {
                return Json(new { Code = -1, MediaId = "", Message = "地址为空" });
            }
        }


        /// <summary>
        /// 进件工单
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PayCenterPermissionList.ApplyMentEdit)]
        public ActionResult ShopApplyMentOrders(long accountId = 0)
        {
            ViewBag.AccountId = accountId;
            return View();
        }

        /// <summary>
        /// 进件工单列表
        /// </summary>
        /// <param name="model"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PayCenterPermissionList.ApplyMentEdit)]
        public async Task<ActionResult> ShopApplyMentOrdersView(ShopApplyMentOrderSelectModel model, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (model.MallId <= 0)
            {
                //参数有误
                throw new McPayMpException(ResponseCode.ParameterError);
            }
            //判断商场权限
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(model.MallId))
            {
                throw new McPayMpException(ResponseCode.NotHasAuthorization);
            }
            var tupleItem = await _service.GetShopApplyMentOrderPage(model.MallId, model.ApplyMentOrderId, model.ShopName, model.ShopId, model.MchId, model.AccountType, model.WxMerchantState
                , model.OrgType, model.ApplyStartTime, model.ApplyEndTime, model.ApplyUserName, model.Channel, model.ShopAccountId, pageIndex, pageSize);
            var list = tupleItem.Item1;
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }

        #endregion

        /// <summary>
        /// 申请支付账号验证
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> CheckApplyPayAccount(ApplyMentOrderChannelSelectModel model)
        {
            CheckApplyPayAccountResponse response = new CheckApplyPayAccountResponse();
            response.Data = new List<CheckApplyPayAccountModel>();

            var dataModel = new List<CheckApplyPayAccountModel>();

            if (model.MallId <= 0)
            {
                response.Code = (int)ResponseCode.ParameterError;
                response.Message = ResponseCode.ParameterError.Description();
                return Json(response);
            }
            //获取电商平台账号
            var accounts = await _platformService.GetPlatformAccountsByMallId(model.MallId);
            //电商收付通
            var wxAccount = accounts.Where(p => p.BusinessType == ApplyCategories.WxBusiness || !p.BusinessType.HasValue).FirstOrDefault();
            CheckApplyPayAccountModel wxmodel = new CheckApplyPayAccountModel()
            {
                ApplyChannel = ApplyChannelType.WxPayNew,
                IsCanApply = false,
                ErrMsg = ""
            };
            if (wxAccount == null)
            {
                wxmodel.IsCanApply = false;
                wxmodel.ErrMsg = "所属商场暂未开通电商平台账号";
            }
            else
            {
                if (model.ShopAccountId > 0)
                {
                    var order = await _service.GetShopApplyMentOrderByShopAccountId(model.ShopAccountId);
                    if (order == null || (order.WxMerchantState == MerchantState.Frozen || order.WxMerchantState == MerchantState.Rejected || order.WxMerchantState == MerchantState.None))
                    {
                        wxmodel.IsCanApply = true;
                    }
                }
                else
                {
                    wxmodel.IsCanApply = true;
                }
            }
            dataModel.Add(wxmodel);
            //商圈收付通
            var wxCircleAccount = accounts.Where(p => p.BusinessType == ApplyCategories.WxBusinessCircle).FirstOrDefault();
            CheckApplyPayAccountModel wxCircleModel = new CheckApplyPayAccountModel()
            {
                ApplyChannel = ApplyChannelType.WxBusinessCirclePay,
                IsCanApply = false,
                ErrMsg = ""
            };

            if (wxCircleAccount == null)
            {
                wxCircleModel.IsCanApply = false;
                wxCircleModel.ErrMsg = "所属商场暂未开通电商平台账号";
            }
            else
            {
                if (model.ShopAccountId > 0)
                {
                    //获取商户账号
                    var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountById(model.ShopAccountId);
                    if (shopAccount == null)
                    {
                        response.Code = (int)ResponseCode.ShopPayAccountIsError;
                        response.Message = ResponseCode.ShopPayAccountIsError.Description();
                        return Json(response);
                    }
                    string circleRecordId = $"{shopAccount.ID}_{(int)ApplyChannelType.WxBusinessCirclePay}";
                    //获取渠道进件记录
                    var wxbCircleRecord = await _shopPayAccountService.GetApplyRecordById(circleRecordId);
                    //商场类型
                    if (shopAccount.AccountType == MerchantAccountType.Mall)
                    {
                        //UNDO查询商圈收付通进件工单
                        var order = await _service.GetShopApplyMentOrderByShopAccountId(model.ShopAccountId);
                        //允许进件状态
                        var allowApplyStateList = new MerchantState[] { MerchantState.Frozen, MerchantState.Rejected, MerchantState.None };

                        if ((order == null || allowApplyStateList.Contains(order.WxMerchantState)) && wxbCircleRecord == null)
                        {
                            wxCircleModel.IsCanApply = true;
                        }
                    }
                    else
                    {
                        if (wxbCircleRecord == null)
                        {
                            wxCircleModel.IsCanApply = true;
                        }
                    }
                }
                else
                {
                    wxCircleModel.IsCanApply = true;
                }
            }

            dataModel.Add(wxCircleModel);
            var shopAccountApply = await _service.GetByShopAccountIdAndChannel(model.ShopAccountId, ApplyChannelType.AllInSharing);
            CheckApplyPayAccountModel allInModel = new CheckApplyPayAccountModel()
            {
                ApplyChannel = ApplyChannelType.AllInSharing,
                IsCanApply = shopAccountApply == null,
                ErrMsg = ""
            };
            dataModel.Add(allInModel);
            response.Data = dataModel;
            return Json(response);
        }


        /// <summary>
        /// 转换微信的数据流
        /// </summary>
        /// <param name="qrUrl"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> QrCode(QrCodeRequest request)
        {
            var qrUrl = await _service.GetQRCodeUrl(request.OrderId);

            string foreColor = "#000000"; string backColor = "#FFFFFF";

            ErrorCorrectionLevel errorCorrectionLevel = ErrorCorrectionLevel.M;

            var responseStream = QrCodeUtil.CreateQrCodeImg(qrUrl, 215, 215, foreColor, backColor, errorCorrectionLevel);

            return File(responseStream, "image/jpeg");
        }

        /// <summary>
        /// 获取进件结果
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetApplyMentOrderResult(QrCodeRequest request)
        {
            GetApplyMentOrderResultResponse response = new GetApplyMentOrderResultResponse();
            response.Data = new GetApplyMentOrderResultModel();

            var model = new GetApplyMentOrderResultModel();
            var result = await _service.GetApplyMentOrderResult(request.OrderId);
            if (result != null)
            {
                if (result.ApplymentState == MerchantState.AccountNeedVerify && result.VerifyResult != null)
                {
                    var verifyResult = result.VerifyResult;
                    var order = await _service.GetShopApplyMentOrderByOrderId(result.ID);

                    if (order != null && order.ShopAccountId > 0)
                    {
                        var applyMentInfo = await _service.GetInfoByShopAccountId(order.ShopAccountId);

                        if (applyMentInfo.AccountBank == BankType.OtherBank)
                        {
                            if (applyMentInfo.BankInfoType == BankInfoType.BankBranchId)
                            {
                                model.PaymentAccountName = applyMentInfo.BankBranchId;
                            }
                            else
                            {
                                model.PaymentAccountName = applyMentInfo.BankName;
                            }
                        }
                        else
                        {
                            model.PaymentAccountName = applyMentInfo.AccountBank.Description();
                        }
                        model.PaymentAccount = Regex.Replace(applyMentInfo.AccountNumber, "(\\d{5})\\d+(\\d{4})", "$1****$2");
                    }

                    model.QrUrl = string.IsNullOrEmpty(result.VerifyResult.LegalValidationUrl) ? "" : result.VerifyResult.LegalValidationUrl;
                    long money = 0;
                    if (long.TryParse(verifyResult.PayAmount, out money) && money > 0)
                    {
                        model.PayAmount = Convert.ToDecimal(money * 0.01);
                    }
                    model.Remark = verifyResult.Remark;
                    model.AccountName = verifyResult.AccountName;
                    model.AccountNo = verifyResult.AccountNo;
                    model.City = verifyResult.City;
                    model.Deadline = verifyResult.Deadline;
                    model.DestinationAccountBank = verifyResult.DestinationAccountBank;
                    model.DestinationAccountName = verifyResult.DestinationAccountName;
                    model.DestinationAccountNumber = verifyResult.DestinationAccountNumber;
                    if (result.IsNeedEditVerify.HasValue && result.IsNeedEditVerify == false)
                    {
                        model.VerifyExpireTime = result.VerifyExpireTime == DateTime.MinValue ? "" : result.VerifyExpireTime.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    else
                    {
                        model.VerifyExpireTime = "";
                    }
                    response.Data = model;
                }
                else
                {
                    response.Code = -1;
                }
            }
            return Json(response);
        }


        /// <summary>
        /// 更新商户状态
        /// </summary>
        /// <param name="Channel"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.ApplyMentEdit)]
        public async Task<JsonResult> UpdateShopStateTask(ApplyMentChannel Channel)
        {
            if (Identity.CMSUser != null && Identity.CMSUser.ID > 0)
            {
                var minute = 10;
                var _minute = Convert.ToInt32(minute);

                var isExists = await executeShopStateTaskService.IsExists(Channel, minute);
                if (isExists)
                {
                    return Json(new { success = true, mess = _minute + "分钟内已更新过" });
                }
                else
                {
                    UpdateChannelShopStateTask executeTask = new UpdateChannelShopStateTask();
                    executeTask.ApplyMentChannel = ApplyMentChannel.WeiXin;
                    executeTask.Status = UpdateChannelShopStateTaskStatus.Queue;
                    await executeShopStateTaskService.InsertAsync(entity: executeTask);
                    return Json(new { success = true, mess = "更新商户状态申请已提交，请等待一段时间后刷新页面再查看" });
                }
            }
            else
            {
                return Json(new { success = false, mess = "查询条件错误" });
            }
        }




        #region 重置进件相关

        /// <summary>
        /// 获取支付账号进件信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetPayAccountChannelInfos(long shopAccountId)
        {
            GetPayAccountChannelResponse response = new GetPayAccountChannelResponse()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new List<GetPayAccountChannelModel>()
            };

            List<GetPayAccountChannelModel> channelAccountList = new List<GetPayAccountChannelModel>();
            try
            {
                if (shopAccountId <= 0)
                {
                    response.Code = (int)ResponseCode.InvalidParam;
                    response.Message = ResponseCode.InvalidParam.Description();
                    return Json(response);
                }

                var shopAccount = await _service.QueryShopAccountById(shopAccountId);
                if (shopAccount != null && shopAccount.ID > 0)
                {
                    if (shopAccount.ShopStatus != Enum.ShopPayAccount.ShopState.Normal)
                    {
                        //商户支付账号异常
                        response.Code = (int)ResponseCode.ShopPayAccountIsError;
                        response.Message = ResponseCode.ShopPayAccountIsError.Description();
                        return Json(response);
                    }
                }
                else
                {
                    response.Code = (int)ResponseCode.ShopPayAccountIsNotExist;
                    response.Message = ResponseCode.ShopPayAccountIsNotExist.Description();
                    return Json(response);
                }

                //进件记录
                var applyRecordList = await _shopPayAccountService.GetApplyRecordByAccountId(shopAccount.ID);

                #region 微信电商收付通


                string recordId = $"{shopAccount.ID}_{(int)ApplyChannelType.WxPayNew}";
                //获取渠道进件记录
                var wxPayNewRecord = applyRecordList.Where(p => p.ID == recordId).FirstOrDefault();
                GetPayAccountChannelModel wxModel;

                if (wxPayNewRecord != null)
                {
                    //微信进件工单
                    var applyMentOrder = await _service.GetShopApplyMentOrderByShopAccountId(shopAccount.ID);
                    if (applyMentOrder == null)
                    {
                        //进件工单不存在
                        response.Code = (int)ResponseCode.ApplyMentOrderNotFound;
                        response.Message = ResponseCode.ApplyMentOrderNotFound.Description();
                        return Json(response);
                    }
                    if (wxPayNewRecord.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
                    {

                        var result = await Mc.PayCenter.Client.PayService.Instance.FundBalanceQueryAsync(new Protocol.FundBalanceQueryRequest
                        {
                            ShopId = shopAccount.ShopID,
                            MallId = shopAccount.MallId,
                            MchId = shopAccount.ID,
                            Channel = (int)PayChannel.WxPayNew
                        });

                        if (result != null && result.Code == 1)
                        {
                            string configId = $"{shopAccount.ID}_{(int)PayChannel.WxPayNew}";
                            var wxChannelPayAccount = await _shopPayAccountService.GetChannelPayAccountConfigById(configId);

                            if (result.Data != null && result.Data.ChannelBalance != null && result.Data.ChannelBalance.Count > 0)
                            {
                                foreach (var item in result.Data.ChannelBalance.Where(it => it.Channel == (int)PayChannel.WxPayNew))
                                {
                                    wxModel = new GetPayAccountChannelModel();
                                    wxModel.ApplyMentStatus = wxPayNewRecord != null ? wxPayNewRecord.ApplyMentStatus : ApplyMentStatus.WaitApply;
                                    wxModel.MchId = wxChannelPayAccount?.MchNum ?? "";
                                    wxModel.Balance = item.AccountBalance;
                                    wxModel.Channel = (int)PayChannel.WxPayNew;
                                    wxModel.ChannelName = "微信电商收付通";
                                    wxModel.ApplyMentOrderId = applyMentOrder.ApplyMentOrderId;
                                    wxModel.Version = shopAccount.Version;
                                    channelAccountList.Add(wxModel);
                                }
                            }
                        }
                        else
                        {
                            response.Code = (int)ResponseCode.Error;
                            response.Message = "请求异常";
                            return Json(response);
                        }
                    }
                    else
                    {
                        wxModel = new GetPayAccountChannelModel();
                        wxModel.ApplyMentStatus = wxPayNewRecord != null ? wxPayNewRecord.ApplyMentStatus : ApplyMentStatus.WaitApply;
                        wxModel.MchId = "";
                        wxModel.Balance = 0;
                        wxModel.Channel = (int)PayChannel.WxPayNew;
                        wxModel.ChannelName = "微信电商收付通";
                        wxModel.ApplyMentOrderId = applyMentOrder.ApplyMentOrderId;
                        wxModel.Version = shopAccount.Version;
                        channelAccountList.Add(wxModel);
                    }
                }

                #endregion

                #region 京东聚合支付

                //京东进件工单
                var jdApplyMentOrder = await _shopApplyService.GetJdaOrderByAccountId(shopAccount.ID);
                if (jdApplyMentOrder != null)
                {
                    string jdRecordId = $"{shopAccount.ID}_{(int)ApplyChannelType.JdaWhiteBill}";
                    //获取支付账号
                    var jdApplyRecord = await _shopPayAccountService.GetApplyRecordById(recordId);

                    GetPayAccountChannelModel jdaModel;
                    if (jdApplyMentOrder.JdAMerchantState == MerchantState.PASS)
                    {
                        var result = await Mc.PayCenter.Client.PayService.Instance.FundBalanceQueryAsync(new Protocol.FundBalanceQueryRequest
                        {
                            ShopId = shopAccount.ShopID,
                            MallId = shopAccount.MallId,
                            MchId = shopAccount.ID,
                            Channel = (int)PayChannel.JdAggregate
                        });

                        if (result != null && result.Code == 1)
                        {
                            if (result.Data != null && result.Data.ChannelBalance != null && result.Data.ChannelBalance.Count > 0)
                            {
                                string configId = $"{shopAccount.ID}_{(int)PayChannel.JdaWhiteBill}";
                                var channelPayAccount = await _shopPayAccountService.GetChannelPayAccountConfigById(configId);

                                foreach (var item in result.Data.ChannelBalance.Where(it => it.Channel == (int)PayChannel.JdAggregate))
                                {

                                    jdaModel = new GetPayAccountChannelModel();
                                    jdaModel.ApplyMentStatus = jdApplyRecord != null ? jdApplyRecord.ApplyMentStatus : ApplyMentStatus.WaitApply;
                                    jdaModel.MchId = channelPayAccount?.CustomerNum ?? "";
                                    jdaModel.Balance = item.AccountBalance;
                                    jdaModel.Channel = (int)PayChannel.JdAggregate;
                                    jdaModel.ChannelName = "聚合支付渠道";
                                    jdaModel.ApplyMentOrderId = jdApplyMentOrder.ApplyMentOrderId;
                                    jdaModel.Version = shopAccount.Version;
                                    channelAccountList.Add(jdaModel);
                                }
                            }
                        }
                        else
                        {
                            response.Code = (int)ResponseCode.Error;
                            response.Message = "请求异常";
                            return Json(response);
                        }
                    }
                    else
                    {
                        jdaModel = new GetPayAccountChannelModel();
                        jdaModel.ApplyMentStatus = jdApplyRecord != null ? jdApplyRecord.ApplyMentStatus : ApplyMentStatus.WaitApply;
                        jdaModel.MchId = "";
                        jdaModel.Balance = 0;
                        jdaModel.Channel = (int)PayChannel.JdAggregate;
                        jdaModel.ApplyMentOrderId = jdApplyMentOrder.ApplyMentOrderId;
                        jdaModel.Version = shopAccount.Version;
                        jdaModel.ChannelName = "聚合支付渠道";
                        channelAccountList.Add(jdaModel);
                    }
                }

                #endregion

                #region 商圈收付通
                string circleRecordId = $"{shopAccount.ID}_{(int)ApplyChannelType.WxBusinessCirclePay}";
                //获取渠道进件记录
                var wxbCircleRecord = applyRecordList.Where(p => p.ID == circleRecordId).FirstOrDefault();
                GetPayAccountChannelModel wxbCircleModel;
                if (wxbCircleRecord != null)
                {
                    wxbCircleModel = new GetPayAccountChannelModel()
                    {
                        ApplyMentOrderId = ""
                    };

                    if (shopAccount.AccountType == MerchantAccountType.Mall)
                    {
                        //京东进件工单
                        var wxbCircleApplyMentOrder = await _shopApplyService.GetWXOrderByAccountIdAndCategories(shopAccount.ID, ApplyCategories.WxBusinessCircle);
                        if (wxbCircleApplyMentOrder != null)
                        {
                            wxbCircleModel.ApplyMentOrderId = wxbCircleApplyMentOrder.ApplyMentOrderId;
                        }
                    }

                    if (wxbCircleRecord.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
                    {
                        wxbCircleModel.ApplyMentStatus = wxbCircleRecord.ApplyMentStatus;
                        wxbCircleModel.MchId = wxbCircleRecord.ChannelMchId ?? "";
                        wxbCircleModel.Channel = (int)PayChannel.WxBusinessCirclePay;
                        wxbCircleModel.ChannelName = "微信商圈收付通";
                        wxbCircleModel.Version = shopAccount.Version;
                        channelAccountList.Add(wxbCircleModel);
                    }
                    else
                    {
                        wxbCircleModel.ApplyMentStatus = wxbCircleRecord != null ? wxbCircleRecord.ApplyMentStatus : ApplyMentStatus.WaitApply;
                        wxbCircleModel.MchId = "";
                        wxbCircleModel.Balance = 0;
                        wxbCircleModel.Channel = (int)PayChannel.WxBusinessCirclePay;
                        wxbCircleModel.ChannelName = "微信商圈收付通";
                        wxbCircleModel.Version = shopAccount.Version;
                        channelAccountList.Add(wxbCircleModel);
                    }
                }
                #endregion

                #region 通联支付
                string allInRecordId = $"{shopAccount.ID}_{(int)ApplyChannelType.AllInSharing}";
                //获取渠道进件记录
                var allInRecord = applyRecordList.Where(p => p.ID == allInRecordId).FirstOrDefault();
                GetPayAccountChannelModel allInModel;
                if (allInRecord != null)
                {
                    allInModel = new GetPayAccountChannelModel()
                    {
                        ApplyMentOrderId = ""
                    };
                    allInModel.ApplyMentStatus = allInRecord.ApplyMentStatus;
                    allInModel.MchId = allInRecord.ChannelMerchantNum ?? "";
                    allInModel.Channel = (int)PayChannel.AllInSharing;
                    allInModel.ChannelName = "通联支付";
                    allInModel.Version = shopAccount.Version;
                    channelAccountList.Add(allInModel);
                }
                #endregion
                response.Data = channelAccountList;

                return Json(response);
            }
            catch (Exception ex)
            {
                return Json(new GetPayAccountChannelResponse()
                {
                    Code = (int)ResponseCode.Error,
                    Message = ex.Message,
                    Data = new List<GetPayAccountChannelModel>()
                });
            }
        }

        /// <summary>
        /// 重置进件
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.ResetApplyMent)]
        public async Task<JsonResult> DoResetApplyMent(ResetApplyMentRequest request)
        {
            var flag = false;
            string message = "保存失败";

            var allowApplyChannels = new int[] { (int)PayChannel.JdAggregate, (int)PayChannel.WxPayNew, (int)PayChannel.WxBusinessCirclePay, (int)PayChannel.AllInSharing };

            if (request.AccountId <= 0 || !allowApplyChannels.Contains(request.Channel))
            {
                return Json(new { success = false, Message = "查询条件错误" });
            }
            try
            {
                //重置进件信息
                var result = await _service.DoRestApplyMentInfo(request.AccountId, request.Channel, request.Verison, Identity.CMSUser.Name, Identity.CMSUser.ID);

                flag = result.Item1;
                message = result.Item2;
                return Json(new
                {
                    success = flag,
                    Message = message
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, Message = ex.Message });
            }
        }

        #endregion

        /// <summary>
        /// 修改支付业务状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.PayBusinessStatusEdit)]
        public async Task<ActionResult> DoChangeBusinessStatus(long id, PayBusinessStatus status, int initVersion)
        {
            var flag = false;
            string message = "保存失败";
            try
            {
                var result = await _service.ChangeBusinessStatus(id, status, initVersion, Identity.CMSUser.Name, Identity.CMSUser.ID);

                flag = result.Item1;
                message = result.Item2;

                return Json(new
                {
                    success = flag,
                    err = message
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }


        /// <summary>
        /// 下载《业务办理授权函》模板
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PayCenterPermissionList.PayBusinessStatusEdit)]
        public FileResult DoUploadProjectFile(int fileType)
        {
            if (fileType == 1)
            {

                string fileName = "《业务办理授权函》模板.docx";//客户端保存的文件名
                string filePath = ServerPathUtil.GetContentRootPath(@"App_Data/业务办理授权函模板.docx");//路径
                // 读取文件的字节
                byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);

                // 返回文件的字节流作为一个文件下载的响应
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", fileName);
            }
            else
            {
                throw new McPayMpException(ResponseCode.ParameterError);
            }
        }



        #endregion

        #region 四方聚合进件
        /// <summary>
        /// 进件工单
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PayCenterPermissionList.ApplyMentEdit)]
        public ActionResult ShopJdaApplyMentOrders(long accountId = 0)
        {
            ViewBag.AccountId = accountId;
            return View();
        }

        /// <summary>
        /// 京东聚合进件工单列表
        /// </summary>
        /// <param name="model"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PayCenterPermissionList.ApplyMentEdit)]
        public async Task<ActionResult> ShopJdaApplyMentOrdersView(QueryJdaApplyMentOrderModel model, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (model.MallId <= 0)
            {
                //参数有误
                throw new McPayMpException(ResponseCode.ParameterError);
            }
            //判断商场权限
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(model.MallId))
            {
                throw new McPayMpException(ResponseCode.NotHasAuthorization);
            }
            var tupleItem = await _service.GetJdaApplyMentOrderPage(model.MallId, model.ApplyMentOrderId, model.ShopName, model.CustomerNum, model.ShopNum, model.MerchantState
                , model.OrgType, model.ApplyStartTime, model.ApplyEndTime, model.ApplyUserName, model.Channel, model.ShopAccountId, pageIndex, pageSize);
            var list = tupleItem.Item1;
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }

        /// <summary>
        /// 添加更新渠道商户状态任务
        /// </summary>
        /// <param name="Channel"></param>
        /// <param name="MallID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.ApplyMentEdit)]
        public async Task<JsonResult> AddChannelMerchantStateRenewTask(int Channel, long MallID)
        {
            if (Identity.CMSUser != null && Identity.CMSUser.ID > 0)
            {
                var minute = 10;
                var _minute = Convert.ToInt32(minute);

                var isExists = await executeShopStateTaskService.IsExistMerchantStateRenewTask(Channel, minute);
                if (isExists)
                {
                    return Json(new { success = true, mess = _minute + "分钟内已更新过,请稍后再更新" });
                }
                else
                {
                    ChannelMerchantStateRenewTask executeTask = new ChannelMerchantStateRenewTask();
                    executeTask.Channel = (int)Channel;
                    executeTask.Status = ChannelMerchantRenewStatus.Queue;
                    executeTask.ApplyUserId = Identity.CMSUser.ID;
                    executeTask.ApplyUserName = Identity.CMSUser.Name;
                    executeTask.MallId = MallID;
                    await executeShopStateTaskService.InsertMerchantStateRenewTaskAsync(entity: executeTask);
                    return Json(new { success = true, mess = "更新商户状态申请已提交，请等待一段时间后刷新页面再查看" });
                }
            }
            else
            {
                return Json(new { success = false, mess = "查询条件错误" });
            }
        }

        /// <summary>
        /// 获取四方聚合商户号
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.ApplyMentEdit)]
        public async Task<JsonResult> GetHeLiMchNums(long id)
        {

            GetHeLiMchNumsResponse response = new GetHeLiMchNumsResponse();
            response.Data = new GetHeLiMchNumsModel();

            if (id <= 0)
            {
                response.Code = 0;
                response.Message = "参数有误";
                return Json(response);
            }

            var shopAccount = await _service.QueryShopAccountById(id);
            if (shopAccount == null || shopAccount.ShopStatus != Enum.ShopPayAccount.ShopState.Normal)
            {
                response.Code = 0;
                response.Message = "商户支付账号状态异常";
                return Json(response);
            }
            try
            {
                //获取配置列表
                var configlist = await _service.QueryConfigListById(id);
                if (configlist != null && configlist.Count > 0)
                {
                    var posConfig = configlist.Where(p => p.Channel == (int)PayChannel.JdaHeLiPosPay).FirstOrDefault();
                    if (posConfig != null)
                    {
                        response.Data.PosMchId = posConfig.MchNum;
                    }
                    var aliConfig = configlist.Where(p => p.Channel == (int)PayChannel.JdaAliPay).FirstOrDefault();
                    if (aliConfig != null)
                    {
                        response.Data.QrAliMchId = aliConfig.MchNum;
                    }
                    var wxConfig = configlist.Where(p => p.Channel == (int)PayChannel.JdaWxPay).FirstOrDefault();
                    if (wxConfig != null)
                    {
                        response.Data.QrWxMchId = wxConfig.MchNum;
                    }
                    var umsConfig = configlist.Where(p => p.Channel == (int)PayChannel.JdaUmsPay).FirstOrDefault();
                    if (umsConfig != null)
                    {
                        response.Data.QrUmsMchId = umsConfig.MchNum;
                    }
                }
            }
            catch (Exception ex)
            {
                response.Code = -1;
                response.Message = ex.Message;
                return Json(response);
            }
            return Json(response);
        }

        #endregion

        #region 商户基础配置相关



        /// <summary>
        /// 查询商户支付渠道基础配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.PayDepositEdit)]
        public async Task<JsonResult> GetShopChannelBaseConfig(long id)
        {
            QueryShopChannelBaseConfigResult response = new QueryShopChannelBaseConfigResult();
            response.Data = new ShopChannelBaseConfigModel();

            if (id <= 0)
            {
                response.Code = (int)ResponseCode.ParameterError;
                response.Message = ResponseCode.ParameterError.Description();
                return Json(response);
            }
            try
            {
                var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountById(id);

                if (shopAccount == null || shopAccount.ID <= 0)
                {
                    response.Code = (int)ResponseCode.ShopPayAccountIsError;
                    response.Message = ResponseCode.ShopPayAccountIsError.Description();
                    return Json(response);
                }
                if (shopAccount.AccountType != MerchantAccountType.Shop)
                {
                    response.Code = -1;
                    response.Message = "请选择商户账号类型设置。";
                    return Json(response);
                }

                response.Data.InitVersion = shopAccount.Version;

                //获取商户商场支付渠道配置
                var accountList = await _shopPayAccountService.GetConfigByMallId(shopAccount.MallId);
                if (accountList != null && accountList.Count > 0)
                {
                    #region 电商收付通配置
                    var wxPayNewConfig = accountList.Where(p => p.ApplyCategories == ApplyCategories.WxBusiness).FirstOrDefault();
                    if (wxPayNewConfig != null)
                    {
                        response.Data.WxBusinessEnabled = wxPayNewConfig.Enabled;

                        //获取商户账号配置,设置保证金
                        var shopDepositConfig = await _service.GetShopDepositInfo(id);
                        if (shopDepositConfig != null)
                        {
                            response.Data.DepositType = shopDepositConfig.ShopDepositType;
                            response.Data.DepositAmount = shopDepositConfig.ShopDepositAmount;

                        }
                        else
                        {
                            response.Data.DepositType = ShopDepositType.Mall;
                            response.Data.DepositAmount = 0;
                        }
                    }
                    #endregion

                    #region 商圈收付通配置
                    var wxbCircleConfig = accountList.Where(p => p.ApplyCategories == ApplyCategories.WxBusinessCircle).FirstOrDefault();
                    if (wxbCircleConfig != null)
                    {
                        response.Data.WxbCircleEnabled = wxbCircleConfig.Enabled;
                        response.Data.ChargeType = shopAccount.ChargeType.HasValue ? (ShopChargeType)shopAccount.ChargeType : ShopChargeType.Mall;
                        response.Data.CricleChargeRate = shopAccount.ShopChargeRate;
                    }
                    #endregion

                    //聚合支付配置
                    var jdAggregateConfig = accountList.Where(p => p.ApplyCategories == ApplyCategories.JdAggregate).FirstOrDefault();
                    if (jdAggregateConfig != null)
                    {
                        //获取白条进件记录
                        string recordId = $"{shopAccount.ID}_{(int)ApplyChannelType.JdaWhiteBill}";
                        var jdaApplyRecord = await _shopPayAccountService.GetApplyRecordById(recordId);
                        if (jdaApplyRecord != null && jdaApplyRecord.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
                        {
                            response.Data.JdaEnabled = jdAggregateConfig.Enabled;
                            //拼接Id
                            string relationId = $"{shopAccount.ID}_{(int)ApplyCategories.JdAggregate}";
                            var configRelation = await _shopPayAccountService.GetApplyConfigRelationsById(relationId);
                            if (configRelation != null && configRelation.ApplyConfigId > 0)
                            {
                                //获取进件账号配置表
                                var applyAccountConfig = await _shopPayAccountService.GetApplyAccountConfigById(configRelation.ApplyConfigId);
                                if (applyAccountConfig != null)
                                {
                                    //获取
                                    var jdaApplyAccountExt = BsonSerializer.Deserialize<JdaApplyAccountExtend>(applyAccountConfig.ApplyAccountExtend);
                                    //商户承担息费设置
                                    if (jdaApplyAccountExt != null)
                                    {
                                        response.Data.MerchantFee = jdaApplyAccountExt.MerchantFee.HasValue ? (bool)jdaApplyAccountExt.MerchantFee : false;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)ResponseCode.Error;
                response.Message = ex.Message;
            }
            return Json(response);
        }

        /// <summary>
        /// 更新商户基础配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.ShopChannelBaseConfigEdit)]
        public async Task<JsonResult> DoEditShopChannelBaseConfig(ShopChannelBaseConfigEditModel model)
        {
            Models.ResponseModelOld<bool> response = new Models.ResponseModelOld<bool>();
            response.Data = false;

            long shopAccountId = model.AccountId;

            if (shopAccountId <= 0)
            {
                response.Code = (int)ResponseCode.ParameterError;
                response.Message = ResponseCode.ParameterError.Description();
                return Json(response);
            }

            if (double.IsNaN(model.CricleChargeRate) || model.CricleChargeRate < 0)
            {
                return Json(new { success = false, Message = "全场交易手续费费率应为大于等于0的数字。" });
            }

            var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountById(shopAccountId);
            if (shopAccount == null)
            {
                response.Code = -1;
                response.Message = string.Format("商户账号ID[{0}]异常", shopAccountId);
                return Json(response);
            }

            if (shopAccount.Version != model.InitVersion)
            {
                response.Code = -1;
                response.Message = "该商户支付账号信息已变更，请刷新页面";
                return Json(response);
            }
            try
            {
                //获取商户商场支付渠道配置
                var accountList = await _shopPayAccountService.GetConfigByMallId(shopAccount.MallId);
                if (accountList != null && accountList.Count > 0)
                {
                    #region 电商收付通配置
                    var wxPayNewConfig = accountList.Where(p => p.ApplyCategories == ApplyCategories.WxBusiness).FirstOrDefault();
                    if (wxPayNewConfig != null && wxPayNewConfig.Enabled && model.DepositType != ShopDepositType.None)
                    {

                        //获取商户所有进件渠道配置关联信息，目前微信收付通和聚合支付，要把所有渠道的渠道商户配置的保证金都调整
                        var configRelationList = await _shopPayAccountService.GetApplyConfigRelationsByMchId(shopAccountId);

                        if (configRelationList != null && configRelationList.Count > 0)
                        {
                            foreach (var configRelation in configRelationList)
                            {
                                //获取进件账号配置表
                                var applyAccountConfig = await _shopPayAccountService.GetApplyAccountConfigById(configRelation.ApplyConfigId);
                                if (applyAccountConfig != null)
                                {
                                    applyAccountConfig.UpdateTime = DateTime.Now;
                                    applyAccountConfig.Updator = Identity.CMSUser.Name;
                                    applyAccountConfig.UpdatorId = Identity.CMSUser.ID;
                                    applyAccountConfig.ShopDepositAmount = model.DepositType == ShopDepositType.Mall ? 0 : model.DepositAmount;
                                    applyAccountConfig.ShopDepositType = model.DepositType;

                                    //修改商户保证金信息
                                    await _shopPayAccountService.EditShopDepositInfo(applyAccountConfig);
                                }
                            }
                        }
                    }
                    #endregion

                    #region 商圈收付通配置
                    var wxbCircleConfig = accountList.Where(p => p.ApplyCategories == ApplyCategories.WxBusinessCircle).FirstOrDefault();
                    if (wxbCircleConfig != null && wxbCircleConfig.Enabled && model.ChargeType != ShopChargeType.None)
                    {
                        //更改商户手续费
                        shopAccount.ChargeType = model.ChargeType;
                        shopAccount.ShopChargeRate = model.ChargeType == ShopChargeType.Mall ? 0 : model.CricleChargeRate;
                        shopAccount.UpdateTime = DateTime.Now;
                        shopAccount.Updator = Identity.CMSUser.Name;
                        shopAccount.UpdatorId = Identity.CMSUser.ID;
                        await _shopPayAccountService.ChangeChargeInfo(shopAccount);
                        //
                        string channelConfigId = $"{shopAccount.ID}_{(int)PayChannel.WxBusinessCirclePay}";

                        var channelConfig = await _shopPayAccountService.GetChannelPayAccountConfigById(channelConfigId);
                        if (channelConfig != null)
                        {
                            //获取
                            var WxbcChannelAccountExt = BsonSerializer.Deserialize<WxBusinessCirclePayExtend>(channelConfig.ChannelAccountExt);
                            //商户承担息费设置
                            //由顾客承担息费改为由商户承担息费
                            if (WxbcChannelAccountExt != null)
                            {
                                WxbcChannelAccountExt.ShopChargeRate = shopAccount.ShopChargeRate;
                                WxbcChannelAccountExt.ChargeType = (ShopChargeType)shopAccount.ChargeType;
                            }

                            channelConfig.UpdateTime = DateTime.Now;
                            channelConfig.Updator = Identity.CMSUser.Name;
                            channelConfig.UpdatorId = Identity.CMSUser.ID;
                            channelConfig.ChannelAccountExt = WxbcChannelAccountExt.ToBsonDocument();
                            await _shopPayAccountService.UpdateChannelPayAccountConfigExt(channelConfig);

                        }


                    }
                    #endregion


                    //聚合支付配置
                    var jdAggregateConfig = accountList.Where(p => p.ApplyCategories == ApplyCategories.JdAggregate).FirstOrDefault();
                    if (jdAggregateConfig != null && jdAggregateConfig.Enabled)
                    {
                        //获取白条进件记录
                        string recordId = $"{shopAccount.ID}_{(int)ApplyChannelType.JdaWhiteBill}";
                        var jdaApplyRecord = await _shopPayAccountService.GetApplyRecordById(recordId);
                        if (jdaApplyRecord != null && jdaApplyRecord.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
                        {
                            //拼接Id
                            string relationId = $"{shopAccount.ID}_{(int)ApplyCategories.JdAggregate}";
                            var configRelation = await _shopPayAccountService.GetApplyConfigRelationsById(relationId);
                            if (configRelation != null && configRelation.ApplyConfigId > 0)
                            {
                                //获取进件账号配置表
                                var applyAccountConfig = await _shopPayAccountService.GetApplyAccountConfigById(configRelation.ApplyConfigId);
                                if (applyAccountConfig != null)
                                {
                                    //获取
                                    var jdaApplyAccountExt = BsonSerializer.Deserialize<JdaApplyAccountExtend>(applyAccountConfig.ApplyAccountExtend);
                                    //商户承担息费设置
                                    //由顾客承担息费改为由商户承担息费
                                    if (jdaApplyAccountExt != null)
                                    {
                                        jdaApplyAccountExt.MerchantFee = model.MerchantFee;
                                    }

                                    applyAccountConfig.UpdateTime = DateTime.Now;
                                    applyAccountConfig.Updator = Identity.CMSUser.Name;
                                    applyAccountConfig.UpdatorId = Identity.CMSUser.ID;
                                    applyAccountConfig.ApplyAccountExtend = jdaApplyAccountExt.ToBsonDocument();
                                    //修改息费承担状态
                                    await _shopPayAccountService.UpdateApplyAccountConfig(applyAccountConfig);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)ResponseCode.Error;
                response.Message = ex.Message;
            }
            return Json(response);
        }

        #endregion


        #region 商场支付渠道管理


        /// <summary>
        /// 获取商场支付渠道配置
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.MallShopChannelConfigEdit)]
        public async Task<JsonResult> GetMallShopChannelConfig(long id)
        {

            QueryMallShopPayChannelConfigResult response = new QueryMallShopPayChannelConfigResult();
            response.Data = new MallShopPayChannelConfigModel();

            //获取平台型支付渠道组
            var applyPayChannelGroups = await _channelService.GetPlatformPayChannelGroup();
            //获取应用列表
            var appAccountList = await _appService.GetAll();

            //是否设置电商收付通进件默认
            bool isSetWxPayNewOrgDefault = false;

            //是否设置商圈收付通进件默认
            bool isSetWxbcOrgDefault = false;

            response.Data.WxPayNewConfig = new WxPayNewConfigModel()
            {
                Enabled = false,
                PlatformAppList = new List<PlatformAppInfo>(),
                AppIds = new List<int>(),
                ShopIds = new List<long>(),
                FundOverseaEnabled = false,
                OrgIds = new List<int>(),
                RefundPeriod = 0
            };
            response.Data.WxbCirclePayConfig = new WxbCirclePayConfigModel()
            {
                Enabled = false,
                PlatformBearFee = false,
                PaymentMchId = 0,
                ChargeMchId = 0,
                ChargeAccounts = new List<ShopPaymentAccountInfo>(),
                PaymentAccounts = new List<ShopPaymentAccountInfo>(),
                PlatformAppList = new List<PlatformAppInfo>(),
                AppIds = new List<int>(),
                OrgIds = new List<int>(),
            };

            response.Data.JdAggregateConfig = new JdAggregateConfigModel()
            {
                Enabled = false,
                PlatformAppList = new List<PlatformAppInfo>(),
                AppIds = new List<int>()
            };
            response.Data.AllInPayConfig = new AllInPayConfigModel()
            {
                Enabled = false,
                PlatformAppList = new List<PlatformAppInfo>(),
                PayAccountList = new List<PayAccountInfo>(),
                AppIds = new List<int>()
            };

            if (id <= 0)
            {
                response.Code = (int)ResponseCode.ParameterError;
                response.Message = ResponseCode.ParameterError.Description();
                return Json(response);
            }

            try
            {
                //获取微信商圈电商平台账号
                var wxbCirclePlatformAccount = await _platformService.GetPlatformAccountByMallIdAndType(id, ApplyCategories.WxBusinessCircle);

                //设置电商收付通保证金
                var depositConfig = await _service.GetDepositConfig(id);
                if (depositConfig != null && depositConfig.ID > 0)
                {
                    response.Data.WxPayNewConfig.DepositAmount = depositConfig.DepositAmount;
                }
                else
                {
                    response.Data.WxPayNewConfig.DepositAmount = !string.IsNullOrEmpty(depositAmount) ? Convert.ToDecimal(depositAmount) : 500;
                }
                //获取商场支付渠道配置
                var accountList = await _shopPayAccountService.GetConfigByMallId(id);
                if (accountList != null && accountList.Count > 0)
                {
                    #region 电商收付通配置
                    var wxPayNewConfig = accountList.Where(p => p.ApplyCategories == ApplyCategories.WxBusiness).FirstOrDefault();
                    if (wxPayNewConfig != null)
                    {
                        response.Data.WxPayNewConfig.Enabled = wxPayNewConfig.Enabled;
                        if (wxPayNewConfig.Extend != null)
                        {
                            WxPayNewBaseExt wxPayNewExt = BsonSerializer.Deserialize<WxPayNewBaseExt>(wxPayNewConfig.Extend);
                            //已选中的应用
                            if (wxPayNewExt != null)
                            {
                                if (wxPayNewExt.AppIds != null && wxPayNewExt.AppIds.Count > 0)
                                {
                                    response.Data.WxPayNewConfig.AppIds.AddRange(wxPayNewExt.AppIds);
                                }

                                if (wxPayNewExt.ShopIds != null && wxPayNewExt.ShopIds.Count > 0)
                                {
                                    response.Data.WxPayNewConfig.ShopIds.AddRange(wxPayNewExt.ShopIds);
                                }

                                //已选中的进件主体
                                if (wxPayNewExt.OrgIds != null && wxPayNewExt.OrgIds.Count > 0)
                                {
                                    response.Data.WxPayNewConfig.OrgIds.AddRange(wxPayNewExt.OrgIds);
                                }

                                response.Data.WxPayNewConfig.RefundPeriod = wxPayNewExt.RefundPeriod;
                                response.Data.WxPayNewConfig.FundOverseaEnabled = wxPayNewExt.FundOverSeaEnabled;
                            }
                        }
                        else
                        {
                            isSetWxbcOrgDefault = true;
                        }
                    }
                    else
                    {
                        isSetWxPayNewOrgDefault = true;
                    }

                    #endregion
                    #region 商圈收付通配置
                    var wxbCircleConfig = accountList.Where(p => p.ApplyCategories == ApplyCategories.WxBusinessCircle).FirstOrDefault();
                    if (wxbCircleConfig != null)
                    {
                        response.Data.WxbCirclePayConfig.Enabled = wxbCircleConfig.Enabled;
                        if (wxbCircleConfig.Extend != null)
                        {
                            WxbCirclePayBaseExt wxbCircleExt = BsonSerializer.Deserialize<WxbCirclePayBaseExt>(wxbCircleConfig.Extend);
                            if (wxbCircleExt != null)
                            {
                                response.Data.WxbCirclePayConfig.ChargeRate = wxbCircleExt.ChargeRate;
                                response.Data.WxbCirclePayConfig.PaymentMchId = wxbCircleExt.MchId;
                                response.Data.WxbCirclePayConfig.ChargeMchId = wxbCircleExt.ChargeMchId;
                                //已选中的应用
                                if (wxbCircleExt.AppIds != null && wxbCircleExt.AppIds.Count > 0)
                                {
                                    response.Data.WxbCirclePayConfig.AppIds.AddRange(wxbCircleExt.AppIds);
                                }

                                //开票相关
                                response.Data.WxbCirclePayConfig.InvoiceEnabled = wxbCircleExt.InvoiceEnabled;
                                response.Data.WxbCirclePayConfig.RefundPeriod = wxbCircleExt.RefundPeriod;

                                if (wxbCircleExt.InvoiceConfig != null)
                                {
                                    response.Data.WxbCirclePayConfig.GoodsCode = wxbCircleExt.InvoiceConfig.GoodsCode;
                                    response.Data.WxbCirclePayConfig.GoodsName = wxbCircleExt.InvoiceConfig?.GoodsName;
                                    response.Data.WxbCirclePayConfig.Unit = wxbCircleExt.InvoiceConfig.Unit;
                                    response.Data.WxbCirclePayConfig.Rate = wxbCircleExt.InvoiceConfig.Rate;
                                    response.Data.WxbCirclePayConfig.Specs = wxbCircleExt.InvoiceConfig.Specs;
                                }
                                //已选中的进件主体
                                if (wxbCircleExt != null && wxbCircleExt.OrgIds != null && wxbCircleExt.OrgIds.Count > 0)
                                {
                                    response.Data.WxbCirclePayConfig.OrgIds.AddRange(wxbCircleExt.OrgIds);
                                }
                            }
                        }
                        else
                        {
                            isSetWxbcOrgDefault = true;
                        }
                    }
                    else
                    {
                        isSetWxbcOrgDefault = true;
                    }

                    if (wxbCirclePlatformAccount != null && wxbCirclePlatformAccount.AccountExtend != null)
                    {
                        WxCirclePlatformExtend wxCirclePlatformExt = BsonSerializer.Deserialize<WxCirclePlatformExtend>(wxbCirclePlatformAccount.AccountExtend);
                        if (wxCirclePlatformExt != null)
                        {
                            response.Data.WxbCirclePayConfig.PlatformBearFee = wxCirclePlatformExt.PlatformBearFee;
                        }
                    }
                    #endregion

                    #region //聚合支付配置
                    var jdAggregateConfig = accountList.Where(p => p.ApplyCategories == ApplyCategories.JdAggregate).FirstOrDefault();
                    if (jdAggregateConfig != null)
                    {
                        response.Data.JdAggregateConfig.Enabled = jdAggregateConfig.Enabled;
                        if (jdAggregateConfig.Extend != null)
                        {
                            JdAggregatePayBaseExt jdAggregateExt = BsonSerializer.Deserialize<JdAggregatePayBaseExt>(jdAggregateConfig.Extend);
                            if (jdAggregateExt != null)
                            {
                                //已选中的应用
                                if (jdAggregateExt.AppIds != null && jdAggregateExt.AppIds.Count > 0)
                                {
                                    response.Data.JdAggregateConfig.AppIds.AddRange(jdAggregateExt.AppIds);
                                }
                            }
                        }
                    }
                    #endregion

                    #region 通联支付配置
                    var allInPayConfig = accountList.Where(p => p.ApplyCategories == ApplyCategories.AllInSharing).FirstOrDefault();
                    if (allInPayConfig != null)
                    {
                        response.Data.AllInPayConfig.Enabled = allInPayConfig.Enabled;
                        if (allInPayConfig.Extend != null)
                        {
                            AllInBaseExt allInExt = BsonSerializer.Deserialize<AllInBaseExt>(allInPayConfig.Extend);
                            if (allInExt != null)
                            {
                                response.Data.AllInPayConfig.MallAllInSettlementAccountNo = allInExt.MallAllInSettlementAccountNo;
                                response.Data.AllInPayConfig.PayAccountConfigId = allInExt.PayAccountConfigId;
                                response.Data.AllInPayConfig.RefundPeriod = allInExt.RefundPeriod;
                                response.Data.AllInPayConfig.ShortestSubsidyPeriod = allInExt.ShortestSubsidyPeriod;
                                response.Data.AllInPayConfig.ShortestSharingPeriod = allInExt.ShortestSharingPeriod;
                                response.Data.AllInPayConfig.ShortestCommissionPeriod = allInExt.ShortestCommissionPeriod;
                                response.Data.AllInPayConfig.SubsidyAccountNo = allInExt.SubsidyAccountNo;
                                response.Data.AllInPayConfig.ThirdOrgId = allInExt.ThirdOrgId;
                                response.Data.AllInPayConfig.ChargeRate = allInExt.ChargeRate;
                                //已选中的应用
                                if (allInExt.AppIds != null && allInExt.AppIds.Count > 0)
                                {
                                    response.Data.AllInPayConfig.AppIds.AddRange(allInExt.AppIds);
                                }

                            }
                        }
                    }
                    #endregion

                }
                else
                {
                    isSetWxPayNewOrgDefault = true;
                    isSetWxbcOrgDefault = true;
                }



                #region  添加支付渠道支持的业务
                //应用数据选项
                //添加支付渠道支持的业务
                response.Data.WxPayNewConfig.PlatformAppList = GetPlatformAppInfosByName("wxPayNew", appAccountList, applyPayChannelGroups, id);
                response.Data.WxbCirclePayConfig.PlatformAppList = GetPlatformAppInfosByName("wxBusinessCircle", appAccountList, applyPayChannelGroups, id);
                response.Data.JdAggregateConfig.PlatformAppList = GetPlatformAppInfosByName("JdAggregate", appAccountList, applyPayChannelGroups, id);
                response.Data.AllInPayConfig.PlatformAppList = GetPlatformAppInfosByName("AllInSharing", appAccountList, applyPayChannelGroups, id);
                response.Data.AllInPayConfig.PayAccountList = await GetAllInPayAccountList(id);
                #endregion

                //添加支付渠道支持得进件类型
                response.Data.WxPayNewConfig.OrgInfoList = GetOrgInfoList(response.Data.WxPayNewConfig.OrgIds, isSetWxPayNewOrgDefault);

                //添加支付渠道支持得进件类型
                response.Data.WxbCirclePayConfig.OrgInfoList = GetOrgInfoList(response.Data.WxbCirclePayConfig.OrgIds, isSetWxbcOrgDefault);

                //商圈统一收款商户号
                string unifiedPaymentAccount = "";
                var shopPaymentAccounts = await _shopPayAccountService.GetRecordByChannelAndType(ApplyChannelType.WxBusinessCirclePay, MerchantAccountType.Mall, id);
                foreach (var itemAccount in shopPaymentAccounts)
                {
                    if (itemAccount.ShopAccountId > 0 && !string.IsNullOrEmpty(itemAccount.ChannelMchId))
                    {
                        if (itemAccount.ShopAccountId == response.Data.WxbCirclePayConfig.PaymentMchId)
                        {
                            unifiedPaymentAccount = itemAccount.ChannelMchId;
                        }

                        response.Data.WxbCirclePayConfig.PaymentAccounts.Add(new ShopPaymentAccountInfo
                        {
                            MchId = itemAccount.ShopAccountId,
                            MchNo = itemAccount.ChannelMchId
                        });
                    }
                }

                //商圈手续费收款商户号
                var shopChargeAccounts = await _shopPayAccountService.GetRecordByChannelAndType(ApplyChannelType.WxBusinessCirclePay, MerchantAccountType.MallcooPlatform, 0);

                if (shopChargeAccounts != null && shopChargeAccounts.Count > 0)
                {
                    var chargeShopAccountList = await _shopPayAccountService.GetShopAccountByIds(shopChargeAccounts.Select(p => p.ShopAccountId).ToList());

                    foreach (var itemAccount in shopChargeAccounts)
                    {
                        var chargeShopAccount = chargeShopAccountList.Where(p => p.ID == itemAccount.ShopAccountId).FirstOrDefault();
                        //过滤非该商场下的猫酷平台账号
                        if (wxbCirclePlatformAccount == null || wxbCirclePlatformAccount.ID != chargeShopAccount?.PlatformAccountID)
                        {
                            continue;
                        }
                        if (itemAccount.ShopAccountId > 0 && !string.IsNullOrEmpty(itemAccount.ChannelMchId))
                        {
                            response.Data.WxbCirclePayConfig.ChargeAccounts.Add(new ShopPaymentAccountInfo
                            {
                                MchId = itemAccount.ShopAccountId,
                                MchNo = itemAccount.ChannelMchId
                            });
                        }
                    }

                }
                //添加收款账号
                foreach (var itemAccount in shopPaymentAccounts)
                {
                    if (itemAccount.ShopAccountId > 0 && !string.IsNullOrEmpty(itemAccount.ChannelMchId))
                    {
                        if (!string.IsNullOrEmpty(unifiedPaymentAccount) && unifiedPaymentAccount == itemAccount.ChannelMchId)
                        {
                            continue;
                        }
                        response.Data.WxbCirclePayConfig.ChargeAccounts.Add(new ShopPaymentAccountInfo
                        {
                            MchId = itemAccount.ShopAccountId,
                            MchNo = itemAccount.ChannelMchId
                        });
                    }
                }


            }
            catch (Exception ex)
            {
                response.Code = (int)ResponseCode.Error;
                response.Message = ex.Message;
            }
            return Json(response);
        }

        private async Task<List<PayAccountInfo>> GetAllInPayAccountList(long mallId)
        {
            var account = await _appService.GetByName("通联支付");
            if (account == null)
            {
                return new List<PayAccountInfo>();
            }
            var payAccountConfigList = await _service.GetByMallIdAppId(mallId, account.ID);

            return payAccountConfigList.Select(x => new PayAccountInfo
            {
                Id = x.ID,
                Name = x.DisplayName
            }).ToList();
        }

        /// <summary>
        /// 根据支付渠道组名称获取平台业务信息
        /// </summary>
        /// <param name="channelGroupEnName"></param>
        /// <param name="appAccountList"></param>
        /// <param name="payChannelGroups"></param>
        /// <returns></returns>
        private List<PlatformAppInfo> GetPlatformAppInfosByName(string channelGroupEnName, List<AppAccount> appAccountList, List<Entity.PayChannels.PayChannelGroup> payChannelGroups, long mallId)
        {
            List<PlatformAppInfo> result = new List<PlatformAppInfo>();

            //添加支付渠道支持的业务
            var payChannelGroup = payChannelGroups.Where(p => p.EnName == channelGroupEnName).FirstOrDefault();

            if (payChannelGroup != null)
            {

                if (payChannelGroup.ChannelType == Enum.PayChannels.PayChannelType.Mall && (payChannelGroup.MallIds == null || !payChannelGroup.MallIds.Contains(mallId)))
                {
                    return result;
                }
                if (payChannelGroup.AppRangeType == AppRangeType.Specific)
                {

                    if (payChannelGroup.AppIds != null && payChannelGroup.AppIds.Length > 0)
                    {
                        foreach (var appAccountId in payChannelGroup.AppIds)
                        {
                            var appInfo = appAccountList.Where(p => p.ID == appAccountId).FirstOrDefault();

                            if (appInfo != null)
                            {
                                result.Add(new PlatformAppInfo { AppId = appInfo.ID, AppName = appInfo.Name });
                            }
                        }
                    }
                }
                else
                {
                    foreach (var appAccountInfo in appAccountList)
                    {
                        result.Add(new PlatformAppInfo { AppId = appAccountInfo.ID, AppName = appAccountInfo.Name });
                    }
                }
            }
            return result;
        }


        /// <summary>
        /// 获取进件主体类型
        /// </summary>
        /// <returns></returns>
        private List<CommonDicInfo> GetOrgInfoList(List<int> allowOrgTypeIds, bool isSetDefault)
        {
            List<CommonDicInfo> orgTypeLsit = new List<CommonDicInfo>();
            var applyOrgTypeDict = ApplyOrgTypeConst.applyOrgTypDict;
            if (applyOrgTypeDict != null)
            {
                foreach (var dict in applyOrgTypeDict)
                {
                    ApplyOrgTypEntityConst constInfo = dict.Value;
                    orgTypeLsit.Add(new CommonDicInfo()
                    {
                        Id = (int)dict.Key,
                        Name = constInfo.Name,
                        Desc = constInfo.Desc,
                        IsSupport = isSetDefault || allowOrgTypeIds != null && allowOrgTypeIds.Count > 0 && allowOrgTypeIds.Contains(dict.Key)
                    });
                }
            }
            return orgTypeLsit;
        }



        /// <summary>
        /// 查询收款账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="type"></param>
        /// <param name="mchNo"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetPaymentAccounts(long mallId, PaymentAccountType type, string mchNo)
        {

            QueryPaymentAccountResult result = new QueryPaymentAccountResult()
            {
                Data = new List<ShopPaymentAccountInfo>()
            };

            if (mallId <= 0 || type == PaymentAccountType.None)
            {
                result.Code = -1;
                result.Message = "参数错误";
                return Json(result);
            }

            List<ShopPaymentAccountInfo> paymentAccounts = new List<ShopPaymentAccountInfo>();
            if (type == PaymentAccountType.UnifiedPayment)
            {
                //商圈统一收款商户号
                var shopPaymentAccounts = await _shopPayAccountService.GetRecordByChannelAndType(ApplyChannelType.WxBusinessCirclePay, MerchantAccountType.Mall, mallId);
                foreach (var itemAccount in shopPaymentAccounts)
                {

                    if (itemAccount.ShopAccountId > 0 && !string.IsNullOrEmpty(itemAccount.ChannelMchId))
                    {
                        if (!string.IsNullOrEmpty(mchNo) && mchNo == itemAccount.ChannelMchId)
                        {
                            continue;
                        }
                        paymentAccounts.Add(new ShopPaymentAccountInfo
                        {
                            MchId = itemAccount.ShopAccountId,
                            MchNo = itemAccount.ChannelMchId
                        });
                    }
                }
            }
            else if (type == PaymentAccountType.ChargePayment)
            {

                //商圈统一收款商户号
                var shopPaymentAccounts = await _shopPayAccountService.GetRecordByChannelAndType(ApplyChannelType.WxBusinessCirclePay, MerchantAccountType.Mall, mallId);
                foreach (var itemAccount in shopPaymentAccounts)
                {

                    if (itemAccount.ShopAccountId > 0 && !string.IsNullOrEmpty(itemAccount.ChannelMchId))
                    {
                        if (!string.IsNullOrEmpty(mchNo) && mchNo == itemAccount.ChannelMchId)
                        {
                            continue;
                        }
                        paymentAccounts.Add(new ShopPaymentAccountInfo
                        {
                            MchId = itemAccount.ShopAccountId,
                            MchNo = itemAccount.ChannelMchId
                        });
                    }
                }
                //手续费收款商户号
                var shopChargeAccounts = await _shopPayAccountService.GetRecordByChannelAndType(ApplyChannelType.WxBusinessCirclePay, MerchantAccountType.MallcooPlatform, 0);

                //获取商场所属微信商圈电商平台账号
                var wxbCirclePlatformAccount = await _platformService.GetPlatformAccountByMallIdAndType(mallId, ApplyCategories.WxBusinessCircle);
                //获取商户账号
                var chargeShopAccountList = await _shopPayAccountService.GetShopAccountByIds(shopChargeAccounts.Select(p => p.ShopAccountId).ToList());

                //添加猫酷平台手续费收款账号
                foreach (var itemAccount in shopChargeAccounts)
                {
                    if (itemAccount.ShopAccountId > 0 && !string.IsNullOrEmpty(itemAccount.ChannelMchId))
                    {
                        //过滤已经选择的商场收款账号
                        if (!string.IsNullOrEmpty(mchNo) && mchNo == itemAccount.ChannelMchId)
                        {
                            continue;
                        }
                        var chargeShopAccount = chargeShopAccountList.Where(p => p.ID == itemAccount.ShopAccountId).FirstOrDefault();
                        //过滤非该商场下的猫酷平台账号
                        if (wxbCirclePlatformAccount == null || wxbCirclePlatformAccount.ID != chargeShopAccount?.PlatformAccountID)
                        {
                            continue;
                        }
                        paymentAccounts.Add(new ShopPaymentAccountInfo
                        {
                            MchId = itemAccount.ShopAccountId,
                            MchNo = itemAccount.ChannelMchId
                        });
                    }
                }
            }
            result.Data = paymentAccounts;
            return Json(result);

        }

        /// <summary>
        /// 保存商户商场支付渠道配置
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.PayDepositEdit)]
        public async Task<ActionResult> DoShopMallChannelConfig(shopMallPayChannelConfigEditModel model)
        {
            try
            {

                if (model.MallId <= 0)
                {
                    return Json(new { success = false, Message = "参数错误" });
                }
                if (double.IsNaN(model.CricleChargeRate) || model.CricleChargeRate < 0)
                {
                    return Json(new { success = false, Message = "全场交易手续费费率应为大于等于0的数字。" });
                }
                //电商收付通配置
                string wxBConfigId = $"{model.MallId}_{(int)ApplyCategories.WxBusiness}";
                ShopMallPayChannelConfig shopWxbConfig = new ShopMallPayChannelConfig
                {
                    ID = wxBConfigId,
                    MallId = model.MallId,
                    Enabled = model.WxPayNewEnabled,
                    ApplyCategories = ApplyCategories.WxBusiness,
                    Updator = Identity.CMSUser.Name,
                    UpdatorId = Identity.CMSUser.ID,
                    UpdateTime = DateTime.Now
                };


                bool isAddWxPayNewAppIds = false;
                if (model.WxPayNewAppIds != null && model.WxPayNewAppIds.Count > 0)
                {
                    isAddWxPayNewAppIds = true;
                }

                bool isAddWxPayNewOrgIds = false;
                if (model.WxPayNewOrgIds != null && model.WxPayNewOrgIds.Count > 0)
                {
                    isAddWxPayNewOrgIds = true;
                }

                //保证金
                if (model.DepositAmount > 0 || isAddWxPayNewAppIds || isAddWxPayNewOrgIds)
                {
                    //渠道扩展信息
                    WxPayNewBaseExt wxPayNewExt = new WxPayNewBaseExt()
                    {
                        DepositAmount = model.DepositAmount
                    };

                    if (isAddWxPayNewAppIds)
                    {
                        wxPayNewExt.AppIds = model.WxPayNewAppIds;
                    }

                    wxPayNewExt.FundOverSeaEnabled = model.FundOverseaEnabled;
                    wxPayNewExt.RefundPeriod = model.WxPayNewRefundPeriod;
                    wxPayNewExt.ShopIds = model.WxPayNewShopIds;

                    //添加进件主体类型
                    if (isAddWxPayNewOrgIds)
                    {
                        wxPayNewExt.OrgIds = model.WxPayNewOrgIds;
                    }
                    shopWxbConfig.Extend = wxPayNewExt.ToBsonDocument();
                }

                //设置保证金
                if (model.WxPayNewEnabled)
                {
                    PayDepositConfig config = new PayDepositConfig()
                    {
                        ID = model.MallId
                    };

                    var mall = _mallService.GetMallByID(model.MallId);
                    if (mall != null && mall.ID > 0)
                    {
                        config.Name = mall.Name ?? "";
                    }
                    config.DepositAmount = model.DepositAmount;
                    config.UpdateTime = DateTime.Now;
                    config.UpdaorUserId = Identity.CMSUser.ID;
                    config.Updator = Identity.CMSUser.NickName;
                    await _service.SaveDepositConfig(config);
                }
                await _shopPayAccountService.EditShopMallPayChannelConfig(shopWxbConfig);

                //微信商圈收付通
                ShopMallPayChannelConfig shopWxbCricleConfig = new ShopMallPayChannelConfig
                {
                    ID = $"{model.MallId}_{(int)ApplyCategories.WxBusinessCircle}",
                    MallId = model.MallId,
                    Enabled = model.WxbCircleEnabled,
                    ApplyCategories = ApplyCategories.WxBusinessCircle,
                    Updator = Identity.CMSUser.Name,
                    UpdatorId = Identity.CMSUser.ID,
                    UpdateTime = DateTime.Now
                };

                bool isAddWxbCircleAppIds = false;
                if (model.WxbCircleAppIds != null && model.WxbCircleAppIds.Count > 0)
                {
                    isAddWxbCircleAppIds = true;
                }
                bool isAddWxbCircleOrgIds = false;
                if (model.WxbCircleOrgIds != null && model.WxbCircleOrgIds.Count > 0)
                {
                    isAddWxbCircleOrgIds = true;
                }


                if (model.CricleMchId > 0 || model.CricleChargeMchId > 0 || model.CricleChargeRate > 0 || isAddWxbCircleAppIds || isAddWxbCircleOrgIds)
                {
                    //渠道扩展信息
                    WxbCirclePayBaseExt wxbCircleExt = new WxbCirclePayBaseExt()
                    {
                        MchId = model.CricleMchId,
                        ChargeMchId = model.CricleChargeMchId,
                        ChargeRate = model.CricleChargeRate,
                        InvoiceEnabled = model.InvoiceEnabled,
                        RefundPeriod = model.RefundPeriod,
                        InvoiceConfig = new WxbcInvoiceConfig()
                        {
                            GoodsCode = model.InvoiceGoodsCode,
                            GoodsName = model.InvoiceGoodsName,
                            Rate = model.InvoiceRate,
                            Specs = model.InvoiceSpecs,
                            Unit = model.InvoiceUnit,
                            ClassificationCode = model.InvoiceClassificationCode
                        }
                    };
                    if (isAddWxbCircleAppIds)
                    {
                        wxbCircleExt.AppIds = model.WxbCircleAppIds;
                    }
                    if (isAddWxbCircleOrgIds)
                    {
                        wxbCircleExt.OrgIds = model.WxbCircleOrgIds;
                    }
                    shopWxbCricleConfig.Extend = wxbCircleExt.ToBsonDocument();
                }
                await _shopPayAccountService.EditShopMallPayChannelConfig(shopWxbCricleConfig);

                //聚合
                ShopMallPayChannelConfig shopJdaConfig = new ShopMallPayChannelConfig
                {
                    ID = $"{model.MallId}_{(int)ApplyCategories.JdAggregate}",
                    MallId = model.MallId,
                    Enabled = model.JdAggregateEnabled,
                    ApplyCategories = ApplyCategories.JdAggregate,
                    Updator = Identity.CMSUser.Name,
                    UpdatorId = Identity.CMSUser.ID,
                    UpdateTime = DateTime.Now
                };

                if (model.JdaAppIds != null && model.JdaAppIds.Count > 0)
                {
                    //渠道扩展信息
                    JdAggregatePayBaseExt jdaExt = new JdAggregatePayBaseExt()
                    {
                        AppIds = model.JdaAppIds
                    };
                    shopJdaConfig.Extend = jdaExt.ToBsonDocument();
                }
                await _shopPayAccountService.EditShopMallPayChannelConfig(shopJdaConfig);

                //通联支付
                ShopMallPayChannelConfig shopAllInConfig = new ShopMallPayChannelConfig
                {
                    ID = $"{model.MallId}_{(int)ApplyCategories.AllInSharing}",
                    MallId = model.MallId,
                    Enabled = model.AllInPayEnabled,
                    ApplyCategories = ApplyCategories.AllInSharing,
                    Updator = Identity.CMSUser.Name,
                    UpdatorId = Identity.CMSUser.ID,
                    UpdateTime = DateTime.Now
                };
                if (model.AllInPayAppIds != null && model.AllInPayAppIds.Count > 0)
                {
                    //验证账号的有效性
                    var result = await ChannelPayService.Instance.GetAllInPayBalance(model.MallAllInSettlementAccountNo, model.ThirdOrgId);
                    if (result.Code != (int)Code.Success || result.Data == null)
                    {
                        return Json(new { success = false, Message = "商场通联结算户不是有效的账户" });
                    }
                    if (result.Data.AccountSetNo != "100000001")
                    {
                        return Json(new { success = false, Message = "商场通联结算户不是'储值卡专用户'" });
                    }
                    //渠道扩展信息
                    AllInBaseExt allInExt = new AllInBaseExt()
                    {
                        AppIds = model.AllInPayAppIds,
                        MallAllInSettlementAccountNo = model.MallAllInSettlementAccountNo,
                        PayAccountConfigId = model.AllInPayAccountConfigId,
                        RefundPeriod = model.AllInPayRefundPeriod,
                        ShortestCommissionPeriod = model.AllInPayShortestCommissionPeriod,
                        ShortestSharingPeriod = model.AllInPayShortestSharingPeriod,
                        ShortestSubsidyPeriod = model.AllInPayShortestSubsidyPeriod,
                        SubsidyAccountNo = model.AllInPaySubsidyAccountNo,
                        ThirdOrgId = model.ThirdOrgId,
                        ChargeRate=model.ChargeRate,
                    };
                    shopAllInConfig.Extend = allInExt.ToBsonDocument();
                }
                await _shopPayAccountService.EditShopMallPayChannelConfig(shopAllInConfig);

                return Json(new { success = true, Message = "Ok" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, Message = ex.Message });
            }
        }

        /// <summary>
        /// 添加分账接收方
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="accountType"></param>
        /// <param name="receiveType"></param>
        /// <param name="mchNo"></param>
        /// <param name="mchName"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> BindShareProfitReceiver(ShareProfitReceiverBindRequest request)
        {
            bool flag = false;

            //验证参数
            if (request.MallId <= 0 || request.AccountType == MerchantAccountType.None || string.IsNullOrEmpty(request.MchNo) || string.IsNullOrEmpty(request.MchName))
            {
                return Json(new { success = flag, err = "参数错误" });
            }

            ShopAccount account;

            PlatformAccount platformAccount;

            long platformAccountId = 0;

            if (request.AccountId > 0)
            {
                account = await _shopPayAccountService.MallGetNormalShopAccountById(request.AccountId);

                if (account == null)
                {
                    return Json(new { success = flag, err = "商户支付账号异常" });
                }
                if (account.AccountType == MerchantAccountType.MallcooPlatform || account.AccountType == MerchantAccountType.Mall)
                {
                    if (account.PlatformAccountID > 0)
                    {
                        platformAccount = await _platformService.GetById(account.PlatformAccountID);
                        if (platformAccount == null || platformAccount.BusinessType != ApplyCategories.WxBusinessCircle)
                        {
                            return Json(new { success = flag, err = "该猫酷平台账号已申请电商收付通，无法申请商圈收付通。" });
                        }
                    }
                    else
                    {
                        platformAccount = await _platformService.QueryPAccountByMallIdAndType(request.MallId, ApplyCategories.WxBusinessCircle);
                        if (platformAccount == null)
                        {
                            return Json(new { success = flag, err = "该商场未配置电商平台账号，请先确认再重试。" });
                        }
                    }
                }
            }
            else
            {
                platformAccount = await _platformService.GetPlatformAccountByMallIdAndType(request.MallId, ApplyCategories.WxBusinessCircle);

                if (platformAccount == null || platformAccount.BusinessType != ApplyCategories.WxBusinessCircle)
                {
                    return Json(new { success = flag, err = "该商场未配置电商平台账号，请先确认再重试。" });
                }
                platformAccountId = platformAccount.ID;

                account = new ShopAccount
                {
                    ShopID = 0,
                    AccountType = request.AccountType,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now,
                    Updator = Identity.CMSUser.Updator,
                    UpdatorId = Identity.CMSUser.CreatorID,
                    Version = 0,
                    ShopName = request.MchName,
                    MallId = request.AccountType == MerchantAccountType.MallcooPlatform ? 0 : request.MallId,
                    PlatformAccountID = request.AccountType == MerchantAccountType.MallcooPlatform ? platformAccountId : 0,
                    ShopStatus = Enum.ShopPayAccount.ShopState.Normal
                };
                if (request.AccountType != MerchantAccountType.MallcooPlatform)
                {
                    var mallInfo = _mallService.GetMallByID(request.MallId);
                    account.MallName = mallInfo != null ? mallInfo.Name : "";
                }
                await _service.InsertShopAccount(account);
            }


            if (account.ID > 0)
            {
                BindShareProfitReceiverRequest bodyData = new BindShareProfitReceiverRequest()
                {

                    Type = request.ReceiveType,
                    MchName = request.MchName,
                    MchNo = request.MchNo

                };
                //绑定分账接收方
                var res = await Mc.PayCenter.Client.PayService.Instance.SubmitAddShareProfitReceiverAsync(new Protocol.ProfitShareRelationMaintainRequest
                {
                    Body = JsonConvert.SerializeObject(bodyData),
                    ApplyChannel = ApplyChannelType.WxBusinessCirclePay,
                    MallId = Identity.MallID,
                    Id = account.ID,
                    Updator = Identity.CMSUser.Name,
                    UpdatorId = Identity.CMSUser.ID
                });
                if (res != null && res.Code == 1)
                {
                    return Json(new { success = true, err = "绑定成功" });
                }
                else
                {
                    return Json(new { success = flag, err = "绑定分账接收方失败:" + res.Message });
                }
            }
            else
            {
                return Json(new { success = false, err = "绑定失败" });
            }
        }
        #endregion


        #region 商圈收付通进件相关


        /// <summary>
        /// 编辑商户
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PayCenterPermissionList.AddApplyMallAccount)]
        public async Task<ActionResult> ShopCircleEdit(int type, long mid = 0, long accountId = 0)
        {

            //参数校验
            if (type != (int)MerchantAccountType.Mall || (mid <= 0 && accountId <= 0))
            {
                throw new McPayMpException(ResponseCode.ParameterError);
            }
            if (mid <= 0)
            {
                throw new McPayMpException(ResponseCode.ParameterError);
            }
            //获取商场
            Mc.Mall.GeneralEntity.Mall mallInfo = _mallService.GetMallByID(mid);
            if (mallInfo == null || mallInfo.ID <= 0)
            {
                throw new McPayMpException(ResponseCode.MallIdError);                        //商场不存在
            }

            ViewBag.CurrenMallId = mid;

            ShopAccount account = new ShopAccount();
            ShopWxApplyMentsInfo applyMentInfo = new ShopWxApplyMentsInfo();
            //电商平台账号验证
            PlatformAccount platformAccount = new PlatformAccount();
            platformAccount = await _platformService.QueryPAccountByMallIdAndType(mid, ApplyCategories.WxBusinessCircle);
            if (platformAccount == null)
            {
                //支付账号绑定电商平台账号失败
                throw new McPayMpException(ResponseCode.PlatformAccountBindIsError);
            }
            //证书验证
            try
            {
                //验证证书合法性
                X509Certificate2 x509 = X509Certificate2Store.GetX509Certificate2(platformAccount.Certificate, platformAccount.CertificatePwd);
                if (x509 == null || x509.PrivateKey == null)
                {
                    //throw new Exception("电商平台账号商户证书不合法");
                    throw new McPayMpException(ResponseCode.MerchantCertIsIllegal);
                }
            }
            catch
            {
                //throw new Exception("证书和证书密码不匹配");
                throw new McPayMpException(ResponseCode.CertificateAndPasswordIsNotMatch);
            }

            //验证账号
            if (accountId > 0)
            {
                account = await _shopPayAccountService.MallGetNormalShopAccountById(accountId);

                if (account == null || account.ID <= 0)
                {
                    //商户支付账号不存在
                    throw new McPayMpException(ResponseCode.ShopPayAccountIsNotExist);
                }
                if ((int)account.AccountType != type || account.MallId != mid)
                {
                    //账号类型错误
                    throw new McPayMpException(ResponseCode.ShopPayAccountTypeIsError);
                }

                //商场类型，同一个商场账号只能进件一种微信渠道
                if (type == 2)
                {
                    //获取进件记录
                    var shopRecordList = await _shopPayAccountService.GetApplyRecordByAccountId(accountId);
                    if (shopRecordList != null && shopRecordList.Any(p => p.ApplyChannel == ApplyChannelType.WxPayNew))
                    {
                        //同一个账号只能进件一种微信渠道
                        throw new McPayMpException(ResponseCode.SameAccountOnlyAllowApplyOneChannel);
                    }
                }

                ViewBag.AccountId = accountId;
                applyMentInfo = await _shopApplyService.GetWxInfoByAccountIdAndCategories(account.ID, ApplyCategories.WxBusinessCircle);
                if (applyMentInfo != null && applyMentInfo.ID > 0)
                {
                    ViewBag.LinkUrl = applyMentInfo.StoreUrl;
                    ViewBag.MerchantName = applyMentInfo.StoreName;
                    int accountTypeNum = (int)applyMentInfo.AccountType;
                    ViewBag.AccountType = accountTypeNum.ToString();
                    ViewBag.AccountDesc = applyMentInfo.AccountType.Description();
                }
                else
                {
                    ViewBag.MerchantName = mallInfo.Name;
                    ViewBag.AccountDesc = "商场";
                    ViewBag.LinkUrl = WebConfig.Site_CClient + "home/" + mid;
                    ViewBag.AccountType = "2";
                }
                //进件工单
                var applyMentOrder = await _shopApplyService.GetWXOrderByAccountIdAndCategories(accountId, ApplyCategories.WxBusinessCircle);
                ViewBag.ApplyMentOrder = applyMentOrder;
            }
            else
            {

                ViewBag.MerchantName = mallInfo.Name;
                ViewBag.AccountDesc = "商场";
                ViewBag.LinkUrl = WebConfig.Site_CClient + "home/" + mid;
                ViewBag.AccountType = "2";

                ViewBag.AccountId = 0;
            }
            ViewBag.ApplyMentInfo = applyMentInfo;
            ViewBag.ShopAccount = account;


            if (type != 3)
            {
                List<int> allowOrgTypeIds = new List<int>();
                //获取商场支付渠道配置
                var wxbcMallConfig = await _shopPayAccountService.GetEnabledConfigByMallIdAndCategories(mid, ApplyCategories.WxBusinessCircle);
                if (wxbcMallConfig != null && wxbcMallConfig.Extend != null)
                {
                    WxbCirclePayBaseExt wxbcExt = BsonSerializer.Deserialize<WxbCirclePayBaseExt>(wxbcMallConfig.Extend);

                    //已选中的应用
                    if (wxbcExt != null && wxbcExt.OrgIds != null && wxbcExt.OrgIds.Count > 0)
                    {
                        allowOrgTypeIds = wxbcExt.OrgIds;
                    }
                }
                var orgInfoList = GetOrgInfoList(allowOrgTypeIds, false);
                ViewBag.ApplyOrgTypeInfoList = orgInfoList;
            }
            else
            {
                ViewBag.ApplyOrgTypeInfoList = null;
            }
            return View();
        }

        [CheckPermission(PayCenterPermissionList.AddApplyMallAccount)]
        [HttpPost]
        public async Task<JsonResult> DoEditCircleShop(string formData, int initVersion, bool isSubmit)
        {
            var flag = true;
            string errMsg = "保存成功";
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    formData = HttpUtility.UrlDecode(formData);
                    ShopWxApplyMentsInfo applyMentsInfo = JsonConvert.DeserializeObject<ShopWxApplyMentsInfo>(formData);

                    Dictionary<long, string> dic = null;
                    //进件验证
                    if (applyMentsInfo.ID > 0)
                    {
                        ShopWxApplyMentsInfo primaryInfo = await _shopApplyService.GetWxInfoByIdAndCategories(applyMentsInfo.ID, ApplyCategories.WxBusinessCircle);
                        if (primaryInfo == null)
                        {
                            //该进件信息不存在
                            throw new McPayMpException(ResponseCode.ApplyMentInfoNotFound);
                        }
                        if (primaryInfo.Version != initVersion)
                        {
                            //该进件信息已变更，请刷新页面
                            throw new McPayMpException(ResponseCode.ApplyMentInfoIsChangedPleaseRefresh);
                        }
                    }
                    else
                    {
                        if (applyMentsInfo.AccountId > 0)
                        {
                            ShopWxApplyMentsInfo primaryInfo = await _shopApplyService.GetWxInfoByAccountIdAndCategories(applyMentsInfo.AccountId, ApplyCategories.WxBusinessCircle);
                            if (primaryInfo != null)
                            {
                                //该进件信息已变更，请刷新页面
                                throw new McPayMpException(ResponseCode.ApplyMentInfoIsChangedPleaseRefresh);
                            }
                        }
                    }

                    //电商平台账号验证
                    var platformAccount = await _platformService.QueryPAccountByMallIdAndType(applyMentsInfo.MallId, ApplyCategories.WxBusinessCircle);
                    if (platformAccount == null || platformAccount.ID <= 0)
                    {
                        return Json(new
                        {
                            success = !flag,
                            err = "本商场没有绑定电商平台账号"
                        });
                    }

                    //更新商户支付账号
                    ShopAccount account;
                    ShopWxApplyMentOrder applyMentOrder;
                    if (applyMentsInfo.AccountId <= 0)
                    {
                        account = new ShopAccount
                        {
                            ShopID = applyMentsInfo.ShopId,
                            AccountType = applyMentsInfo.AccountType,
                            CreateTime = DateTime.Now,
                            UpdateTime = DateTime.Now,
                            Updator = Identity.CMSUser.Updator,
                            UpdatorId = Identity.CMSUser.CreatorID,
                            Version = 0,
                            ShopName = applyMentsInfo.StoreName,
                            MallId = applyMentsInfo.MallId,
                            PlatformAccountID = 0,
                            ShopStatus = Enum.ShopPayAccount.ShopState.Normal
                        };
                        //获取商场
                        var mallInfo = _mallService.GetMallByID(applyMentsInfo.MallId);
                        account.MallName = mallInfo != null ? mallInfo.Name : "";

                        await _service.InsertShopAccount(account);

                        if (account.ID > 0 && isSubmit)
                        {
                            //创建进件记录
                            ShopApplyRecord record = new ShopApplyRecord
                            {
                                MallId = account.MallId,
                                ShopAccountId = account.ID,
                                ShopId = applyMentsInfo.ShopId,
                                ApplyMentStatus = ApplyMentStatus.Applying,
                                ShopShortName = applyMentsInfo.MerchantName,
                                OrganizationType = (int)ReceiversType.MERCHANT_ID,
                                ApplyChannel = ApplyChannelType.WxBusinessCirclePay,

                                Name = account.ShopName,
                                AccountType = account.AccountType,
                                ChannelMerchantNum = "",
                                ChannelShopNum = "",
                                ChannelSettleNum = "",
                                ChannelMchId = "",

                                UpdateTime = DateTime.Now,
                                UpdatorId = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name,
                                ID = $"{account.ID}_{(int)ApplyChannelType.WxBusinessCirclePay}"
                            };
                            await _shopPayAccountService.UpdateChannelApplyRecord(record);
                        }
                    }
                    else
                    {
                        account = await _service.QueryShopAccountById(applyMentsInfo.AccountId);
                        applyMentOrder = await _shopApplyService.GetWXOrderByAccountIdAndCategories(account.ID, ApplyCategories.WxBusinessCircle);
                        if (applyMentOrder == null || applyMentOrder.WxMerchantState == MerchantState.Frozen || applyMentOrder.WxMerchantState == MerchantState.Rejected)
                        {
                            //保存商户信息
                            account.ShopName = applyMentsInfo.StoreName;
                            account.PlatformAccountID = platformAccount.ID;
                            await _shopPayAccountService.SaveShopAccount(account);
                            //创建进件记录
                            ShopApplyRecord record = new ShopApplyRecord
                            {
                                MallId = account.MallId,
                                ShopAccountId = account.ID,
                                ShopId = applyMentsInfo.ShopId,
                                ApplyMentStatus = isSubmit ? ApplyMentStatus.Applying : ApplyMentStatus.WaitApply,
                                ShopShortName = applyMentsInfo.MerchantName,
                                OrganizationType = (int)ReceiversType.MERCHANT_ID,
                                ApplyChannel = ApplyChannelType.WxBusinessCirclePay,

                                Name = account.ShopName,
                                AccountType = account.AccountType,
                                ChannelMerchantNum = "",
                                ChannelShopNum = "",
                                ChannelSettleNum = "",
                                ChannelMchId = "",

                                UpdateTime = DateTime.Now,
                                UpdatorId = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name,
                                ID = $"{account.ID}_{(int)ApplyChannelType.WxBusinessCirclePay}"
                            };
                            await _shopPayAccountService.UpdateChannelApplyRecord(record);
                        }
                    }
                    if (applyMentsInfo.ID > 0)//编辑
                    {

                        applyMentsInfo.UpdatorId = Identity.CMSUser.ID;
                        applyMentsInfo.Updator = Identity.CMSUser.Name;//创建人
                        applyMentsInfo.UpdateTime = DateTime.Now;
                        applyMentsInfo.ApplyCategories = ApplyCategories.WxBusinessCircle;

                        applyMentOrder = await _shopApplyService.GetWXOrderByAccountIdAndCategories(account.ID, ApplyCategories.WxBusinessCircle);
                        if (applyMentOrder != null)
                        {
                            if (applyMentOrder.WxMerchantState == MerchantState.Finish)
                            {
                                if (isSubmit)
                                {
                                    var res = await Mc.PayCenter.Client.PayService.Instance.ModifySettlementInfoAsync(new Protocol.ModifySettleMentRequest
                                    {
                                        ShopAccountId = applyMentOrder.AccountId,
                                        MallId = account.MallId,
                                        AccountType = applyMentOrder.AccountType,
                                        account_bank = applyMentsInfo.AccountBank,
                                        account_number = applyMentsInfo.AccountNumber,
                                        account_type = applyMentsInfo.BankAccountType,
                                        bank_address_code = applyMentsInfo.BankAddressCode,
                                        BankInfoType = applyMentsInfo.BankInfoType,
                                        sub_mchid = applyMentOrder.MchId,
                                        bank_branch_id = applyMentsInfo.BankBranchId,
                                        bank_name = applyMentsInfo.BankName
                                    });
                                    if (res != null && res.Data != null && res.Data.IsModifySuccess)
                                    {
                                        var updateResult = await _shopApplyService.UpdateWxSettleMentInfo(applyMentsInfo);
                                        return Json(new { success = flag, err = "修改商圈收付通结算信息成功" });
                                    }
                                    else
                                    {
                                        return Json(new { success = flag, err = res.Message });
                                    }
                                }
                                else
                                {
                                    var updateResult = await _shopApplyService.UpdateWxSettleMentInfo(applyMentsInfo);
                                    return Json(new { success = flag, err = "结算信息保存草稿成功" });
                                }
                            }
                            else
                            {
                                if (applyMentOrder.WxMerchantState != MerchantState.Frozen && applyMentOrder.WxMerchantState != MerchantState.Rejected)
                                    return Json(new { success = flag, err = "进件申请中，不能编辑，请去进件工单查询进度" });
                            }
                        }
                        //跟新进件信息
                        dic = await _shopApplyService.UpdateWxShopApplyMent(applyMentsInfo);
                    }
                    else//新增
                    {
                        applyMentsInfo.CreateUserId = Identity.CMSUser.ID;//创建人id
                        applyMentsInfo.Creator = Identity.CMSUser.Name;//创建人
                        applyMentsInfo.ApplyCategories = ApplyCategories.WxBusinessCircle;
                        applyMentsInfo.UpdatorId = Identity.CMSUser.ID;
                        applyMentsInfo.Updator = Identity.CMSUser.Name;//创建人
                        applyMentsInfo.AccountId = account.ID;
                        applyMentsInfo.CreateTime = DateTime.Now;
                        dic = await _shopApplyService.InsertWxShopApplyMent(applyMentsInfo);
                    }

                    if (isSubmit && applyMentsInfo.ID > 0)
                    {
                        //生成创建任务
                        SubmitApplyMentOrderTask applyTask = new SubmitApplyMentOrderTask
                        {
                            Interval = 10,
                            NextExeTime = DateTime.Now.AddSeconds(5),
                            ApplyUserId = Identity.CMSUser.ID,
                            ApplyUserName = Identity.CMSUser.Name,
                            ShopId = Identity.ShopID,
                            ApplyChannel = ApplyChannelType.WxBusinessCirclePay,
                            ShopAccountId = applyMentsInfo.AccountId,
                            DataSource = ApplySourceType.Web
                        };
                        await _shopApplyService.InsertSubmitApplyMentOrderTask(applyTask);
                        errMsg = "申请已提交，请稍后去进件工单查询进件进度";
                    }
                    var failResAdd = dic.Where(x => x.Value != "").ToDictionary(k => k.Key, v => v.Value);
                    if (failResAdd.Count > 0)
                    {
                        string err = "";
                        flag = false;
                        foreach (var t in failResAdd)
                        {
                            err += string.Format("保存进件信息失败({0})失败：{1}；<br/>", t.Key, t.Value);
                        }
                        return Json(new
                        {
                            success = flag,//!flag,
                            err = err, //"该团购已被禁用<br/>" + err
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = !flag,
                    err = ex.Message
                });
            }
            return Json(new { success = flag, err = errMsg });
        }

        /// <summary>
        /// 获取微信多媒体Id
        /// </summary>
        /// <param name="imgUrl"></param>
        /// <param name="mallId"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> GetWxMediaId(string imgUrl, long mallId, long accountId, ApplyCategories applyCategories)
        {
            if (!string.IsNullOrEmpty(imgUrl))
            {
                try
                {
                    var res = await Mc.PayCenter.Client.PayService.Instance.SubmitAttachUploadAsync(new Protocol.SubmitAttachUploadRequest
                    {

                        Body = imgUrl,
                        MallId = mallId,
                        Id = accountId,
                        ApplyCategories = applyCategories
                    });

                    if (res != null && res.Data != null && !string.IsNullOrEmpty(res.Data.WxMediaId))
                    {
                        return Json(new { Code = 1, MediaId = res.Data.WxMediaId, Message = "" });
                    }
                    else
                    {
                        return Json(new { Code = -1, MediaId = "", Message = res.Message });

                    }
                }
                catch (Exception ex)
                {
                    var tt = ex.Message;
                    return Json(new { Code = -1, MediaId = "", Message = ex.Message });
                }
            }
            else
            {
                return Json(new { Code = -1, MediaId = "", Message = "地址为空" });
            }
        }

        #endregion


        #region 商圈收付通工单列表相关


        /// <summary>
        /// 商圈收付通进件工单
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PayCenterPermissionList.ApplyMentEdit)]
        public ActionResult ShopCircleApplyMentOrders(long accountId = 0)
        {
            ViewBag.AccountId = accountId;
            return View();
        }
        /// <summary>
        ///分页获取商圈收付通进件工单
        /// </summary>
        /// <param name="model"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> ShopCircleApplyMentOrdersView(ShopApplyMentOrderSelectModel model, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (model.MallId <= 0)
            {
                //参数有误
                throw new McPayMpException(ResponseCode.ParameterError);
            }
            //判断商场权限
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(model.MallId))
            {
                throw new McPayMpException(ResponseCode.NotHasAuthorization);
            }
            var tupleItem = await _shopApplyService.GetWxCircleApplyMOrderPage(model.MallId, model.ApplyMentOrderId, model.ShopName, model.ShopId, model.MchId, model.AccountType, model.WxMerchantState
                , model.OrgType, model.ApplyStartTime, model.ApplyEndTime, model.ApplyUserName, model.ShopAccountId, pageIndex, pageSize);
            var list = tupleItem.Item1;
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }

        /// <summary>
        /// 获取待账户验证详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<JsonResult> GeAccountVerifyDetail(GetWxAccountVerifyModel request)
        {
            GetApplyMentOrderResultResponse response = new GetApplyMentOrderResultResponse();
            response.Data = new GetApplyMentOrderResultModel();

            if (string.IsNullOrEmpty(request.OrderId) || request.ApplyCategories == ApplyCategories.None)
            {
                response.Code = -1;
                response.Message = "参数错误";
                return Json(response);
            }

            var model = new GetApplyMentOrderResultModel();
            var result = await _service.GetApplyMentOrderResult(request.OrderId);
            if (result != null)
            {
                if (result.ApplymentState == MerchantState.AccountNeedVerify && result.VerifyResult != null)
                {
                    var verifyResult = result.VerifyResult;

                    if (request.ApplyCategories == ApplyCategories.WxBusinessCircle)
                    {
                        var order = await _shopApplyService.GetWxOrderByApplyMentOrderId(request.OrderId);

                        if (order != null && order.AccountId > 0)
                        {
                            ShopWxApplyMentsInfo applyMentInfo = await _shopApplyService.GetWxInfoByAccountIdAndCategories(order.AccountId, ApplyCategories.WxBusinessCircle);

                            if (applyMentInfo.AccountBank == BankType.OtherBank)
                            {
                                if (applyMentInfo.BankInfoType == BankInfoType.BankBranchId)
                                {
                                    model.PaymentAccountName = applyMentInfo.BankBranchId;
                                }
                                else
                                {
                                    model.PaymentAccountName = applyMentInfo.BankName;
                                }
                            }
                            else
                            {
                                model.PaymentAccountName = applyMentInfo.AccountBank.Description();
                            }
                            model.PaymentAccount = Regex.Replace(applyMentInfo.AccountNumber, "(\\d{5})\\d+(\\d{4})", "$1****$2");
                        }
                    }

                    model.QrUrl = string.IsNullOrEmpty(result.VerifyResult.LegalValidationUrl) ? "" : result.VerifyResult.LegalValidationUrl;
                    long money = 0;
                    if (long.TryParse(verifyResult.PayAmount, out money) && money > 0)
                    {
                        model.PayAmount = Convert.ToDecimal(money * 0.01);
                    }
                    model.Remark = verifyResult.Remark;
                    model.AccountName = verifyResult.AccountName;
                    model.AccountNo = verifyResult.AccountNo;
                    model.City = verifyResult.City;
                    model.Deadline = verifyResult.Deadline;
                    model.DestinationAccountBank = verifyResult.DestinationAccountBank;
                    model.DestinationAccountName = verifyResult.DestinationAccountName;
                    model.DestinationAccountNumber = verifyResult.DestinationAccountNumber;
                    response.Data = model;
                }
                else
                {
                    response.Code = -1;
                }
            }
            return Json(response);
        }


        #endregion


        #region 跨境支付相关
        /// <summary>
        /// 查询商户跨境支付境外主体信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.PayDepositEdit)]
        public async Task<JsonResult> GetShopOverseaBusinessInfo(long id)
        {
            GetShopOverseaBusinessInfoResult response = new GetShopOverseaBusinessInfoResult();
            response.Data = new ShopOverseaBusinessInfoModel();

            if (id <= 0)
            {
                response.Code = (int)ResponseCode.ParameterError;
                response.Message = ResponseCode.ParameterError.Description();
                return Json(response);
            }
            try
            {
                var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountById(id);

                if (shopAccount == null || shopAccount.ID <= 0)
                {
                    response.Code = (int)ResponseCode.ShopPayAccountIsError;
                    response.Message = ResponseCode.ShopPayAccountIsError.Description();
                    return Json(response);
                }
                if (shopAccount.AccountType != MerchantAccountType.Shop)
                {
                    response.Code = -1;
                    response.Message = "请选择商户账号类型设置。";
                    return Json(response);
                }

                //获取商户商场支付渠道配置
                var accountList = await _shopPayAccountService.GetConfigByMallId(shopAccount.MallId);
                if (accountList != null && accountList.Count > 0)
                {
                    #region 电商收付通配置
                    var wxPayNewConfig = accountList.Where(p => p.ApplyCategories == ApplyCategories.WxBusiness).FirstOrDefault();
                    if (wxPayNewConfig != null)
                    {
                        WxPayNewBaseExt wxPayNewExt = BsonSerializer.Deserialize<WxPayNewBaseExt>(wxPayNewConfig.Extend);

                        if (wxPayNewExt != null && wxPayNewExt.FundOverSeaEnabled && wxPayNewExt.ShopIds.Contains(shopAccount.ShopID))
                        {
                            response.Data.MchId = shopAccount.ID;
                            response.Data.ShopId = shopAccount.ShopID;

                            var shopOverseaConfig = await fundOverseaService.GetOverseaShopConfigByMchId(shopAccount.ID);

                            response.Data.OverseaBusinessName = shopOverseaConfig?.OverseaBusinessName;
                            response.Data.OverseaShopName = shopOverseaConfig?.OverseaShopName;
                            response.Data.PayeeId = shopOverseaConfig?.PayeeId;
                            response.Data.Currency = shopOverseaConfig != null ? shopOverseaConfig.Currency : CurrencyType.None;

                        }
                        else
                        {
                            response.Code = (int)ResponseCode.NotAllowFundOversea;
                            response.Message = ResponseCode.NotAllowFundOversea.Description();
                        }
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                response.Code = (int)ResponseCode.Error;
                response.Message = ex.Message;
            }
            return Json(response);
        }




        /// <summary>
        /// 保存商户商场支付渠道配置
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.PayDepositEdit)]
        public async Task<ActionResult> DoSaveShopOverseaBusinessInfo(DoSaveShopOverseaBusinessInfoModel model)
        {
            Models.ResponseModelOld<bool> response = new Models.ResponseModelOld<bool>();
            response.Data = false;

            if (model.MchId <= 0)
            {
                return Json(new { success = false, Message = "参数错误" });
            }
            var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountById(model.MchId);
            if (shopAccount == null)
            {
                response.Code = -1;
                response.Message = string.Format("商户账号ID[{0}]异常", model.MchId);
                return Json(response);
            }

            try
            {
                var shopOverseaConfig = await fundOverseaService.GetOverseaShopConfigByMchId(shopAccount.ID);

                if (shopOverseaConfig != null)
                {
                    shopOverseaConfig.OverseaBusinessName = model.OverseaBusinessName;
                    shopOverseaConfig.OverseaShopName = model.OverseaShopName;
                    shopOverseaConfig.PayeeId = model.PayeeId;
                    shopOverseaConfig.MchId = shopAccount.ID;
                    shopOverseaConfig.ShopId = shopAccount.ShopID;
                    shopOverseaConfig.Currency = model.Currency;
                    shopOverseaConfig.UpdateTime = DateTime.Now;
                    shopOverseaConfig.Updator = Identity.CMSUser.Name;
                    shopOverseaConfig.UpdatorId = Identity.CMSUser.ID;
                }
                else
                {
                    shopOverseaConfig = new Entity.FundOversea.OverseaShopConfig()
                    {
                        OverseaBusinessName = model.OverseaBusinessName,
                        OverseaShopName = model.OverseaShopName,
                        PayeeId = model.PayeeId,
                        MchId = shopAccount.ID,
                        ShopId = shopAccount.ShopID,
                        Currency = model.Currency,
                        CreateTime = DateTime.Now,
                        UpdateTime = DateTime.Now,
                        Updator = Identity.CMSUser.Name,
                        UpdatorId = Identity.CMSUser.ID
                    };
                }
                await fundOverseaService.SaveOverseaShopConfig(shopOverseaConfig);
                response.Data = true;
                response.Code = (int)ResponseCode.Success;
            }
            catch (Exception ex)
            {
                response.Code = (int)ResponseCode.Error;
                response.Message = ex.Message;
            }
            return Json(response);
        }



        #endregion


        #region 工单导出

        /// <summary>
        /// 退款单下载
        /// </summary>
        /// <param name="searchModel">支付单实体</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ApplyMentOrdersExport(Mc.PayCenter.Entity.Models.SearchApplyMentOrderModel applyModel)
        {
            if (Identity.CMSUser != null && Identity.CMSUser.ID > 0)
            {
                var minute = WebConfig.Search_Minute;
                if (CheckLoginUtil.IsInt(minute))
                {
                    var _minute = Convert.ToInt32(minute);
                    var isExists = await exportTaskSer.IsExists(mallid: applyModel.MallId, uid: Identity.CMSUser.ID, exportType: ExportTaskType.ApplyMentOrderList, minute: _minute, FilterExp: applyModel.ToJson());
                    if (isExists)
                    {
                        return Json(new { success = true, mess = _minute + "分钟内已下载过" });
                    }
                    else
                    {
                        ExportTask exportTask = new ExportTask();
                        exportTask.ExportTaskType = ExportTaskType.ApplyMentOrderList;
                        exportTask.FilterExp = JsonConvert.SerializeObject(applyModel);
                        exportTask.MallID = applyModel.MallId;
                        exportTask.Status = ExportTaskStatus.Queue;
                        exportTask.UID = Identity.CMSUser.ID;
                        await exportTaskSer.InsertAsync(entity: exportTask);

                        string uploadUrl = $"{WebConfig.SiteDomain}/ExportTask/List?mallID={applyModel.MallId}&groupID=3";
                        string hrefUrl = @"<a class='btn default btn-xs purple ' href='" + uploadUrl + "'>下载中心</a>";
                        return Json(new { success = true, mess = "请等待一段时间后去" + hrefUrl + "页面下载" });
                    }
                }
                else
                {
                    return Json(new { success = false, mess = "配置文件分钟设置错误,请联系管理员" });
                }
            }
            else
            {
                return Json(new { success = false, mess = "查询条件错误" });
            }
        }
        #endregion

        #region 通联支付

        /// <summary>
        /// 商户通联账号配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ShopAllInPayConfig(AllInPayShopConfigRequest request)
        {
            Models.ResponseModel res = new Models.ResponseModel();
            if (request.MallId <= 0 || (request.ShopAccountId <= 0 && request.Type == 0) || request.ApplyMentStatus == 0)
            {
                res.Code = (int)Code.ParameterError;
                res.Message = "参数错误";
                return Json(res);
            }
            if (string.IsNullOrWhiteSpace(request.ChannelMerchantNum))
            {
                res.Code = (int)Code.ParameterError;
                res.Message = "请输入通联支付商户号";
                return Json(res);
            }

            //校验账号的正确性
            var shopPayAccount = await _shopPayAccountService.GetEnabledConfigByMallIdAndCategories(request.MallId, ApplyCategories.AllInSharing);
            if (shopPayAccount == null || shopPayAccount.Extend == null)
            {
                res.Code = (int)Code.ParameterError;
                res.Message = "先配置商场支付渠道";
                return Json(res);
            }
            AllInBaseExt allInBaseExt = BsonSerializer.Deserialize<AllInBaseExt>(shopPayAccount.Extend);
            var result = await ChannelPayService.Instance.GetAllInPayBalance(request.ChannelMerchantNum, allInBaseExt.ThirdOrgId);
            if (result.Code != (int)Code.Success || result.Data == null)
            {
                res.Code = (int)Code.ParameterError;
                res.Message = "不是有效的账户";
                return Json(res);
            }
            if (request.Type > 0)
            {
                return await SaveShopAccount(request);
            }
            var tup = await _service.ShopAllInPayConfig(request.MallId, request.ShopAccountId, request.ChannelMerchantNum, request.ApplyMentStatus, Identity.CMSUser.ID, Identity.CMSUser.Name);
            if (!tup.Item1)
            {
                res.Code = (int)Code.Failure;
                res.Message = tup.Item2;
            }
            else
            {
                res.Code = (int)Code.Success;
            }
            return Json(res);
        }

        private async Task<JsonResult> SaveShopAccount(AllInPayShopConfigRequest request)
        {
            Models.ResponseModel res = new Models.ResponseModel();
            res.Code = (int)Code.Success;
            //更新商户支付账号
            ShopAccount account = new ShopAccount
            {
                ShopID = 0,
                AccountType = request.Type == 1 ? MerchantAccountType.Mall : MerchantAccountType.MallcooPlatform,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                Updator = Identity.CMSUser.Updator,
                UpdatorId = Identity.CMSUser.CreatorID,
                Version = 0,
                ShopName = "",
                MallId = request.MallId,
                //MallId = request.Type == 2 ? 0 : request.MallId,
                PlatformAccountID = 0,
                PayBusinessStatus = request.ApplyMentStatus == ApplyMentStatus.ApplyFinished ? PayBusinessStatus.Normal : PayBusinessStatus.WaitActive,
                ShopStatus = Enum.ShopPayAccount.ShopState.Normal
            };

            if (request.Type == 1)
            {
                var mallInfo = _mallService.GetMallByID(request.MallId);
                account.MallName = mallInfo != null ? mallInfo.Name : "";
            }
            await _service.InsertShopAccount(account);
            //创建进件记录
            ShopApplyRecord record = new ShopApplyRecord
            {
                MallId = account.MallId,
                ShopAccountId = account.ID,
                ShopId = 0,
                ApplyMentStatus = request.ApplyMentStatus,
                ShopShortName = "",
                OrganizationType = (int)OrganizationType.None,
                ApplyChannel = ApplyChannelType.AllInSharing,

                Name = account.ShopName,
                AccountType = account.AccountType,
                ChannelMerchantNum = request.ChannelMerchantNum,

                ChannelShopNum = "",
                ChannelSettleNum = "",
                ChannelMchId = request.ChannelMerchantNum,

                UpdateTime = DateTime.Now,
                UpdatorId = Identity.CMSUser.ID,
                Updator = Identity.CMSUser.Name,
                ID = $"{account.ID}_{(int)ApplyChannelType.AllInSharing}"
            };
            await _shopPayAccountService.UpdateChannelApplyRecord(record);

            return Json(res);
        }

        /// <summary>
        /// 通联商户商户号批量配置 商户配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]

        public async Task<JsonResult> CheckAllInAccount(long mallId)
        {
            var list = await _service.GetAllInByMallIDAndChannelType(mallId, ApplyChannelType.AllInSharing);
            Models.ResponseModel<Tuple<int, int>> res = new Models.ResponseModel<Tuple<int, int>>();
            if (list.Count == 0)
            {
                res.Data = new Tuple<int, int>(0, 0);
                return Json(res);
            }

            res.Data = new Tuple<int, int>(list.Count(x => x.ApplyMentStatus == ApplyMentStatus.ApplyFinished), list.Count(x => x.ApplyMentStatus != ApplyMentStatus.ApplyFinished));
            return Json(res);
        }

        /// <summary>
        /// 导出通联商户商户号批量配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ExoprtAllInAccount(long mallId)
        {
            var shopAccountList = await _service.GetByMallId(mallId);
            var shopApplyList = await _service.GetAllInByMallIDAndChannelType(mallId, ApplyChannelType.AllInSharing);
            var workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet();
            IRow headerRow = worksheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue("商户号");
            headerRow.CreateCell(1).SetCellValue("商户名称");
            headerRow.CreateCell(2).SetCellValue("通联支付商户号");
            var index = 1;
            foreach (var shopAccount in shopAccountList)
            {
                var dataRow = worksheet.CreateRow(index);
                dataRow.CreateCell(0).SetCellValue(shopAccount.ID);
                dataRow.CreateCell(1).SetCellValue(shopAccount.ShopName);
                dataRow.CreateCell(2).SetCellValue(shopApplyList.FirstOrDefault(x => x.ShopAccountId == shopAccount.ID)?.ChannelMerchantNum ?? "");
                index++;
            }
            var excelName = $"{mallId}-通联商户商户号配置-{DateTime.Now.ToString("yyyy.MM.dd")}.xlsx";
            using (var memoryStream = new MemoryStream())
            {
                workbook.Write(memoryStream);
                var excelBytes = memoryStream.ToArray();

                // 返回文件
                return File(excelBytes,
                           "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                           excelName);
            }
        }

        /// <summary>
        /// 上传文件检查
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> CheckImportAllInShopData(long mallId, IFormFile file)
        {
            Models.ResponseModel<Tuple<int, int>> res = new Models.ResponseModel<Tuple<int, int>>();
            if (file == null)
            {
                res.Code = -1;
                res.Message = "文件不能为空";
                return Json(res);
            }
            string name = file.FileName;
            string fileExt = Path.GetExtension(name);
            if (fileExt != ".xlsx" && fileExt != ".xls")
            {
                res.Code = -1;
                res.Message = "请上传Excel文件";
                return Json(res);
            }

            Dictionary<string, string> dict = new Dictionary<string, string>();
            var shopAccountList = await _service.GetByMallId(mallId);
            int haveAllInNoCount = 0;
            try
            {
                using (var fs = file.OpenReadStream())
                {
                    IWorkbook workbook;
                    if (fileExt == ".xlsx") { workbook = new XSSFWorkbook(fs); }
                    else { workbook = new HSSFWorkbook(fs); }
                    ISheet sheet = workbook.GetSheetAt(0);
                    for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
                    {
                        var row = sheet.GetRow(i);
                        var shopNum = row.GetCell(0)?.ToString() ?? "";
                        var allInShopNum = row.GetCell(2)?.ToString() ?? "";
                        if (string.IsNullOrWhiteSpace(shopNum))
                        {
                            res.Code = -1;
                            res.Message = $"第{i}行商户号不能为空";
                            return Json(res);
                        }
                        if (dict.ContainsKey(shopNum))
                        {
                            res.Code = -1;
                            res.Message = $"第{i}行商户号重复，请检查";
                            return Json(res);
                        }
                        shopNum = shopNum.Trim();
                        long.TryParse(shopNum, out long shopAccountId);
                        if (!shopAccountList.Any(x => x.ID == shopAccountId))
                        {
                            res.Code = -1;
                            res.Message = $"第{i}行商户号不存在，请检查";
                            return Json(res);
                        }
                        if (!string.IsNullOrWhiteSpace(allInShopNum))
                        {
                            allInShopNum = allInShopNum.Trim();
                            haveAllInNoCount++;
                        }
                        dict.Add(shopNum, allInShopNum);
                    }

                }
            }
            catch (Exception ex)
            {

                throw;
            }
            if (dict.Count == 0)
            {
                res.Code = -1;
                res.Message = $"文件无内容，请检查";
                return Json(res);
            }
            int totalCount = dict.Count;
            res.Code = 1;
            res.Data = new Tuple<int, int>(haveAllInNoCount, totalCount);
            return Json(res);
        }


        /// <summary>
        /// 批量处理 通联商户号配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> SaveAllInShopConfigBatch(long mallId, IFormFile file)
        {
            Models.ResponseModel res = new Models.ResponseModel();
            if (file == null)
            {
                res.Code = -1;
                res.Message = "文件不能为空";
                return Json(res);
            }
            string name = file.FileName;
            string fileExt = Path.GetExtension(name);
            if (fileExt != ".xlsx" && fileExt != ".xls")
            {
                res.Code = -1;
                res.Message = "请上传Excel文件";
                return Json(res);
            }

            Dictionary<long, string> dict = new Dictionary<long, string>();
            try
            {
                using (var fs = file.OpenReadStream())
                {
                    IWorkbook workbook;
                    if (fileExt == ".xlsx") { workbook = new XSSFWorkbook(fs); }
                    else { workbook = new HSSFWorkbook(fs); }
                    ISheet sheet = workbook.GetSheetAt(0);
                    for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
                    {
                        var row = sheet.GetRow(i);
                        var shopNum = row.GetCell(0)?.ToString() ?? "";
                        var allInShopNum = row.GetCell(2)?.ToString() ?? "";
                        if (string.IsNullOrWhiteSpace(shopNum))
                        {
                            res.Code = -1;
                            res.Message = $"第{i}行商户号不能为空";
                            return Json(res);
                        }
                        shopNum = shopNum.Trim();
                        long.TryParse(shopNum, out long shopAccountId);
                        if (shopAccountId == 0)
                        {
                            res.Code = -1;
                            res.Message = $"第{i}行商户号不存在，请检查";
                            return Json(res);
                        }
                        if (dict.ContainsKey(shopAccountId))
                        {
                            res.Code = -1;
                            res.Message = $"第{i}行商户号重复，请检查";
                            return Json(res);
                        }
                        if (!string.IsNullOrWhiteSpace(allInShopNum))
                        {
                            allInShopNum = allInShopNum.Trim();
                        }
                        dict.Add(shopAccountId, allInShopNum);
                    }

                }
            }
            catch (Exception ex)
            {

                throw;
            }
            if (dict.Count == 0)
            {
                res.Code = -1;
                res.Message = $"文件无内容，请检查";
                return Json(res);
            }
            var shopAccountIds = dict.Select(x => x.Key).ToList();
            var shopApplyRecordList = await _service.GetByMallIdAndAccountIds(mallId, shopAccountIds, ApplyChannelType.AllInSharing);
            var shopAccountList = await _service.GetByAccountIds(mallId, shopAccountIds);
            foreach (var shopAccountId in shopAccountIds)
            {
                var shopApplyRecord = shopApplyRecordList.FirstOrDefault(x => x.ShopAccountId == shopAccountId);
                var shopAccount = shopAccountList.FirstOrDefault(x => x.ID == shopAccountId);
                string mchId = dict[shopAccountId];
                if (shopApplyRecord != null && shopApplyRecord.ChannelMerchantNum == mchId)
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(mchId))
                {
                    if (shopApplyRecord == null)
                    {
                        continue;
                    }
                    await _service.DelShopApplyRecordById(shopApplyRecord.ID);
                    continue;
                }
                await _service.InsertOrUpdateShopApplyRecord(mallId, shopAccountId, dict[shopAccountId], shopApplyRecord?.ApplyMentStatus ?? ApplyMentStatus.ApplyFinished, Identity.CMSUser.ID, Identity.CMSUser.Name, shopAccount, shopApplyRecord);
            }

            res.Code = 1;
            return Json(res);
        }
        #endregion

    }
}
