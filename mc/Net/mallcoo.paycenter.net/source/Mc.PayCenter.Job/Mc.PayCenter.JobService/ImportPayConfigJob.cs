using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using Quartz;

namespace Mc.PayCenter.JobService
{
    [DisallowConcurrentExecution]
    public class ImportPayConfigJob:DistributeJob
    {
        readonly IAccountRouteConfigRepository _configRepository;
        readonly IPayChannelRepository _channelRepository;
        readonly IAppPlatformRepository _paltRepo;
        readonly IPayGroupRepository _groupRepo;

        public ImportPayConfigJob()
        {
            var _services = GlobalAppContext.ServicesCollection;
            _configRepository = ObjectFactory.GetInstance<IAccountRouteConfigRepository>(_services);
            _channelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);
            _groupRepo = ObjectFactory.GetInstance<IPayGroupRepository>(_services);
            _paltRepo = ObjectFactory.GetInstance<IAppPlatformRepository>(_services);
        }

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            var list = await _configRepository.GetListAsync(a=>a.AllowGroups==null);
            var plats = await _paltRepo.GetListAsync(a=>true);
            foreach (var config in list)
            {
                var payGroups = await _groupRepo.GetByMallId(config.MallId, config.AppId);
                //根据平台及支付组生成初始可选列表
                var groups = plats.Select(plat => new ChannelGroupInfo
                {
                    PlatEnum = plat.EnumValue,
                    PlatName = plat.DisplayName,
                    GroupSelects = payGroups.Where(a => a.AllowPaltforms.Contains(plat.EnumValue))
                     .Select(a => new GroupSelect
                     {
                         GroupId = a.ID,
                         GroupName = a.GroupName,
                         Selected = false
                     }).ToList(),
                }).ToList();
                config.AllowGroups = groups;
                var payChannels = await _channelRepository.GetListAsync(a=>true);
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
                await _configRepository.InsertOrUpdateAsync(config, false);
            }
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
    }
}
