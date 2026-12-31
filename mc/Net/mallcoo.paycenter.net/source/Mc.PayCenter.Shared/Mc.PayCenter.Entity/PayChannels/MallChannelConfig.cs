using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.PayChannels
{
    /// <summary>
    /// 商场支付方式配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallChannelConfig: PayChannelBase, IEntity<string>
    {
        /// <summary>
        /// 主键 MallId_Channel
        /// </summary>
        [BsonId]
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
        /// 渠道值
        /// </summary>
        public int Channel { get; set; }                               
        /// <summary>
        /// 渠道名称
        /// </summary>
        public string ChannelName { get; set; }                
        /// <summary>
        /// 显示名称
        /// </summary>
        public string DisplayName { get; set; }                 
        /// <summary>
        /// 支付图标
        /// </summary>
        public string IconUrl { get; set; }                           
        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// 是否显示描述
        /// </summary>
        public bool ShowDescription { get; set; }

    }
}
