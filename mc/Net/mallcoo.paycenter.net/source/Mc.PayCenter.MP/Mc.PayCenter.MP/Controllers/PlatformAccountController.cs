using Mc.MPUserIdentity.Enum;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Models.PlatformAccountConfig;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net;

namespace Mc.PayCenter.MP.Controllers
{
    [CheckPermission(PayCenterPermissionList.PlatformAccountEdit)]
    public class PlatformAccountController : BaseController
    {
        SPMallService _mallService = GlobalAppContext.ServiceProvider.GetRequiredService<SPMallService>();
        PlatformAccountService _platformService = GlobalAppContext.ServiceProvider.GetRequiredService<PlatformAccountService>();

        // GET: PlatformAccount
        public ActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// 电商平台账号列表
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> List()
        {
            if (Identity.CMSUser.IdentityType == CMSUserType.InnerUser)
                ViewBag.MallList = _mallService.GetAll();
            else
                ViewBag.MallList = _mallService.GetMallListByIDList(Identity.CMSUser.MallIDList);
            return View();
        }
        /// <summary>
        /// 数据
        /// </summary>
        /// <param name="model"></param>
        /// <param name="jsFunc">方法</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据多少</param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(PlatformAccountSearchModel model, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            List<long> mallList = null;
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser)
                mallList = Identity.CMSUser.MallIDList;
            var tupleItem = await _platformService.GetPage(model.Account, model.AccountName, model.Status, model.MallId, model.AppId, model.PlatformSubject, pageIndex, pageSize, model.BusinessType);
            var list = tupleItem.Item1;
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }
        /// <summary>
        /// 编辑电商平台账号
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActionResult> Add(long id = 0)
        {
            if (id > 0)
            {
                ViewBag.PlatformAccount = await _platformService.GetById(id);
                ViewBag.Title = "编辑电商平台账号";
            }
            else
            {
                ViewBag.PlatformAccount = null;
                ViewBag.Title = "新增电商平台账号";
            }
            return View();
        }
        /// <summary>
        /// 更新电商平台账号
        /// </summary>
        /// <param name="formData"></param>
        /// <param name="initVersion"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> DoAccountEdit(string formData, int initVersion)
        {
            try
            {
                formData = WebUtility.UrlDecode(formData);
                var model = JsonConvert.DeserializeObject<PlatformAccountAddModel>(formData);
                var account = model.ToConfig();

                if (account.ID > 0)
                {
                    account.UpdateTime = DateTime.Now;
                    account.Updator = Identity.CMSUser.Updator;
                    account.UpdatorId = Identity.CMSUser.UpdatorID;
                }
                else
                {
                    account.CreateTime = DateTime.Now;
                    account.Creator = Identity.CMSUser.Name;
                    account.CreateUserId = Identity.CMSUser.ID;
                }
                if (!string.IsNullOrEmpty(model.Certificate))
                {
                    account.Certificate = Convert.FromBase64String(model.Certificate);
                }

                if (model.IsUsePayPub && !string.IsNullOrEmpty(model.PlatformPayPublicKey))
                {
                    //sPublicKeyPEM= sPublicKeyPEM.Replace("-----BEGIN PUBLIC KEY-----", "").Replace("-----END PUBLIC KEY-----", "").Replace("\r", "").Replace("\n", "").Trim();
                    account.PlatformPayPublicKey = model.PlatformPayPublicKey.Replace("-----BEGIN PUBLIC KEY-----", "").Replace("-----END PUBLIC KEY-----", "").Replace("\r", "").Replace("\n", "").Trim();
                }
                if (account.ID > 0)
                {
                    await _platformService.SaveAccount(account, initVersion);
                }
                else
                {
                    await _platformService.InserAccount(account);
                }
                //插入获取支付平台证书
                if (account.ID > 0 && !string.IsNullOrEmpty(model.Certificate) && !string.IsNullOrEmpty(model.CertificatePwd))
                {
                    WxPayPlatformCertUpdateTask certTask = new WxPayPlatformCertUpdateTask
                    {
                        Interval = 15,
                        NextExeTime = DateTime.Now.AddSeconds(10),
                        PlatformAccountId = account.ID,
                        CreateTime = DateTime.Now,
                        RetryCount = 0
                    };
                    await _platformService.InsertWxPayPlatformCertTask(certTask);
                }

                return Json(new { Code = 1, Message = "ok" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 0, Message = ex.Message });
            }
        }
        //[CheckPermission(PayCenterPermissionList.PlatformAccountEdit)]
        [HttpPost]
        public async Task<ActionResult> Remove(long id)
        {
            try
            {
                await _platformService.Remove(id, Identity.CMSUser.Name, Identity.CMSUser.ID);
                return Json(new { Code = 1, Message = "ok" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 0, Message = ex.Message });
            }
        }

        /// <summary>
        /// 电商平台绑定appid配置
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> DoBindAppIdConfigEdit(AppIdConfigAddModel model)
        {

            if (model.AccountId <= 0)
            {
                return Json(new { Code = -1, Message = "参数错误" });
            }

            //获取电商平台账号
            var platformAccount = await _platformService.GetById(model.AccountId);
            if (platformAccount==null ||platformAccount.ID <= 0 || platformAccount.Status== Enum.PlatformAccount.AccountState.Deleted)
            {
                return Json(new { Code = -1, Message = "电商平台账号异常" });
            }

            var config = new AppIdBindConfig();
            config.AccountId = model.AccountId;
            config.CreateTime = DateTime.Now;
            config.Creator = Identity.CMSUser.Name;
            config.CreateUserId = Identity.CMSUser.CreatorID;
            config.UpdateTime = DateTime.Now;
            config.Updator = Identity.CMSUser.Name;
            config.UpdatorId = Identity.CMSUser.CreatorID;
            config.BindAppIdConfigList = new List<AppIdConfigInfo>();

            //小程序账号组的问题
            if (model.BindAppIdConfigList != null && model.BindAppIdConfigList.Count > 0)
            {
                AppIdConfigInfo appIdConfigInfo;
                List<long> mallIdList = new List<long>();
                //先做证书的处理
                foreach (var item in model.BindAppIdConfigList)
                {
                    appIdConfigInfo = new AppIdConfigInfo();
                    appIdConfigInfo.MallIdList = new List<long>();
                    appIdConfigInfo.MallIdList.AddRange(item.MallIdList);

                    appIdConfigInfo.AppId = item.AppId;
                    appIdConfigInfo.AppSecret = item.AppSecret;
                    appIdConfigInfo.PlatformType = item.PlatformType;
                    config.BindAppIdConfigList.Add(appIdConfigInfo);

                    foreach (var mallId in item.MallIdList)
                    {
                        if (!mallIdList.Contains(mallId))
                        {
                            mallIdList.Add(mallId);
                        }
                    }
                }
                //验证在其他账号中是否存在现在绑定的mallId
                var isExist = await _platformService.IsExistSameMallId(mallIdList, platformAccount);

                if (isExist)
                {
                    return Json(new { Code = -1, Message = "一个商场只能绑定在一个电商平台账号" });
                }
                else
                {
                    await _platformService.EditBindAppIdInfo(model.AccountId, mallIdList);
                    await _platformService.SaveAppIdConfig(config);
                }
            }
            else
            {
                return Json(new { Code = -1, Message = "没有添加数据" });
            }

            return Json(new { Code = 1, Message = "ok" });
        }

        /// <summary>
        /// 获取电商平台已绑定的appId页面
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<ActionResult> AppIdConfigListView(long accountId)
        {
            if (accountId <= 0)
            {
                return Json(new { Code = -1, Message = "参数错误" });
            }

            if (Identity.CMSUser.IdentityType == CMSUserType.InnerUser)
                ViewBag.MallList = _mallService.GetAll();
            else
                ViewBag.MallList = _mallService.GetMallListByIDList(Identity.CMSUser.MallIDList);
            var model = await _platformService.GetAppIdConfigListByAccountId(accountId);
            ViewBag.AppIdConfigInfo = model;
            ViewBag.AccountId = accountId;
            return View();
        }



        /// <summary>
        /// 获取appIdConfig列表
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetAppIdConfigList(long accountId)
        {
            AppIdConfigModelListResponse response = new AppIdConfigModelListResponse();
            response.Data = new List<AppIdConfigInfo>();
            var appIdConfigInfoList = new List<AppIdConfigInfo>();
            var result = await _platformService.GetAppIdConfigListByAccountId(accountId);

            if (result != null)
            {
                AppIdConfigInfo config;
                foreach (var item in result.BindAppIdConfigList)
                {
                    config = new AppIdConfigInfo();
                    config.MallIdList = new List<long>();
                    config.MallIdList.AddRange(item.MallIdList);
                    config.AppId = item.AppId;
                    config.AppSecret = item.AppSecret;
                    config.PlatformType = item.PlatformType;
                    appIdConfigInfoList.Add(config);
                }
            }
            response.Data = appIdConfigInfoList;
            response.Count = appIdConfigInfoList.Count;
            return Json(response);
        }
    }
}