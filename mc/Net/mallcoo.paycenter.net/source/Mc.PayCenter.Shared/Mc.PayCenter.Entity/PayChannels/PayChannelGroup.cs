using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.PayChannels;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.PayChannels
{
    /// <summary>
    /// 支付方式组
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PayChannelGroup : PayChannelBase, IAutoIncr<int>
    {
        [BsonId]
        public int ID { get; set; }
        /// <summary>
        /// 组名称
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 英文简写
        /// </summary>
        public string EnName { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
        /// <summary>
        /// 允许的应用场景
        /// </summary>
        public int[] AllowPaltforms { get; set; }
        /// <summary>
        /// 允许的商场ID列表
        /// </summary>
        public long[]  MallIds { get; set; }
        /// <summary>
        /// 允许的应用ID列表
        /// </summary>
        public int[] AppIds { get; set; }
        /// <summary>
        /// 支付方式类型，公共或商场特定或应用特定
        /// </summary>
        public PayChannelType ChannelType { get; set; }
        ///// <summary>
        ///// 支付通道模式
        ///// </summary>
        //public PayChannelMode ChannelMode { get; set; }

        /// <summary>
        /// 应用范围类型
        /// </summary>
        public AppRangeType AppRangeType { get; set; }
    }

}
