using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mc.PayCenter.Entity.PayChannels
{
    /// <summary>
    /// 账号参数结构配置
    /// 目前缺少两个功能：1、多个参数配置 2、有外部数据源
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ChannelParamsConfig : BaseSetting, IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 支付渠道ID
        /// </summary>
        public string Channel { get; set; }

        /// <summary>
        /// 支付渠道枚举
        /// </summary>
        public int ChannelEnum { get; set; }

        /// <summary>
        /// 参数结构
        /// </summary>
        public List<ChannelParamsItem> AccountParamsItems { get; set; }

        /// <summary>
        /// C端处理数据的方式
        /// </summary>
        public ClientParamsExecuteType ClientParamsExecuteType { get; set; }
    }

    /// <summary>
    /// 参数子项
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ChannelParamsItem
    {
        public string ParamsName { get; set; }
        public string ParamsDesc { get; set; }
        public string ParamsLabel { get; set; }
        /// <summary>
        /// 参数数据类型
        /// </summary>
        public ParamsSourceType ParamsSourceType { get; set; }

        /// <summary>
        /// 参数使用类型
        /// </summary>
        public ParamsUseType ParamsUseType { get; set; }
    }
}
