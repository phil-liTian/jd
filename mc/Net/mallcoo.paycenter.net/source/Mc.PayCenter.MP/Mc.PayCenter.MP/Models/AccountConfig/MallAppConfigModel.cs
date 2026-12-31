using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    /// <summary>
    /// 商场应用支付配置提交参数模型类
    /// </summary>
    public class MallAppConfigModel
    {
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 应用ID
        /// </summary>
        public int AppId { get; set; }
        /// <summary>
        /// 规则ID 小于0时则为特殊类型
        /// </summary>
        public long RuleId { get; set; }
        /// <summary>
        /// 规则名称
        /// </summary>
        public string RuleName { get; set; }

        /// <summary>
        /// 应用名称
        /// </summary>
        public string AppName { get; set; }
        /// <summary>
        /// 账号名称 （使用猫酷账号或集团账号时有）
        /// </summary>
        public string AccountName { get; set; }
        /// <summary>
        /// 账号ID
        /// </summary>
        public string AccountId { get; set; }
        /// <summary>
        /// 支持的支付渠道
        /// </summary>
        public List<PayChannel> Channels { get; set; }

        public List<PayChannel> WebChannels { get; set; }
        public List<PayChannel> AppChannels { get; set; }
        public List<PayChannel> WechatChannels { get; set; }
        public List<PayChannel> AliChannels { get; set; }
        public List<ChannelGroupInfo> AllowGroups { get; set; }
        public DateTime CreateTime { get; set; }
        public string Creator { get; set; }
        public long CreateUserId { get; set; }
        public bool Enabled { get; set; }
        /// <summary>
        /// 是否支持退款
        /// </summary>
        public bool AllowRefund { get; set; }

        public AccountRouteConfig  ToConfig()
        {
            var config = new AccountRouteConfig
            {
                ID = $"{MallId}_{AppId}",
                CreateTime = CreateTime,
                Creator = Creator,
                CreateUserId = CreateUserId,
                Channels = GetChannels(Channels),
                AppChannels= GetChannels(AppChannels),
                WebChannels= GetChannels(WebChannels),
                WechatChannels= GetChannels(WechatChannels),
                AliChannels = GetChannels(AliChannels),
                AccountType = AccountType.Customer,
                Enabled = Enabled,
                IdFormat = "",
                RuleName = RuleName,
                RuleId = RuleId,
                UpdateTime = DateTime.Now,
                UpdaorUserId = 1,
                AppId = AppId,
                AppName = AppName,
                MallId = MallId,
                MallName = MallName,
                AllowGroups = AllowGroups,
                AllowRefund = AllowRefund
            };
            if (RuleId < 0)
            {
                config.AccountType = (AccountType) (Math.Abs(RuleId));
                if (config.AccountType == AccountType.Mallcoo || config.AccountType == AccountType.Project)
                {
                    config.IdFormat = AccountId;
                    config.AccountName = AccountName;
                }else if (config.AccountType == AccountType.Mall)
                {
                    config.IdFormat = $"Mall_{MallId}";
                }else if (config.AccountType == AccountType.MallApp)
                {
                    config.IdFormat = $"MallApp_{MallId}_{AppId}";
                }
            }
            //路由账号
            if (config.AccountType == AccountType.Customer)
            {
                config.ID = $"{MallId}_{AppId}_{(int)AccountType.Customer}";
            }
            return config;
        }

        private List<PayChannel> GetChannels(List<PayChannel> channels)
        {
            if (channels == null || !channels.Any())
                return new List<PayChannel>(); 
            if (channels.Contains(PayChannel.AliAppPay))
            {
                channels.Add(PayChannel.AliAppPayV1);
            }
            if (channels.Contains(PayChannel.AliWapPay))
            {
                channels.Add(PayChannel.AliWapPayV1);
                channels.Add(PayChannel.AliJsPay);
            }
            return channels;
        }
    }
}