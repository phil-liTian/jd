using Mc.MPUserIdentity.Enum;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Entity.PlatformAccountConfig;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Mc.PayCenter.Service.PayAccountConfig;
using Mc.PayCenter.Service.WxBusiness;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Encrypt;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace Mc.PayCenter.MP.Controllers
{
    public class ShopPayAccountController : BaseController
    {

        PayAccountService _service = GlobalAppContext.ServiceProvider.GetRequiredService<PayAccountService>();
        PlatformAccountService _platformService = GlobalAppContext.ServiceProvider.GetRequiredService<PlatformAccountService>();
        static CreateApplyMentOrderTaskService _applyMentOrderTaskService = GlobalAppContext.ServiceProvider.GetRequiredService<CreateApplyMentOrderTaskService>();

        //商户支付账号Service
        ShopPayAccountService _shopPayAccountService = GlobalAppContext.ServiceProvider.GetRequiredService<ShopPayAccountService>();

        // GET: ShopPayAccount
        public ActionResult Index()
        {
            return View();
        }


        public async Task<ActionResult> List()
        {
            if (Identity.CMSUser == null)
            {
                //throw new Exception("账号未登录");
                throw new McPayMpException(ResponseCode.AccountIsNotLogin.Description());
            }

            if (Identity.CMSUser.IdentityType == CMSUserType.ShopUser)
            {
                ViewBag.IdType = "Shop";
                long shopId = Identity.CMSUser.ShopIDList.FirstOrDefault();
                if (shopId <= 0)
                {
                    ViewBag.ShopPayAccount = new ShopPayAccount();
                }
                else
                {
                    ViewBag.Account = await _service.GetNormalShopPayAccountByShopId(shopId);
                    ViewBag.CurrentMallId = Identity.CMSUser.MallIDList.FirstOrDefault();
                    ViewBag.ShopName = Identity.CMSUser.ShopName;
                }
            }
            else
            {
                //throw new Exception("没有此权限");
                throw new McPayMpException(ResponseCode.NotHasAuthorization);
            }
            return View();
        }
        /// <summary>
        /// 编辑商户进件页面
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<ActionResult> Add(long accountId = 0)
        {
            if (Identity.CMSUser == null)
            {
                //throw new Exception("账号未登录");
                throw new McPayMpException(ResponseCode.NotHasAuthorization);

            }
            if (Identity.CMSUser.IdentityType != CMSUserType.ShopUser)
            {
                //throw new Exception("没有此权限");
                throw new McPayMpException(ResponseCode.NotHasAuthorization);
            }
            if (accountId <= 0)
            {
                //throw new Exception("参数有误");
                throw new McPayMpException(ResponseCode.ParameterError);
            }
            //获取商户支付账号
            var account = await _shopPayAccountService.MallGetNormalShopAccountById(accountId);
            if (account == null||account.ShopStatus!= Enum.ShopPayAccount.ShopState.Normal)
            {
                //throw new Exception("商户账号不存在或者商户支付账号异常");
                throw new McPayMpException(ResponseCode.ShopPayAccountIsNotExist);
            }

            if (account.ShopID != Identity.ShopID)
            {
                //throw new Exception("用户身份不匹配");
                throw new McPayMpException(ResponseCode.ShopPayAccountIsNotExist);
            }
            if (account.MallId <= 0 || account.MallId != Identity.MallID)
            {
                //throw new Exception("商户所属商场有误");
                throw new McPayMpException(ResponseCode.ShopIsNotMatchMall);
            }

            PlatformAccount platformAccount = await _platformService.GetPlatformAccountByMallIdAndType(account.MallId, ApplyCategories.WxBusiness);
            if (platformAccount == null || platformAccount.ID <= 0 || platformAccount.Status != Enum.PlatformAccount.AccountState.Enabled || platformAccount.BusinessType== ApplyCategories.WxBusinessCircle)
            {
                //throw new Exception("商户支付账号绑定电商平台账号失败");
                throw new McPayMpException(ResponseCode.MallIsNotBind);
            }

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
            catch (Exception ex)
            {
                //throw new Exception("证书和证书密码不匹配");
                throw new McPayMpException(ResponseCode.CertificateAndPasswordIsNotMatch);
            }

            var applyMentInfo = await _service.GetInfoByShopAccountId(account.ID);
            if (applyMentInfo != null && applyMentInfo.ID > 0)
            {
                ViewBag.LinkUrl = applyMentInfo.StoreUrl;
                ViewBag.MerchantName = applyMentInfo.StoreName;
                if (applyMentInfo.AccountType != MerchantAccountType.Shop)
                {
                    //throw new Exception("进件类型错误");
                    throw new McPayMpException(ResponseCode.ApplyMentTypeIsError);
                }
            }
            else
            {
                ViewBag.MerchantName = account.ShopName;
                ViewBag.LinkUrl = WebConfig.Site_CClient + "shopping/" + account.MallId + "/product/list?shopID=" + account.ShopID;
            }
            ViewBag.AccountDesc = "商户";
            ViewBag.AccountType = "1";
            //进件工单
            var applyMentOrder = await _service.GetShopApplyMentOrderByShopAccountId(account.ID);
            ViewBag.ApplyMentOrder = applyMentOrder;
            ViewBag.ApplyMentInfo = applyMentInfo;
            ViewBag.Account = account;
            ViewBag.CurrenMallId = Identity.MallID;
            return View();
        }



        [HttpPost]
        public async Task<JsonResult> DoAddApplyMentInfo(string formData, int initVersion, bool isSubmit)
        {
            var flag = true;
            string errMsg = "保存成功";
            if (Identity.CMSUser == null)
            {
                //throw new Exception("账号未登录");
                throw new McPayMpException(ResponseCode.AccountIsNotLogin);
            }
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    formData = WebUtility.UrlDecode(formData);
                    var applyMentsInfo = JsonConvert.DeserializeObject<ShopApplyMentsInfo>(formData);
                    //进件验证
                    #region  进件验证

                    if (applyMentsInfo.AccountType != MerchantAccountType.Shop)
                    {
                        //throw new Exception("进件类型错误");
                        throw new McPayMpException(ResponseCode.ApplyMentTypeIsError);
                    }

                    if (applyMentsInfo.AccountId <= 0)
                    {
                        //throw new Exception("进件信息有误");
                        throw new McPayMpException(ResponseCode.ApplyMentInfoIsError);
                    }

                    if (applyMentsInfo.ID > 0)
                    {
                        var primaryInfo = await _service.GetShopApplyMentInfo(applyMentsInfo.ID);
                        if (primaryInfo == null)
                        {
                            //throw new Exception("该进件信息不存在");
                            throw new McPayMpException(ResponseCode.ApplyMentInfoNotFound);
                        }
                        if (primaryInfo.Version != initVersion)
                        {
                            //throw new Exception("该进件信息已变更，请刷新页面");
                            throw new McPayMpException(ResponseCode.ApplyMentInfoIsChangedPleaseRefresh);
                        }
                    }
                    else
                    {
                        var primaryInfo = await _service.GetInfoByShopAccountId(applyMentsInfo.AccountId);
                        if (primaryInfo != null)
                        {
                            //throw new Exception("该进件信息已变更，请刷新页面");
                            throw new McPayMpException(ResponseCode.ApplyMentInfoIsChangedPleaseRefresh);
                        }
                    }

                    #endregion

                    Dictionary<long, string> dic = null;
                    #region 绑定验证

                    //获取商户账号
                    var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountById(applyMentsInfo.AccountId);
                    if (shopAccount == null || shopAccount.ShopStatus != Enum.ShopPayAccount.ShopState.Normal)
                    {
                        //throw new Exception("商户账号不存在或者商户支付账号异常");
                        throw new McPayMpException(ResponseCode.ShopPayAccountIsNotExist);
                    }

                    if (shopAccount.MallId <= 0 || shopAccount.MallId != Identity.MallID)
                    {
                        //throw new Exception("商户所属商场有误");
                        throw new McPayMpException(ResponseCode.ShopIsNotMatchMall);
                    }

                    PlatformAccount platformAccount = await _platformService.GetPlatformAccountByMallIdAndType(applyMentsInfo.MallId, ApplyCategories.WxBusiness);
                    if (platformAccount == null || platformAccount.ID <= 0 || platformAccount.Status != Enum.PlatformAccount.AccountState.Enabled || platformAccount.BusinessType== ApplyCategories.WxBusinessCircle)
                    {
                        //商场尚未开通进件功能，请联系项目服务人员
                        throw new McPayMpException(ResponseCode.MallIsNotOpenApplyMent);
                    }
                    //获取进件工单
                    var applyMentOrder = await _service.GetShopApplyMentOrderByShopAccountId(shopAccount.ID);
                    if (applyMentOrder == null || applyMentOrder.WxMerchantState == MerchantState.Frozen || applyMentOrder.WxMerchantState == MerchantState.Rejected)
                    {
                        
                        //保存商户信息
                        shopAccount.ShopName = applyMentsInfo.StoreName;
                        shopAccount.PlatformAccountID = platformAccount.ID;
                        await _shopPayAccountService.SaveShopAccount(shopAccount);
                        //创建进件记录
                        ShopApplyRecord record = new ShopApplyRecord
                        {
                            MallId = shopAccount.MallId,
                            ShopAccountId = shopAccount.ID,
                            ShopId = applyMentsInfo.ShopId,
                            ApplyMentStatus = isSubmit ? ApplyMentStatus.Applying : ApplyMentStatus.WaitApply,
                            ShopShortName = applyMentsInfo.ShopShortName,
                            OrganizationType = (int)applyMentsInfo.OrganizationType,
                            ApplyChannel = ApplyChannelType.WxPayNew,
                            UpdateTime = DateTime.Now,
                            UpdatorId = Identity.CMSUser.ID,
                            Updator = Identity.CMSUser.Name,
                            ID = $"{shopAccount.ID}_{(int)ApplyChannelType.WxPayNew}"
                        };
                        await _shopPayAccountService.UpdateChannelApplyRecord(record);
                    }

                    #endregion
                    if (applyMentsInfo.ID > 0)//编辑
                    {
                        applyMentsInfo.UpdatorId = Identity.CMSUser.UpdatorID;
                        applyMentsInfo.Updator = Identity.CMSUser.Name;//修改人
                        applyMentsInfo.UpdateTime = DateTime.Now;
                        applyMentsInfo.ApplyMentChannel = ApplyMentChannel.WeiXin;

                        if (applyMentOrder != null)
                        {
                            if (applyMentOrder.WxMerchantState == MerchantState.Finish)
                            {
                                if (isSubmit)
                                {
                                    var res = await Mc.PayCenter.Client.PayService.Instance.ModifySettlementInfoAsync(new Protocol.ModifySettleMentRequest
                                    {
                                        ShopAccountId = applyMentOrder.ShopAccountId,
                                        MallId = shopAccount.MallId,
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
                                if (applyMentOrder.WxMerchantState != MerchantState.Frozen && applyMentOrder.WxMerchantState != MerchantState.Rejected)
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
                        applyMentsInfo.AccountId = shopAccount.ID;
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
        /// 获取单个商户进件工单
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> ApplyMentOrderList(long accountId = 0)
        {

            if (Identity.CMSUser == null)
            {
                //throw new Exception("账号未登录");
                throw new McPayMpException(ResponseCode.AccountIsNotLogin);
            }
            if (Identity.CMSUser.IdentityType != CMSUserType.ShopUser)
            {
                //throw new Exception("没有此权限");
                throw new McPayMpException(ResponseCode.AccountIsNotLogin);
            }
            if (accountId <= 0)
            {
                //throw new Exception("参数有误");
                throw new McPayMpException(ResponseCode.ParameterError);
            }

            //获取商户账号
            var account = await _shopPayAccountService.MallGetNormalShopAccountById(accountId);
            if (account == null || account.ShopStatus != Enum.ShopPayAccount.ShopState.Normal)
            {
                //throw new Exception("商户账号不存在或者商户支付账号异常");
                throw new McPayMpException(ResponseCode.ShopPayAccountIsNotExist);
            }

            if (account.ShopID != Identity.ShopID)
            {
                //throw new Exception("用户身份不匹配");
                throw new McPayMpException(ResponseCode.UserIdentitiesIsNotMatch);
            }
            ViewBag.AccountId = accountId;
            ViewBag.CurrentMallId = account.MallId;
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
        public async Task<ActionResult> ApplyMentOrderListView(long mallId,long shopAccountId, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tupleItem = await _service.GetSingleShopApplyMentOrderPage(mallId, shopAccountId, pageIndex, pageSize);
            var list = tupleItem.Item1;
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }
    }
}