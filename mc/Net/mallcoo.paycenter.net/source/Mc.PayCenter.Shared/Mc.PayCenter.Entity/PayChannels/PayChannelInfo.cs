using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using Mc.PayCenter.Enum.PayChannels;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.PayChannels
{
    /// <summary>
    /// 支付方式信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PayChannelInfo : PayChannelBase, IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 支付组ID
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// 支付渠道标签
        /// 此字段新加，所有对外部的功能都是使用这个字段进行调用
        /// </summary>
        public string ChannelLabel { get; set; }

        /// <summary>
        /// 详情名称
        /// </summary>
        public string DetailName { get; set; }

        /// <summary>
        /// 支付时显示的名称
        /// </summary>
        public string DisplayName { get; set; }
        /// <summary>
        /// 支付图标
        /// </summary>
        public string IconUrl { get; set; }
        /// <summary>
        /// 英文简写
        /// </summary>
        public string EnName { get; set; }

        /// <summary>
        /// 支付渠道值 对应PayChannel枚举
        /// </summary>
        public int EnumValue { get; set; }
        /// <summary>
        /// 组内排序
        /// </summary>
        public int GroupSort { get; set; }
        /// <summary>
        /// 允许的平台
        /// </summary>
        public int[] AllowPlatforms { get; set; }

        /// <summary>
        /// 使用的账号类型 ，微信MP、微信开放平台等
        /// </summary>
        public PayAccountType AccountType { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 是否展示描述
        /// </summary>
        public bool ShowDescription { get; set; }
        /// <summary>
        /// 是否可重命名
        /// </summary>
        public bool ReNameabled { get; set; }
        /// <summary>
        /// 是否可上传图标
        /// </summary>
        public bool ReIconabled { get; set; }

        /// <summary>
        /// 是否支持合单支付
        /// </summary>
        public bool SupportCombine { get; set; }

        /// <summary>
        /// 是否支持补差，后续会根据下单参数，筛选出来渠道
        /// 如果需要补差，当前渠道若不支持，则不显示
        /// </summary>
        public bool SupportSubsidy { get; set; }
        /// <summary>
        /// 是否支持分账，后续会根据下单参数，筛选出来渠道
        /// 如果需要分账，当前渠道若不支持，则不显示
        /// </summary>
        public bool SupportSharing { get; set; }
        /// <summary>
        /// 是否支持资金出境
        /// 如果需要资金出境，当前渠道若不支持，则不显示
        /// </summary>
        public bool SupportFundOversea { get; set; }
    }
}
