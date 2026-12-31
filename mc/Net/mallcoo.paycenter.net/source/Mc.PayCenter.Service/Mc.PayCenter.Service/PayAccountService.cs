using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Data.MongoRepositorys.PayChannels;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.Util;
using MongoDB.Bson.Serialization;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Asn1.Ocsp;
using StackExchange.Redis;
using System.Collections.Generic;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 支付账户服务
    /// </summary>
    [DependencyIoc(typeof(IPayAccountService))]
    public class PayAccountService : IPayAccountService
    {
        readonly IAccountRouteConfigRepository _routeConfigRepository;
        readonly IRouteRuleRepository _routeRuleRepository;
        readonly IPayAccountConfigRepository _payAccountConfigRepository;
        readonly IPayAccountConfigExtRepository _payAccountConfigExtRepository;
        readonly IAccountRouteConfigRepository _accountRouteConfigRepository;
        readonly IPayAccountVersionRepository _payAccountVersionRepository;
        readonly IPaymentOrderRepository _orderRepository;
        readonly IPayOrderExtendRepository _orderExtendRepository;
        readonly IMallSpecialChannelRepository _mallSpecialChannelRepository;
        readonly IPayChannelRepository _channelRepository;
        readonly IMallChannelRepository _mallChannelRepository;
        readonly IPaySortRepository _paySortRepository;
        readonly ICombineOrderRepository _combineOrderRepository;
        readonly IShopAccountRepository shopAccountRepository;
        //商场支付渠道基础配置
        readonly IShopMallPayChannelConfigRepository _shopMallPayChannelConfigRep;
        /// <summary>
        /// 商户渠道支付账号
        /// </summary>
        protected readonly IShopChannelPayAccountConfigRepository _shopChannelPayAccountConfigRep;
        private readonly IChannelParamsConfigRepository channelParamsConfigRepository;

        readonly IPayGroupRepository _payGroupRepository;
        readonly IAppAccountRepository _appAccountRepository;
        readonly IServiceAccountRepository _serviceAccountRepository;

        public PayAccountService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _routeConfigRepository = ObjectFactory.GetInstance<IAccountRouteConfigRepository>(_services);
            _routeRuleRepository = ObjectFactory.GetInstance<IRouteRuleRepository>(_services);
            _payAccountConfigRepository = ObjectFactory.GetInstance<IPayAccountConfigRepository>(_services);
            _payAccountConfigExtRepository = ObjectFactory.GetInstance<IPayAccountConfigExtRepository>(_services);
            _accountRouteConfigRepository = ObjectFactory.GetInstance<IAccountRouteConfigRepository>(_services);
            _payAccountVersionRepository = ObjectFactory.GetInstance<IPayAccountVersionRepository>(_services);
            _orderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _orderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _mallSpecialChannelRepository = ObjectFactory.GetInstance<IMallSpecialChannelRepository>(_services);
            _channelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);
            _mallChannelRepository = ObjectFactory.GetInstance<IMallChannelRepository>(_services);
            _paySortRepository = ObjectFactory.GetInstance<IPaySortRepository>(_services);
            _combineOrderRepository = ObjectFactory.GetInstance<ICombineOrderRepository>(_services);
            shopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);
            _shopChannelPayAccountConfigRep = ObjectFactory.GetInstance<IShopChannelPayAccountConfigRepository>(_services);
            _shopMallPayChannelConfigRep = ObjectFactory.GetInstance<IShopMallPayChannelConfigRepository>(_services);
            channelParamsConfigRepository = ObjectFactory.GetInstance<IChannelParamsConfigRepository>(_services);

            _payGroupRepository = ObjectFactory.GetInstance<IPayGroupRepository>(_services);
            _appAccountRepository = ObjectFactory.GetInstance<IAppAccountRepository>(_services);
            _serviceAccountRepository = ObjectFactory.GetInstance<IServiceAccountRepository>(_services);
        }

        /// <summary>
        /// 支持的支付渠道名称Ext（Ext在原有逻辑基础上，增加了通联支付分账的处理）
        /// </summary>
        public async Task<List<SupportPayChannel>> GetSupportChannelsByCombineOrderNoExt(CombinePaymentOrder combineOrder, List<PayOrderExtend> orderExtends, int source)
        {
            var combineChannels = await GetSupportChannelsByCombineOrderNo(combineOrder, orderExtends, source);

            // 追加用于通联分账的支付渠道（普通支付渠道）
            var allInChannels = await GetChannelsForAllInSharing(combineOrder, source);
            if (combineChannels != null && allInChannels != null)
            {
                allInChannels.ForEach(t =>
                {
                    t.SharingChannel = PayChannel.AllInSharing;
                    t.IsSupport = true;
                });
                combineChannels.AddRange(allInChannels);
            }
            return combineChannels;
        }

        /// <summary>
        /// 支持的支付渠道名称
        /// </summary>
        /// <param name="combineOrder"></param>
        /// <param name="orderExtends"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        public async Task<List<SupportPayChannel>> GetSupportChannelsByCombineOrderNo(CombinePaymentOrder combineOrder, List<PayOrderExtend> orderExtends, int source)
        {
            List<SupportPayChannel> infos = new List<SupportPayChannel>();
            var id = $"{combineOrder.MallId}_{combineOrder.PayTarget}";
            var config = await _accountRouteConfigRepository.GetAsync(id);
            if (config == null || !config.Enabled)//后台没有进行配置
            {
                return infos;
            }
            var channels = new List<PayChannelInfo>();

            List<PayChannelGroup> paygroupList = await _payGroupRepository.GetListAsync(null);

            //UNDO 为什么没有通过gids获取渠道
            //根据gid及数据来源取支持的支付渠道
            channels = await _channelRepository.GetByPlatform((int)source);
            //这边需要处理一个能力，就是不用在账号路由中配置渠道就能显示支付渠道

            #region 通过订单的一些特性，筛选一些支付渠道

            //固定筛选出不支持合单支付的支付渠道
            if (combineOrder.PaymentOrderList.Count > 1)
            {
                channels = channels.Where(l => l.SupportCombine).ToList();
            }

            #endregion

            //按分组ID排序后每组只取第一个
            channels = channels.GroupBy(x => x.GroupId).Select(k => k.OrderBy(x => x.GroupSort).FirstOrDefault()).ToList();
            var cids = channels.Where(x => x.ReIconabled || x.ReNameabled).Select(x => x.EnumValue);
            //商场支付方式自定义
            var mallChannels = await _mallChannelRepository.GetByChannels(cids, combineOrder.MallId);
            //获取商户
            var shopAccounts = await shopAccountRepository.GetAccountListAsyncById(orderExtends.Select(l => new Tuple<long, long>(l.SharingExtend.MchId, l.SharingExtend.ShopId)).ToList());
            //获取商户渠道支付账号
            List<ShopChannelPayAccountConfig> channelPayAccounts = new List<ShopChannelPayAccountConfig>();

            var shopMallPayChannelConfigList = await _shopMallPayChannelConfigRep.GetEnabledConfigByMallId(combineOrder.MallId);

            if (shopMallPayChannelConfigList != null && shopMallPayChannelConfigList.Count > 0)
            {
                if (shopAccounts != null && shopAccounts.Count > 0)
                {
                    channelPayAccounts = await _shopChannelPayAccountConfigRep.GetListByMchIds(shopAccounts.Select(p => p.ID).ToList());
                }
                foreach (var c in channels)
                {
                    //验证商场支付渠道配置是否启用
                    var enabled = await CheckPayChannelConfigEnabled(shopMallPayChannelConfigList, channelPayAccounts, c.EnumValue);
                    if (!enabled)
                    {
                        continue;
                    }
                    //判断是否支持当前的支付方式
                    //如果订单需要补差，筛选出不支持补差的
                    bool isSupport = true;
                    string notSupportReason = string.Empty;
                    if (orderExtends.Any(l => l.SubsidyExtend != null && l.SubsidyExtend.NeedSubsidy) && !c.SupportSubsidy)
                    {
                        isSupport = false;
                        notSupportReason = "优惠不支持当前支付渠道";

                    }
                    //如果需要分账，过滤不支持补差的渠道
                    if (orderExtends.Any(l => l.SharingExtend != null && l.SharingExtend.NeedShare) && !c.SupportSharing)
                    {
                        isSupport = false;
                        notSupportReason = "优惠不支持当前支付渠道";
                    }

                    var payGroup = paygroupList.Where(p => p.ID == c.GroupId).FirstOrDefault();
                    if (payGroup != null)
                    {
                        if (payGroup.AppRangeType == AppRangeType.Specific)
                        {
                            if (!payGroup.AppIds.Contains(combineOrder.PayTarget) || !CheckPayChannelAllowed(shopMallPayChannelConfigList, c.EnumValue, combineOrder.PayTarget))
                            {
                                continue;
                            }
                        }
                        else
                        {
                            if (!CheckPayChannelAllowed(shopMallPayChannelConfigList, c.EnumValue, combineOrder.PayTarget))
                            {
                                continue;
                            }
                        }
                    }

                    ////单独过滤非买单使用白条分期
                    //if (combineOrder.PayTarget != 4 && c.EnumValue == (int)PayChannel.JdaWhiteBill)
                    //{
                    //    continue;
                    //}
                    ////单独过滤非买单使用商圈收付通
                    //if (combineOrder.PayTarget != 4 && c.EnumValue == (int)PayChannel.  )
                    //{
                    //    continue;
                    //}

                    //取商场定义的名称及链接
                    var mallChannel = mallChannels.FirstOrDefault(x => x.Channel == c.EnumValue);
                    if (mallChannel != null)
                    {
                        if (c.ReIconabled && !string.IsNullOrWhiteSpace(mallChannel.IconUrl))
                        {
                            c.IconUrl = mallChannel.IconUrl;
                        }
                        if (c.ReNameabled && !string.IsNullOrWhiteSpace(mallChannel.DisplayName))
                        {
                            c.DisplayName = mallChannel.DisplayName;
                        }
                        if (mallChannel.ShowDescription && !string.IsNullOrWhiteSpace(mallChannel.Description))
                        {
                            c.Description = mallChannel.Description;
                        }
                        c.ShowDescription = mallChannel.ShowDescription;
                    }

                    infos.Add(new SupportPayChannel
                    {
                        Channel = c.EnumValue,
                        ChannelName = c.DisplayName,
                        Description = c.Description ?? "",
                        IconUrl = c.IconUrl,
                        ShowDescription = c.ShowDescription,
                        Sort = c.GroupSort,
                        IsSupport = isSupport,
                        NotSupportReason = notSupportReason
                    });
                }
            }

            //}
            //取商场支付方式排序
            var paySorts = await _paySortRepository.GetByMallId(combineOrder.MallId);
            if (paySorts != null)
            {
                if (paySorts.GroupSorts != null)
                {
                    infos.ForEach(x =>
                    {
                        var c = channels.FirstOrDefault(a => a.EnumValue == (int)x.Channel);
                        if (c != null)
                        {
                            var g = paySorts.GroupSorts.FirstOrDefault(a => a.ID == c.GroupId);
                            if (g != null)
                            {
                                x.Sort = g.Sort;
                            }
                        }
                    });

                }
                else if (paySorts.ChannelInfoList != null)
                {
                    infos.ForEach(i =>
                    {
                        var c = paySorts.ChannelInfoList.FirstOrDefault(x => x.Channel == i.Channel);
                        if (c != null)
                        {
                            i.Sort = c.SortID;
                        }
                    });
                }
            }
            infos = infos.OrderBy(l => l.IsSupport).OrderBy(x => x.Sort).ToList();
            return infos;
        }

        /// <summary>
        /// 获取支持通联支付分账的直连支付渠道
        /// </summary>
        private async Task<List<SupportPayChannel>> GetChannelsForAllInSharing(CombinePaymentOrder combineOrder, int source)
        {
            // 获取通联分账的商场支付渠道配置，存在通联分账的商场支付渠道配置且包含通联分账支持的业务才继续，否则直接返回
            var shopMallPayChannelConfigList = await _shopMallPayChannelConfigRep.GetEnabledConfigByMallId(combineOrder.MallId);
            var allInPayConfig = shopMallPayChannelConfigList.FirstOrDefault(t => t.ApplyCategories == ApplyCategories.AllInSharing);
            if (allInPayConfig == null)
            {
                return new List<SupportPayChannel>();
            }
            var allInExt = BsonSerializer.Deserialize<AllInBaseExt>(allInPayConfig.Extend);
            if (allInExt?.AppIds?.Contains(combineOrder.PayTarget) != true)
            {
                return new List<SupportPayChannel>();
            }

            // 获取第一个支付订单，用于获取普通支付渠道列表
            var payOrderNo = combineOrder.PaymentOrderList.FirstOrDefault()?.OrderNo;
            if (payOrderNo == null)
            {
                throw new McPayException(ResponseCode.PayOrderNotFound);
            }
            var order = await _orderRepository.GetByOrderNo(payOrderNo);
            if (order == null)
            {
                throw new McPayException(ResponseCode.PayOrderNotFound);
            }

            var channelsForAllIn = await GetAllowChannelsByOrderNo(order, new PayOrderExtend(), source, false, true);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<List<SupportPayChannel>>(Newtonsoft.Json.JsonConvert.SerializeObject(channelsForAllIn));
        }

        public async Task<List<ChannelInfo>> GetAllowChannelsByCombineOrderNo(CombinePaymentOrder combineOrder, List<PayOrderExtend> orderExtends, int source)
        {
            List<ChannelInfo> infos = new List<ChannelInfo>();
            var id = $"{combineOrder.MallId}_{combineOrder.PayTarget}";
            var config = await _accountRouteConfigRepository.GetAsync(id);
            if (config == null || !config.Enabled)//后台没有进行配置
            {
                return infos;
            }

            ////检查二级商户号关联
            //List<PayOrderExtend> orderExtends = await _orderExtendRepository.GetOrderExtendByCombineOrderId(combineOrder.Id);
            //if (orderExtends.Any(l => string.IsNullOrEmpty(l.MchNo)))
            //{
            //    return infos;
            //}

            var channels = new List<PayChannelInfo>();
            var group = config?.AllowGroups.FirstOrDefault(x => x.PlatEnum == (int)source);
            if (group == null)
                return new List<ChannelInfo>();
            var gids = group.GroupSelects.Where(x => x.Selected).Select(x => x.GroupId);
            //根据gid及数据来源取支持的支付渠道

            List<int> supportChannel = new List<int>() { (int)PayChannel.WxPayNew, (int)PayChannel.WxBusinessCirclePay };//这块目前写死，后续上线的时候切换成账号的属性
            channels = await _channelRepository.GetByGids(gids, (int)source);
            //取支付账号中支持的支付渠道
            channels = channels.Where(l => supportChannel.Contains(l.EnumValue)).ToList();
            //按分组ID排序后每组只取第一个
            channels = channels.GroupBy(x => x.GroupId).Select(k => k.OrderBy(x => x.GroupSort).FirstOrDefault()).ToList();
            var cids = channels.Where(x => x.ReIconabled || x.ReNameabled).Select(x => x.EnumValue);
            //商场支付方式自定义
            var mallChannels = await _mallChannelRepository.GetByChannels(cids, combineOrder.MallId);
            foreach (var c in channels)
            {
                //取商场定义的名称及链接
                var mallChannel = mallChannels.FirstOrDefault(x => x.Channel == c.EnumValue);
                if (mallChannel != null)
                {
                    if (c.ReIconabled && !string.IsNullOrWhiteSpace(mallChannel.IconUrl))
                        c.IconUrl = mallChannel.IconUrl;
                    if (c.ReNameabled && !string.IsNullOrWhiteSpace(mallChannel.DisplayName))
                        c.DisplayName = mallChannel.DisplayName;
                    if (mallChannel.ShowDescription && !string.IsNullOrWhiteSpace(mallChannel.Description))
                        c.Description = mallChannel.Description;
                    c.ShowDescription = mallChannel.ShowDescription;
                }
                infos.Add(new ChannelInfo
                {
                    Channel = c.EnumValue,
                    ChannelName = c.DisplayName,
                    Description = c.Description ?? "",
                    IconUrl = c.IconUrl,
                    ShowDescription = c.ShowDescription,
                    Sort = c.GroupSort,
                });
            }

            //将支付渠道进行排序
            infos = FillSortIntoChannel(infos, channels, await _paySortRepository.GetByMallId(combineOrder.MallId));

            //添加支付渠道处理类型
            infos = await FillExecuteTypeIntoChannel(infos);

            return infos;
        }

        /// <summary>
        /// 通过支付单号和平台筛选支付渠道
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderExtend"></param>
        /// <param name="source"></param>
        /// <param name="aliNewApp"></param>
        /// <returns></returns>
        public async Task<List<ChannelInfo>> GetAllowChannelsByOrderNo(PaymentOrder order, PayOrderExtend orderExtend, int source, bool aliNewApp, bool forAllInSharing = false)
        {
            if (order == null)
            {
                throw new Mc.PayCenter.Entity.Exceptions.McPayException(ResponseCode.PayOrderNotFound);
            }

            var payTarget = order.PayTarget;
            // 如果通联分账业务，则根据“通联支付”这一应用来查找商场应用支付配置
            if (forAllInSharing)
            {
                var allInSharingApp = await _appAccountRepository.GetAppAccountByNameAsync("通联支付");
                if (allInSharingApp == null)
                {
                    return new List<ChannelInfo>();
                }
                payTarget = allInSharingApp.ID;
            }

            List<ChannelInfo> infos = new List<ChannelInfo>();
            var configResponse = await GetAccountRouteConfig(order.AccountId, order.MallId, payTarget, orderExtend.RouteParams);
            if (configResponse == null || !configResponse.Flag)
            {
                return infos;
            }
            var account = await GetAccountByOrder(order, configResponse.AccountId);
            if (account == null)
            {
                throw new Entity.Exceptions.McPayException(ResponseCode.PayAccountNotFound);
            }
            var channels = new List<PayChannelInfo>();
            var group = configResponse.Conifg?.AllowGroups.FirstOrDefault(x => x.PlatEnum == (int)source);
            if (group == null)
                return new List<ChannelInfo>();
            var gids = group.GroupSelects.Where(x => x.Selected).Select(x => x.GroupId);
            //根据gid及数据来源取支持的支付渠道
            channels = await _channelRepository.GetByGids(gids, (int)source);
            //取支付账号中支持的支付渠道
            channels =
                channels.Where(
                    x => account.AccountGroup?.Accounts?.Any(a => a.Channel == x.EnumValue && a.Enabled) == true)
                    .ToList();
            //如果是APP平台，且有支付宝移动支付，且不支持新版APP支付宝支付，则移除
            if (!aliNewApp && channels.Any(x => x.EnumValue == (int)PayChannel.AliAppPay))
            {
                channels.Remove(channels.FirstOrDefault(x => x.EnumValue == (int)PayChannel.AliAppPay));
            }
            //按分组ID排序后每组只取第一个
            channels = channels.GroupBy(x => x.GroupId).Select(k => k.OrderBy(x => x.GroupSort).FirstOrDefault()).ToList();
            var cids = channels.Where(x => x.ReIconabled || x.ReNameabled).Select(x => x.EnumValue);
            //商场支付方式自定义
            var mallChannels = await _mallChannelRepository.GetByChannels(cids, order.MallId);
            foreach (var c in channels)
            {
                //取商场定义的名称及链接
                var mallChannel = mallChannels.FirstOrDefault(x => x.Channel == c.EnumValue);
                if (mallChannel != null)
                {
                    if (c.ReIconabled && !string.IsNullOrWhiteSpace(mallChannel.IconUrl))
                        c.IconUrl = mallChannel.IconUrl;
                    if (c.ReNameabled && !string.IsNullOrWhiteSpace(mallChannel.DisplayName))
                        c.DisplayName = mallChannel.DisplayName;
                    if (mallChannel.ShowDescription && !string.IsNullOrWhiteSpace(mallChannel.Description))
                        c.Description = mallChannel.Description;
                    c.ShowDescription = mallChannel.ShowDescription;
                }
                infos.Add(new ChannelInfo
                {
                    Channel = c.EnumValue,
                    ChannelName = c.DisplayName,
                    Description = c.Description ?? "",
                    IconUrl = c.IconUrl,
                    ShowDescription = c.ShowDescription,
                    Sort = c.GroupSort,
                });
            }
            //将支付渠道进行排序
            infos = FillSortIntoChannel(infos, channels, await _paySortRepository.GetByMallId(order.MallId));

            //添加支付渠道处理类型
            infos = await FillExecuteTypeIntoChannel(infos);

            //这边这边通过订单相关信息，筛选渠道,这边后续加入渠道配置中，看看怎么优化这边的功能
            infos = FilterChannelInfoByOrder(infos, order, orderExtend);

            return infos;
        }

        /// <summary>
        /// 添加支付渠道处理类型
        /// </summary>
        /// <param name="infos"></param>
        /// <returns></returns>
        private async Task<List<ChannelInfo>> FillExecuteTypeIntoChannel(List<ChannelInfo> infos)
        {
            var paramsList = await channelParamsConfigRepository.GetChannelParamsConfigList(infos.Select(l => l.Channel).Distinct().ToList());
            infos.ForEach(l =>
            {
                var paramsConfig = paramsList.FirstOrDefault(k => k.ChannelEnum == l.Channel);
                //todo 这边有问题，目前的意思是只要配置了参数就代表使用新的支付渠道，这个逻辑不是很严谨
                if (paramsConfig != null)
                {
                    l.UseNewExecute = true;
                    l.ExecuteType = (int)paramsConfig.ClientParamsExecuteType;
                }
            });
            return infos;
        }

        /// <summary>
        /// 将支付渠道进行排序
        /// </summary>
        /// <param name="infos"></param>
        /// <param name="channels"></param>
        /// <param name="paySorts"></param>
        /// <returns></returns>
        private List<ChannelInfo> FillSortIntoChannel(List<ChannelInfo> infos, List<PayChannelInfo> channels, PaySort paySorts)
        {
            //取商场支付方式排序
            if (paySorts != null)
            {
                if (paySorts.GroupSorts != null)
                {
                    infos.ForEach(x =>
                    {
                        var c = channels.FirstOrDefault(a => a.EnumValue == (int)x.Channel);
                        if (c != null)
                        {
                            var g = paySorts.GroupSorts.FirstOrDefault(a => a.ID == c.GroupId);
                            if (g != null)
                            {
                                x.Sort = g.Sort;
                            }
                        }
                    });

                }
                else if (paySorts.ChannelInfoList != null)
                {
                    infos.ForEach(i =>
                    {
                        var c = paySorts.ChannelInfoList.FirstOrDefault(x => x.Channel == i.Channel);
                        if (c != null)
                        {
                            i.Sort = c.SortID;
                        }
                    });
                }
            }
            infos = infos.OrderBy(x => x.Sort).ToList();
            return infos;
        }

        /// <summary>
        /// 过滤渠道显示
        /// </summary>
        /// <param name="infos"></param>
        /// <param name="order"></param>
        /// <param name="orderExtend"></param>
        /// <returns></returns>
        private List<ChannelInfo> FilterChannelInfoByOrder(List<ChannelInfo> infos, PaymentOrder order, PayOrderExtend orderExtend)
        {
            if (infos == null || infos.Count() < 1)
            {
                return infos;
            }

            //如果订单的支付渠道不为空，且为微信相关渠道，则隐藏除自身之外的其他微信生态渠道
            if (order != null && order.Channel != 0)
            {
                //微信相关支付渠道枚举值集合
                var wxChannels = new List<int>
                {
                    (int)PayChannel.WxNoSec,        // 23 微信免密支付
                    (int)PayChannel.WxMpPay,        // 8 微信公众号
                    (int)PayChannel.WxOpenPay,      // 9 微信App
                    (int)PayChannel.WxMin,          // 25 微信小程序支付
                    (int)PayChannel.WxPointNoSec    // 49 微信支付分免密支付
                };

                if (wxChannels.Contains(order.Channel))
                {
                    //隐藏除当前订单渠道之外的其他微信生态渠道，非微信生态渠道保留
                    infos = infos.Where(a => a.Channel == order.Channel || !wxChannels.Contains(a.Channel)).ToList();
                }
            }

            //如果仅支持平安付 2017-08-24 团购定制需求
            if (orderExtend?.AllowPaPayOnly == true)
            {
                infos = infos.Where(a => a.Channel == (int)PayChannel.PaPay).ToList();
            }
            //如果订单不被允许支付宝免密支付，则去除支付宝免密支付方式
            if (orderExtend?.ParkingExtend?.AllowNoSecPay != true && infos.Any(a => a.Channel == (int)PayChannel.AliNoSec))
            {
                infos.Remove(infos.FirstOrDefault(a => a.Channel == (int)PayChannel.AliNoSec));
            }
            if (orderExtend?.ParkingExtend?.AllowWxNosecPay != true && infos.Any(a => a.Channel == (int)PayChannel.WxNoSec))
            {
                infos.Remove(infos.FirstOrDefault(a => a.Channel == (int)PayChannel.WxNoSec));
            }

            //如果支持不微信免密支付，则隐藏微信免密支付
            if (orderExtend?.ParkingExtend?.CanUseWxSecPay == false && infos.Any(a => a.Channel == (int)PayChannel.WxNoSec))
            {
                infos.Remove(infos.FirstOrDefault(a => a.Channel == (int)PayChannel.WxNoSec));
            }
            //如果不支持招行无感停车，则隐藏招行无感停车
            if (orderExtend?.ParkingExtend?.AllowCmbNoSecPay == false && infos.Any(a => a.Channel == (int)PayChannel.CmbNoSecPay))
            {
                infos.Remove(infos.FirstOrDefault(a => a.Channel == (int)PayChannel.CmbNoSecPay));
            }
            //如果不支持京东无感停车，则隐藏招行无感停车
            if (orderExtend?.ParkingExtend?.AllowJdNoSecPay == false && infos.Any(a => a.Channel == (int)PayChannel.JdNoSecPay))
            {
                infos.Remove(infos.FirstOrDefault(a => a.Channel == (int)PayChannel.JdNoSecPay));
            }
            //如果不支持微信支付分免密支付，则隐藏微信支付分免密支付
            if (orderExtend?.ParkingExtend?.AllowWxPointNosecPay == false && infos.Any(a => a.Channel == (int)PayChannel.WxPointNoSec))
            {
                infos.Remove(infos.FirstOrDefault(a => a.Channel == (int)PayChannel.WxPointNoSec));
            }
            //如果不能使用微信支付分免密支付，则隐藏微信支付分免密支付
            if (orderExtend?.ParkingExtend?.CanUseWxPointNosecPay == false && infos.Any(a => a.Channel == (int)PayChannel.WxPointNoSec))
            {
                infos.Remove(infos.FirstOrDefault(a => a.Channel == (int)PayChannel.WxPointNoSec));
            }
            return infos;
        }

        async Task<PayAccountConfig> GetAccountByOrder(PaymentOrder order, string accountId)
        {
            //如果支付单创建时未写入支付账号ID，则重新生成一次
            if (string.IsNullOrEmpty(order.AccountId))
            {
                order.AccountId = accountId;
                await _orderRepository.UpdateAsync(order);
            }
            return await _payAccountConfigRepository.GetAsync(order.AccountId);
        }

        /// <summary>
        /// 从Accounts数组中获取支付账号
        /// </summary>
        /// <typeparam name="TAccount"></typeparam>
        /// <returns></returns>
        private TAccount GetTAccount<TAccount>(List<BasePayAccount> accounts, int channel, string appId = "") where TAccount : BasePayAccount
        {
            TAccount result = null;
            if (string.IsNullOrEmpty(appId))
            {
                result = accounts?.FirstOrDefault(a => a.Channel == channel) as TAccount;
                return result;
            }
            result = accounts?.FirstOrDefault(a => a.Channel == channel && a.GetAppId() == appId) as TAccount;
            return result;
        }

        public async Task<TAccount> GetPayAccount<TAccount>(string accountId, int channel, string appId = "") where TAccount : BasePayAccount
        {
            var account = await _payAccountConfigRepository.GetAsync(accountId);
            var ext = await _payAccountConfigExtRepository.GetAsync(accountId);
            var result = GetTAccount<TAccount>(account?.AccountGroup?.Accounts, channel, appId);//.FirstOrDefault(a => a.Channel == channel) as TAccount;
            
            if (result != null)
            {
                var serviceAccount = (await _serviceAccountRepository.GetListAsync(null)).FirstOrDefault();
                result.Version = account.Version;
                result.SetConfigExt(ext, channel, serviceAccount);
            }
            return result;
        }


        public async Task<PayAccountConfig> GetPayAccount(string accountId)
        {
            var account = await _payAccountConfigRepository.GetAsync(accountId);
            return account;
        }


        public async Task<TAccount> GetPayAccountByVersion<TAccount>(string accountId, int channel, int version, string appId = "") where TAccount : BasePayAccount
        {
            var id = $"{accountId}_{version}";
            var account = await _payAccountVersionRepository.GetAsync(id).ConfigureAwait(false);
            var ext = await _payAccountConfigExtRepository.GetAsync(accountId).ConfigureAwait(false);
            //var result = account?.AccountGroup?.Accounts?.FirstOrDefault(a => a.Channel == channel) as TAccount;
            var result = GetTAccount<TAccount>(account?.AccountGroup?.Accounts, channel, appId);
            if (result != null)
            {
                var serviceAccount = (await _serviceAccountRepository.GetListAsync(null)).FirstOrDefault();
                result.Version = account.Version;
                result.SetConfigExt(ext, channel, serviceAccount);
            }
            return result;
        }

        public async Task<TAccount> GetRefundAccount<TAccount>(string accountId, int channel, int version, string appId = "") where TAccount : BasePayAccount
        {
            if (channel == (int)PayChannel.AliAppPayV1 || channel == (int)PayChannel.AliWapPayV1)
                channel = (int)PayChannel.AliWapPay;
            return await GetPayAccountByVersion<TAccount>(accountId, channel, version, appId);
        }
        public async Task<TAccount> GetCurrentRefundAccount<TAccount>(string accountId, int channel, string appId = "") where TAccount : BasePayAccount
        {
            if (channel == (int)PayChannel.AliAppPayV1 || channel == (int)PayChannel.AliWapPayV1)
                channel = (int)PayChannel.AliWapPay;
            return await GetPayAccount<TAccount>(accountId, channel, appId);
        }
        //public async Task<string> GetChannelDisplayName(string accountId, int channel)
        //{
        //    var account = await _payAccountConfigRepository.GetAsync(accountId);
        //    var baseAccount = account?.AccountGroup?.Accounts?.FirstOrDefault(a => a.Channel == channel);
        //    if (!string.IsNullOrEmpty(baseAccount?.PayName))
        //        return baseAccount.PayName;
        //    return channel.GetChName();
        //}

        public async Task<string> GetChannelDisplayName(long mallId, int channel)
        {
            var ch = await _channelRepository.GetByEnum(channel);
            var result = string.Empty; ;
            if (ch != null)
            {
                result = ch.DisplayName;
                if (ch.ReNameabled)
                {
                    var mallchannel = await _mallChannelRepository.GetByMid(mallId, channel);
                    if (mallchannel != null)
                        result = mallchannel.ChannelName;
                }
            }
            return result;
        }
        /// <summary>
        /// 通过账户路由规则获取账户ID
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="appid"></param>
        /// <param name="routeParams"></param>
        /// <returns></returns>
        public async Task<string> GetAccountId(long mallId, int appid, Dictionary<string, string> routeParams)
        {
            string accountId = "";
            var configList = await _routeConfigRepository.GetEnabledConfigByMallIdAppId(mallId, appid);
            if (configList == null || configList.Count <= 0)
            {
                return "";
            }
            //首先获取商场路由应用配置
            var configId = $"{mallId}_{appid}_{(int)AccountType.Customer}";
            var config = configList.Where(p => p.ID == configId).FirstOrDefault();
            if (config != null)
            {
                accountId = await GetAccountIdByConfig(config, routeParams);
            }
            if (string.IsNullOrEmpty(accountId))
            {
                //取商场应用配置
                configId = $"{mallId}_{appid}";
                config = configList.Where(p => p.ID == configId).FirstOrDefault();
                if (config == null)
                {
                    return "";
                }
                accountId = await GetAccountIdByConfig(config, routeParams);
            }
            return accountId;
        }
        /// <summary>
        /// 根据支付配置获取账号Id
        /// </summary>
        /// <param name="config"></param>
        /// <param name="routeParams"></param>
        /// <returns></returns>
        private async Task<string> GetAccountIdByConfig(AccountRouteConfig config, Dictionary<string, string> routeParams)
        {
            if (config.AccountType != AccountType.Customer)
                return config.IdFormat;
            if (routeParams == null || routeParams.Count == 0)
                throw new Exception("缺少账户路由参数");
            var rule = await _routeRuleRepository.GetAsync(config.RuleId);
            if (rule?.Paramers == null)
            {
                return "";
            }
            if (rule.Paramers.Count == 0)
                return "";
            var idFormat = config.IdFormat;
            string accountId = string.Empty;
            foreach (var item in rule.Paramers)
            {
                var key = item.Key.ToLower();
                if (!routeParams.ContainsKey(key))
                    return "";
                var paramValue = routeParams[item.Key];
                accountId = idFormat.Replace("{" + key + "}", paramValue);
            }
            var payAccount = await _payAccountConfigRepository.GetAsync(accountId);
            if (payAccount == null || payAccount.AccountType != AccountType.Customer)
            {
                return "";
            }
            return accountId;
        }

        /// <summary>
        /// 获取支付配置
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="appid"></param>
        /// <param name="routeParams"></param>
        /// <returns></returns>
        public async Task<GetAccountRouteConfigResponse> GetAccountRouteConfig(string accountId, long mallId, int appId, Dictionary<string, string> routeParams)
        {
            GetAccountRouteConfigResponse response = new GetAccountRouteConfigResponse();
            var configList = await _routeConfigRepository.GetEnabledConfigByMallIdAppId(mallId, appId);
            if (configList == null || configList.Count <= 0)
            {
                return null;
            }
            if (string.IsNullOrEmpty(accountId))
            {
                return await GetAdaptationAccountConfig(mallId, appId, configList, routeParams);
            }
            else
            {
                var payAccount = await _payAccountConfigRepository.GetAsync(accountId);
                if (payAccount == null)
                {
                    return null;
                }

                if (payAccount.AccountType != AccountType.Customer)
                {
                    //取商场应用配置
                    var configId = $"{mallId}_{appId}";
                    var config = configList.Where(p => p.ID == configId).FirstOrDefault();
                    return response = await QueryAdaptationAccountConfig(config, routeParams);
                }
                else
                {
                    return await GetAdaptationAccountConfig(mallId, appId, configList, routeParams);
                }
            }
        }

        /// <summary>
        /// 获取适配支付配置
        /// </summary>
        /// <param name="config"></param>
        /// <param name="routeParams"></param>
        /// <returns></returns>
        private async Task<GetAccountRouteConfigResponse> GetAdaptationAccountConfig(long mallId, int appId, List<AccountRouteConfig> configList,
            Dictionary<string, string> routeParams)
        {
            GetAccountRouteConfigResponse response = new GetAccountRouteConfigResponse();
            //首先获取商场路由应用配置
            var configId = $"{mallId}_{appId}_{(int)AccountType.Customer}";
            var config = configList.Where(p => p.ID == configId).FirstOrDefault();
            response = await QueryAdaptationAccountConfig(config, routeParams);

            if (response == null || !response.Flag)
            {
                //取商场应用配置
                configId = $"{mallId}_{appId}";
                config = configList.Where(p => p.ID == configId).FirstOrDefault();
                response = await QueryAdaptationAccountConfig(config, routeParams);
            }
            return response;
        }

        /// <summary>
        /// 获取支付配置
        /// </summary>
        /// <param name="config"></param>
        /// <param name="routeParams"></param>
        /// <returns></returns>
        private async Task<GetAccountRouteConfigResponse> QueryAdaptationAccountConfig(AccountRouteConfig config, Dictionary<string, string> routeParams)
        {
            GetAccountRouteConfigResponse response = new GetAccountRouteConfigResponse()
            {
                Conifg = new AccountRouteConfig(),
                Flag = false
            };
            if (config == null)
            {
                return null;
            }
            if (config.AccountType != AccountType.Customer)
            {
                response.AccountId = config.IdFormat;
                response.Conifg = config;
                response.Flag = true;
                return response;
            }
            if (routeParams == null || routeParams.Count == 0)
            {
                return null;
            }
            var rule = await _routeRuleRepository.GetAsync(config.RuleId);
            if (rule?.Paramers == null || rule.Paramers.Count == 0)
            {
                return null;
            }
            var idFormat = config.IdFormat;
            string accountId = string.Empty;
            foreach (var item in rule.Paramers)
            {
                var key = item.Key.ToLower();
                if (routeParams.ContainsKey(key))
                {
                    var paramValue = routeParams[item.Key];
                    accountId = idFormat.Replace("{" + key + "}", paramValue);
                    var payAccount = await _payAccountConfigRepository.GetAsync(accountId);
                    if (payAccount != null && payAccount.AccountType == AccountType.Customer)
                    {
                        response.AccountId = accountId;
                        response.Conifg = config;
                        response.Flag = true;
                        return response;
                    }
                }
                return null;
            }
            return null;
        }

        /// <summary>
        /// 验证渠道配置是否启用
        /// </summary>
        /// <param name="mallPayChannelConfigs"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        private async Task<bool> CheckPayChannelConfigEnabled(List<ShopMallPayChannelConfig> mallPayChannelConfigs, List<ShopChannelPayAccountConfig> channelPayAccounts, int channel)
        {
            bool isEnabled = false;

            switch (channel)
            {
                case (int)PayChannel.WxPayNew:
                    if (mallPayChannelConfigs.Any(x => x.ApplyCategories == ApplyCategories.WxBusiness))
                    {
                        isEnabled = channelPayAccounts != null && channelPayAccounts.Count() > 0 && channelPayAccounts.Any(l => l.Channel == channel && !string.IsNullOrEmpty(l.MchNum));
                    }
                    return isEnabled;
                case (int)PayChannel.WxBusinessCirclePay:

                    if (mallPayChannelConfigs.Any(x => x.ApplyCategories == ApplyCategories.WxBusinessCircle))
                    {
                        //获取商圈支付账号
                        var mallCirclePayAccount = mallPayChannelConfigs.Where(x => x.ApplyCategories == ApplyCategories.WxBusinessCircle).FirstOrDefault();
                        var wxCircleMallChannelConfig = BsonSerializer.Deserialize<WxbCirclePayBaseExt>(mallCirclePayAccount.Extend);
                        if (wxCircleMallChannelConfig != null && wxCircleMallChannelConfig.MchId > 0)
                        {
                            var channelPayAccount = await _shopChannelPayAccountConfigRep.GetShopPayAccountConfigById($"{wxCircleMallChannelConfig.MchId}_{(int)PayChannel.WxBusinessCirclePay}");
                            if (channelPayAccount != null && !string.IsNullOrEmpty(channelPayAccount.MchNum))
                            {
                                isEnabled = channelPayAccounts != null || channelPayAccounts.Any(l => l.Channel == channel && !string.IsNullOrEmpty(l.MchNum));
                            }
                        }
                    }
                    return isEnabled;
                case (int)PayChannel.JdaWhiteBill:
                case (int)PayChannel.JdaHeLiQrPay:
                case (int)PayChannel.JdaHeLiPosPay:
                case (int)PayChannel.JdaWxPay:
                case (int)PayChannel.JdaAliPay:
                case (int)PayChannel.JdaWxMinPay:
                case (int)PayChannel.JdaUmsPay:
                    if (mallPayChannelConfigs.Any(x => x.ApplyCategories == ApplyCategories.JdAggregate))
                    {
                        isEnabled = channelPayAccounts != null && channelPayAccounts.Count() > 0 && channelPayAccounts.Any(l => l.Channel == channel && !string.IsNullOrEmpty(l.MchNum));
                    }
                    return isEnabled;
                default:
                    return false;
            }
        }

        /// <summary>
        /// 校验支付渠道是否支持
        /// </summary>
        /// <param name="mallPayChannelConfigs"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        private bool CheckPayChannelAllowed(List<ShopMallPayChannelConfig> mallPayChannelConfigs, int channel, int payTarget)
        {
            bool result = false;
            switch (channel)
            {
                case (int)PayChannel.WxPayNew:

                    var wxPayNewConfig = mallPayChannelConfigs.Where(p => p.ApplyCategories == ApplyCategories.WxBusiness).FirstOrDefault();
                    if (wxPayNewConfig != null && wxPayNewConfig.Extend != null)
                    {
                        WxPayNewBaseExt wxPayNewExt = BsonSerializer.Deserialize<WxPayNewBaseExt>(wxPayNewConfig.Extend);
                        //已选中的应用
                        if (wxPayNewExt != null && wxPayNewExt.AppIds != null && wxPayNewExt.AppIds.Count > 0 && wxPayNewExt.AppIds.Contains(payTarget))
                        {
                            result = true;
                        }
                    }
                    return result;
                case (int)PayChannel.WxBusinessCirclePay:

                    var wxbCircleConfig = mallPayChannelConfigs.Where(p => p.ApplyCategories == ApplyCategories.WxBusinessCircle).FirstOrDefault();
                    if (wxbCircleConfig != null && wxbCircleConfig.Extend != null)
                    {
                        var wxbCircleExtend = BsonSerializer.Deserialize<WxbCirclePayBaseExt>(wxbCircleConfig.Extend);

                        if (wxbCircleExtend != null)
                        {
                            //已选中的应用
                            if (wxbCircleExtend.AppIds != null && wxbCircleExtend.AppIds.Count > 0 && wxbCircleExtend.AppIds.Contains(payTarget))
                            {
                                result = true;
                            }
                        }
                    }
                    return result;
                case (int)PayChannel.JdaWhiteBill:
                case (int)PayChannel.JdaHeLiQrPay:
                case (int)PayChannel.JdaHeLiPosPay:
                case (int)PayChannel.JdaWxPay:
                case (int)PayChannel.JdaAliPay:
                case (int)PayChannel.JdaWxMinPay:
                case (int)PayChannel.JdaUmsPay:
                    //聚合支付配置
                    var jdAggregateConfig = mallPayChannelConfigs.Where(p => p.ApplyCategories == ApplyCategories.JdAggregate).FirstOrDefault();
                    if (jdAggregateConfig != null && jdAggregateConfig.Extend != null)
                    {
                        JdAggregatePayBaseExt jdAggregateExt = BsonSerializer.Deserialize<JdAggregatePayBaseExt>(jdAggregateConfig.Extend);
                        if (jdAggregateExt != null)
                        {
                            //已选中的应用
                            if (jdAggregateExt.AppIds != null && jdAggregateExt.AppIds.Count > 0 && jdAggregateExt.AppIds.Contains(payTarget))
                            {
                                result = true;
                            }
                        }
                    }
                    return result;
                default:
                    return true;
            }
        }

    }
}
