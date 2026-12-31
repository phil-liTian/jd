using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Repository.PayChannels;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service
{
    public class PayChannelService
    {
        static readonly AppPlatformRepository PlatformRepository = new AppPlatformRepository();
        static readonly PayChannelGroupRepository ChannelGroupRepository = new PayChannelGroupRepository();
        static readonly ChannelInfoRepository ChannelRepo = new ChannelInfoRepository();
        static readonly MallChannelConfigRepository ConfigRepo = new MallChannelConfigRepository();
        static readonly SPMallService MallService = new SPMallService();
        static readonly UrlRouteConfigRepository urlRouteRepository = GlobalAppContext.ServiceProvider.GetRequiredService<UrlRouteConfigRepository>();
        static readonly ChannelParamsConfigRepository channelParamsConfigRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ChannelParamsConfigRepository>();

        public Task<AppPlatform> GetPlatForm(int id)
        {
            return PlatformRepository.GetById(id);
        }

        public Task<List<AppPlatform>> GetAllPlatforms()
        {
            return PlatformRepository.GetListAsync();
        }
        public Task<List<PayChannelGroup>> GetAllGroup()
        {
            return ChannelGroupRepository.GetListAsync();
        }

        /// <summary>
        /// 获取urlRoute的配置
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<UrlRouteConfig> GetUrlRouteConfig(string channel)
        {
            return await urlRouteRepository.GetAsync(l => l.Channel == channel);
        }

        /// <summary>
        /// 添加urlroute配置
        /// </summary>
        /// <param name="urlRouteConfig"></param>
        /// <returns></returns>
        public async Task SaveUrlRouteConfig(UrlRouteConfig urlRouteConfig)
        {
            if (urlRouteConfig.ID == 0)
            {
                await urlRouteRepository.InsertAsync(urlRouteConfig);
                return;
            }
            await urlRouteRepository.UpdateOneAsync(l => l.ID == urlRouteConfig.ID, urlRouteConfig);
        }

        /// <summary>
        /// 获取渠道参数配置
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<ChannelParamsConfig> GetChannelParamsConfig(string channel)
        {
            return await channelParamsConfigRepository.GetAsync(l => l.Channel == channel);
        }

        /// <summary>
        /// 获取所有的渠道参数配置
        /// </summary>
        /// <returns></returns>
        public async Task<List<ChannelParamsConfig>> GetAllChannelParamsConfig()
        {
            return await channelParamsConfigRepository.GetListAsync();
        }

        /// <summary>
        /// 保存参数结构配置
        /// </summary>
        /// <param name="channelParamsConfig"></param>
        /// <returns></returns>
        public async Task SaveChannelParamsConfig(ChannelParamsConfig channelParamsConfig)
        {
            if (channelParamsConfig.ID == 0)
            {

                await channelParamsConfigRepository.InsertAsync(channelParamsConfig);
                return;
            }
            await channelParamsConfigRepository.UpdateOneAsync(l => l.ID == channelParamsConfig.ID, channelParamsConfig);
        }


        public Task<List<PayChannelGroup>> GetGroups(long mallid, int appid)
        {
            return ChannelGroupRepository.GetGroupsByMallId(mallid, appid);
        }

        public Task UpdatePlatform(AppPlatform platform)
        {
            return PlatformRepository.InsertOrUpdate(platform);
        }

        public Task<PayChannelGroup> GetGroup(int id)
        {
            return ChannelGroupRepository.GetById(id);
        }

        public Task UpdateGroup(PayChannelGroup group)
        {
            return ChannelGroupRepository.UpdateGroup(group);
        }

        public Task<PayChannelInfo> GetChannelInfo(long id)
        {
            return ChannelRepo.GetAsync(id);
        }
        public Task<List<PayChannelInfo>> GetChannelByGids(IEnumerable<int> gids)
        {
            return ChannelRepo.GetByGids(gids);
        }
        public Task<List<PayChannelInfo>> GetAllChannelInfos()
        {
            return ChannelRepo.GetListAsync();
        }

        public Task UpdateChannelInfo(PayChannelInfo info)
        {
            return ChannelRepo.UpdateChannelInfo(info);
        }

        public async Task<List<PayChannelInfo>> GetReNameableChannels(long mallId)
        {
            var groups = await ChannelGroupRepository.GetGroupsByMallId(mallId);
            var gids = groups.Select(a => a.ID);
            return await ChannelRepo.GetRenameableChannelsByGroupIds(gids);
        }

        public Task<MallChannelConfig> GetMallChannelConfig(string id)
        {
            return ConfigRepo.GetAsync(id);
        }

        public async Task UpdateMallChannelConfig(MallChannelConfig config)
        {
            var channel = await ChannelRepo.GetByEnum(config.Channel);
            if (string.IsNullOrEmpty(config.MallName))
                config.MallName = MallService.GetMallByID(config.MallId)?.Name;
            if (string.IsNullOrEmpty(config.ChannelName))
                config.ChannelName = channel.DetailName;
            if (string.IsNullOrEmpty(config.ID))
                config.ID = $"{config.MallId}_{config.Channel}";
            if (!channel.ReIconabled)
                config.IconUrl = channel.IconUrl;
            if (!channel.ReNameabled)
                config.DisplayName = channel.DisplayName;
            await ConfigRepo.UpdateOneAsync(a => a.ID == config.ID, config, true);
        }

        public Task<Tuple<List<MallChannelConfig>, long>> GetMallChannels(long mallId, int pageIndex, int pageSize)
        {
            return ConfigRepo.GetPage(mallId, pageSize, pageIndex);
        }

        public Task DeleteMallChannel(string id)
        {
            return ConfigRepo.DeleteOneAsync(id);
        }

        /// <summary>
        /// 获取平台型支付渠道组
        /// </summary>
        /// <returns></returns>
        public Task<List<PayChannelGroup>> GetPlatformPayChannelGroup()
        {
            return ChannelGroupRepository.GetListAsync();
        }

        /// <summary>
        /// 刷支付渠道组数据
        /// </summary>
        /// <returns></returns>
        public async Task<string> SetPayChannelGroupDoBrush()
        {
            int updateCount = 0;
            var payChannelGroups = await ChannelGroupRepository.GetListAsync();
            if (payChannelGroups != null && payChannelGroups.Count > 0)
            {
                foreach (var payChannelGroup in payChannelGroups)
                {
                    payChannelGroup.AppRangeType = Enum.AppRangeType.All;
                    await ChannelGroupRepository.UpdateAppRangeType(payChannelGroup);
                    updateCount++;
                }
            }
            return $"执行刷{updateCount}条记录";
        }

    }
}
