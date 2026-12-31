using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Data.MongoRepositorys.PayChannels;
using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Service
{
    [DependencyIoc(typeof(IPayChannelService))]
    public class PayChannelService : IPayChannelService
    {
        private readonly IUrlRouteConfigRepository urlRouteConfigRepository;
        private readonly IPayChannelRepository payChannelRepository;
        private readonly IChannelParamsConfigRepository channelParamsConfigRepository;
        private readonly IPayGroupRepository payGroupRepository;

        public PayChannelService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            urlRouteConfigRepository = ObjectFactory.GetInstance<IUrlRouteConfigRepository>(_services);
            payChannelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);
            channelParamsConfigRepository = ObjectFactory.GetInstance<IChannelParamsConfigRepository>(_services);
            payGroupRepository = ObjectFactory.GetInstance<IPayGroupRepository>(_services);
        }

        /// <summary>
        /// 获取支付渠道的urlRoute
        /// </summary>
        /// <param name="channelId"></param>
        /// <returns></returns>
        public async Task<UrlRouteConfig> GetUrlRouteConfig(int channelId)
        {
            return await urlRouteConfigRepository.GetUrlRouteConfig(channelId);
        }

        /// <summary>
        /// 获取支付渠道基础配置
        /// </summary>
        /// <param name="channelId"></param>
        /// <returns></returns>
        public async Task<PayChannelInfo> GetPayChannelInfo(int channelId)
        {
            return await payChannelRepository.GetByEnum(channelId);
        }

        /// <summary>
        /// 获取支付渠道参数配置
        /// </summary>
        /// <param name="channelId"></param>
        /// <returns></returns>
        public async Task<GetChannelConfigResponse> GetChannelParamsConfig(GetChannelConfigRequest request)
        {
            if (request == null)
            {
                throw new Exception();//todo替换exception
            }
            GetChannelConfigResponse result = new GetChannelConfigResponse()
            {
                UseNewExcuteType = true
            };
            ChannelParamsConfig paramsConfig = await channelParamsConfigRepository.GetChannelParamsConfig(request.ChannelId);
            if (paramsConfig == null)
            {
                result.UseNewExcuteType = false;
                return result;
            }
            result.ClientParamsExecuteType = (int)paramsConfig.ClientParamsExecuteType;
            return result;
        }


        /// <summary>
        /// 查询支持的支付渠道列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<GetPayChannelSupportListResponse>> GetPayChannelSupportList(GetPayChannelSupportListRequest request)
        {
            PayResponse<GetPayChannelSupportListResponse> result = new PayResponse<GetPayChannelSupportListResponse>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new GetPayChannelSupportListResponse()
            };
            List<PayChannelInfo> channels = null;
            if (request.MallId>0)
            {
                var groups = await payGroupRepository.GetByMallId(request.MallId, 0);
                var gids = groups.Select(a => a.ID).ToList();
                channels = await payChannelRepository.GetByGroupIds(gids);
            }
            else
            {
                channels = await payChannelRepository.GetListAsync(null);
            }

            if (channels != null && channels.Count > 0)
            {
                result.Data.PayChannelList = new List<SupportPayChannelEntity>();
                foreach (var channelInfo in channels)
                {
                    result.Data.PayChannelList.Add(
                        new SupportPayChannelEntity()
                        {
                            IconUrl = channelInfo.IconUrl,
                            Channel = channelInfo.EnumValue,
                            ChannelName = channelInfo.DetailName,
                            EnName = channelInfo.EnName
                        });
                }
            }
            return result;
        }
    }
}
