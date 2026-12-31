using Mc.Mall.Enum;
using Mc.MPUserIdentity.Enum;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Models.AccountConfig;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Mc.PayCenter.Service.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using EnumExt = Mc.PayCenter.Enum.EnumExt;

namespace Mc.PayCenter.MP.Controllers
{
    public class MallAppConfigController : BaseController
    {
        static AccountRouteConfigService _service = GlobalAppContext.ServiceProvider.GetRequiredService<AccountRouteConfigService>();
        static AppAccountService _appService = AppAccountService.Instance;
        static RouteConfigService _routeService = GlobalAppContext.ServiceProvider.GetRequiredService<RouteConfigService>();
        static SPMallService _mallService = GlobalAppContext.ServiceProvider.GetRequiredService<SPMallService>();
        static PayAccountService _accountService = GlobalAppContext.ServiceProvider.GetRequiredService<PayAccountService>();

        static MallSpecialChannelService _channelService = new MallSpecialChannelService();
        static PayChannelService _payChannelService = new PayChannelService();
        // GET: MallAppConfig
        public async Task<ActionResult> List()
        {
            ViewBag.AppList = await _appService.GetAll();
            if (Identity.CMSUser.IdentityType == CMSUserType.InnerUser)
                ViewBag.MallList = _mallService.GetAll();
            else
                ViewBag.MallList = _mallService.GetMallListByIDList(Identity.CMSUser.MallIDList);
            ViewBag.AccountTypeDic = await AccountTypeDic();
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

        public async Task<ActionResult> AccountSelect(long ruleId, string idFormat = "", long mallId = 0, int appid = 0)
        {
            ViewBag.AccountId = idFormat;
            ViewBag.AccountId = idFormat;
            ViewBag.RuleId = ruleId;
            if (ruleId < 0)
            {
                var type = (AccountType)Math.Abs(ruleId);
                var data = await _accountService.GetByType(type, mallId, appid);
                ViewBag.Name = EnumExt.Description(type);
                ViewBag.AccountType = type;
                return View(data);
            }
            ViewBag.AccountType = AccountType.Customer;
            ViewBag.Name = EnumExt.Description(AccountType.Customer);
            var list = await _accountService.GetByMallIdAppIdAccountType(mallId, appid, AccountType.Customer);
            return View(list);

        }

        public async Task<ActionResult> Add(string id = "")
        {
            ViewBag.AppList = await _appService.GetAll();
            ViewBag.AppList = await _appService.GetAll();
            if (Identity.CMSUser.IdentityType == CMSUserType.InnerUser)
                ViewBag.MallList = _mallService.GetAll();
            else
                ViewBag.MallList = _mallService.GetMallListByIDList(Identity.CMSUser.MallIDList);
            AccountRouteConfig config = (await _service.GetById(id)) ?? new AccountRouteConfig();
            if (!string.IsNullOrEmpty(id))
                ViewBag.AccountTypeDic = await AccountTypeDic(config.AppId);
            return View(config);
        }
        [HttpPost]
        public async Task<ActionResult> Add(MallAppConfigModel model)
        {
            try
            {
                if (model.RuleId > 0)
                {
                    var rules = await GlobalAppContext.ServiceProvider.GetRequiredService<RouteConfigService>().GetAll(model.AppId);
                    if (rules != null && rules.Count > 0)
                    {
                        var routeRule = rules.FirstOrDefault();
                        model.RuleId = routeRule.ID;
                        model.RuleName = routeRule.RuleName;
                    }
                }
                var config = model.ToConfig();
                config.UpdateTime = DateTime.Now;
                config.UpdaorUserId = Identity.CMSUser.ID;
                config.Updator = Identity.CMSUser.NickName;
                await _service.SaveConfig(config);
                return Json(new { Code = 1, Message = "Ok" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = -1, Message = ex.Message });
            }
        }

        /// <summary>
        /// 更新小程序免密数据的方法
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult> UpdateNoSecInMini()
        {
            await _service.UpdateNoSecAccountInMini();
            return Content("Success");
        }

        [HttpPost]
        public async Task<ActionResult> Remove(string id)
        {
            try
            {
                await _service.Remove(id);
                return Json(new { Code = 1, Message = "Ok" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = -1, Message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetAccountType(int appid)
        {
            try
            {
                var dic = await AccountTypeDic(appid);
                var list = dic.Select(a => new { Id = a.Key, Name = a.Value }).ToList();
                return Json(new { Code = 1, Message = "ok", Data = list });
            }
            catch (Exception ex)
            {
                return Json(new { Code = -1, Message = ex.Message });
            }
        }

        public async Task<ActionResult> SelectChannels(long mallId, int appId, int ruleId = 0)
        {
            var id = "";
            AccountRouteConfig config = new AccountRouteConfig();
            if (ruleId > 0)
            {
                id = $"{mallId}_{appId}_{(int)AccountType.Customer}";
                config = await _service.GetById(id);
            }
            if (config == null || string.IsNullOrEmpty(config.ID))
            {
                id = $"{mallId}_{appId}";
                config = await _service.GetById(id);
            }
            var plats = await _payChannelService.GetAllPlatforms();
            var payGroups = await _payChannelService.GetGroups(mallId, appId);
            //根据平台及支付组生成初始可选列表
            var list = plats.Select(plat => new ChannelGroupInfo
            {
                PlatEnum = plat.EnumValue,
                PlatName = plat.DisplayName,
                GroupSelects = payGroups.Where(a => a.AllowPaltforms != null&& a.AllowPaltforms.Contains(plat.EnumValue))
                 .Select(a => new GroupSelect
                 {
                     GroupId = a.ID,
                     GroupName = a.GroupName,
                     Selected = false
                 }).ToList(),
            }).ToList();
            if (config != null && !string.IsNullOrEmpty(config.ID))
            {
                //如果已允许的支付组为空，则从老数据中生成
                if (config.AllowGroups == null || !config.AllowGroups.Any(a => a.GroupSelects.Count > 0))
                {
                    config.AllowGroups = list;
                    var payChannels = await _payChannelService.GetAllChannelInfos();
                    //如果微信渠道为空，则为第一版本的数据
                    if (config.WechatChannels == null)
                    {
                        foreach (var group in config.AllowGroups)
                        {
                            SetSelected(group, config.Channels, payChannels);
                        }
                    }
                    else
                    {
                        SetSelected(config.AllowGroups.FirstOrDefault(a => a.PlatEnum == (int)DataSource.AliPay), config.AliChannels, payChannels);
                        SetSelected(config.AllowGroups.FirstOrDefault(a => a.PlatEnum == (int)DataSource.Web), config.WebChannels, payChannels);
                        SetSelected(config.AllowGroups.FirstOrDefault(a => a.PlatEnum == (int)DataSource.Weixin), config.WechatChannels, payChannels);
                        SetSelected(config.AllowGroups.FirstOrDefault(a => a.PlatEnum == (int)DataSource.IOS), config.AppChannels, payChannels);
                    }
                }
                SetSelected(list, config.AllowGroups);
            }

            return View(list);
        }

        void SetSelected(List<ChannelSelect> selects, List<int> channels)
        {
            selects.ForEach(a =>
            {
                if (channels.Contains(a.Extend.Channel))
                    a.Selected = true;
            });
        }

        void SetSelected(ChannelGroupInfo group, List<PayChannel> channels, List<PayChannelInfo> infos)
        {
            if (channels == null)
                return;
            group.GroupSelects.ForEach(a =>
            {
                var groupChannels = infos.Where(x => x.GroupId == a.GroupId);
                if (channels.Any(c => groupChannels.Any(y => y.EnumValue == (int)c)))
                    a.Selected = true;
            });
        }

        void SetSelected(List<ChannelGroupInfo> groups, List<ChannelGroupInfo> configGroups)
        {
            foreach (var group in groups)
            {
                var configGroup = configGroups.FirstOrDefault(x => x.PlatEnum == group.PlatEnum);
                group.GroupSelects.ForEach(a =>
                {
                    if (configGroup?.GroupSelects?.Any(x => x.GroupId == a.GroupId && x.Selected) == true)
                        a.Selected = true;
                });
            }

        }

        //async Task<AccountRouteConfig> GetConfig(string id)
        //{
        //    AccountRouteConfig config = null;
        //    if (!string.IsNullOrEmpty(id))
        //    {
        //        config = await _service.GetById(id);
        //    }
        //    if (config == null)
        //    {
        //        config = new AccountRouteConfig
        //        {
        //            CreateTime = DateTime.Now,
        //            CreateUserId = Identity.CMSUser.ID,
        //            Creator = Identity.CMSUser.NickName
        //        };
        //    }
        //    else
        //    {
        //        if (config.WebChannels == null)
        //        {
        //            var webChannels = PayChanelAll.GetPublicChannelsByDataSource(DataSource.Web).Select(a => a.Channel);
        //            var appChannels = PayChanelAll.GetPublicChannelsByDataSource(DataSource.Android).Select(a => a.Channel);
        //            var weiXinChannels = PayChanelAll.GetPublicChannelsByDataSource(DataSource.Weixin).Select(a => a.Channel);
        //            var aliChannels = PayChanelAll.GetPublicChannelsByDataSource(DataSource.AliPay).Select(a => a.Channel);
        //            config.WebChannels = webChannels.Intersect(config.Channels).ToList();
        //            config.AppChannels = appChannels.Intersect(config.Channels).ToList();
        //            config.WechatChannels = weiXinChannels.Intersect(config.Channels).ToList();
        //            config.AliChannels = aliChannels.Intersect(config.Channels).ToList();
        //        }
        //    }
        //    config.AppChannels = config.AppChannels ?? new List<PayChannel>();
        //    config.WechatChannels = config.WechatChannels ?? new List<PayChannel>();
        //    config.WebChannels = config.WebChannels ?? new List<PayChannel>();
        //    config.AliChannels = config.AliChannels ?? new List<PayChannel>();
        //    return config;
        //}
    }
}