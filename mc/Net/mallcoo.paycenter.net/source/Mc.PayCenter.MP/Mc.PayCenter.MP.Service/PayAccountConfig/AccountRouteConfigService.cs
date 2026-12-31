using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository.PayAccountConfig;
using Mc.PayCenter.Repository.PayChannels;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;
using System.Text;

namespace Mc.PayCenter.Service.PayAccountConfig
{

    [DependencyIoc(typeof(AccountRouteConfigService))]
    public class AccountRouteConfigService
    {
        static AccountRouteConfigRepository _repository = GlobalAppContext.ServiceProvider.GetRequiredService<AccountRouteConfigRepository>();
        static AccountRouteRuleRepoisotry _ruleRepoisotry = GlobalAppContext.ServiceProvider.GetRequiredService<AccountRouteRuleRepoisotry>();
        static PayChannelGroupRepository _groupRepoisotry = GlobalAppContext.ServiceProvider.GetRequiredService<PayChannelGroupRepository>();
        static AccountRouteConfigService _instance;

        public static AccountRouteConfigService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (typeof(AccountRouteConfigService))
                        _instance = new AccountRouteConfigService();
                }
                return _instance;
            }
        }
        public async Task<Tuple<List<Entity.PayAccountConfig.AccountRouteConfig>, long>> GetPage(IEnumerable<long> mallList, AccountType accountType,
          long mallId, long projectId, long ruleid, int appid, int pageIndex, int pageSize)
        {
            return await _repository.GetPage(mallList, accountType, mallId, projectId, ruleid, appid, pageIndex, pageSize);
        }

        public async Task SaveConfig(AccountRouteConfig config)
        {
            if (config.AccountType == AccountType.Customer)
                await GeneraterIdFormat(config);
            await _repository.UpdateOneAsync(a => a.ID == config.ID, config, true);
        }


        /// <summary>
        /// 刷数据的方法
        /// </summary>
        /// <returns></returns>
        public async Task UpdateNoSecAccountInMini()
        {

            var routes = await _repository.GetListAsync(l => l.AppId == 3);
            foreach (var route in routes)
            {
                bool flag = false;
                if (route.AllowGroups.Any(l => l.PlatEnum == 10))
                {
                    var groupSelects = route.AllowGroups.First(l => l.PlatEnum == 10).GroupSelects;
                    //如果小程序支付添加了，就添加小程序免密支付
                    if (groupSelects != null && groupSelects.Count() > 0 && groupSelects.Any(l => l.GroupId == 10 && l.Selected))//11 10
                    {
                        //没有元素就新增
                        if (groupSelects.Any(l => l.GroupId == 9))//10 9
                        {
                            groupSelects.First(l => l.GroupId == 9).Selected = true;//10 9
                            flag = true;
                        }
                        else
                        {
                            groupSelects.Add(new GroupSelect()
                            {
                                GroupId = 9,//10 9
                                GroupName = "微信免密",
                                Selected = true
                            });
                            flag = true;
                        }
                    }
                }
                if (flag)
                {
                    await SaveConfig(route);
                }
            }
        }

        public async Task<AccountRouteConfig> GetById(string id)
        {
            return await _repository.GetAsync(id);
        }

        public async Task Remove(string id)
        {
            await _repository.DeleteOneAsync(id);
        }

        private async Task GeneraterIdFormat(AccountRouteConfig config)
        {
            var rule = await _ruleRepoisotry.GetAsync(config.RuleId);
            if (rule != null)
            {
                var sb = new StringBuilder();
                sb.Append($"{config.MallId}_{config.AppId}_{rule.ID}_");
                foreach (var item in rule.Paramers)
                {
                    sb.Append(item.Key + "{" + item.Key + "}_");
                }
                config.IdFormat = sb.ToString().TrimEnd('_');
            }
        }

        /// <summary>
        /// 获取所有的账号路由数据
        /// </summary>
        /// <returns></returns>
        public Task<List<AccountRouteConfig>> GetGetAccountRoutes()
        {
            return _repository.GetAccountRoutes();
        }
    }
}
