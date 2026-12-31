using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.PayChannels;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 支付账号基类
    /// </summary>
    [BsonIgnoreExtraElements]
    public abstract class BasePayAccount
    {
        /// <summary>
        /// 支付方式显示名称
        /// </summary>
        public string PayName { get; set; }
        /// <summary>
        /// 支付方式图标
        /// </summary>
        public string IconUrl { get; set; }
        /// <summary>
        /// 支付方式描述
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 是否配置好
        /// </summary>
        [BsonIgnore]
        public virtual bool Enabled { get; }

        /// <summary>
        /// 账号的当前版本
        /// </summary>
        [BsonIgnore]
        public int Version { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual string GetAppId()
        {
            return "";
        }

        public virtual string GetMchId()
        {
            return "";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual string GetAppSecret()
        {
            return "";
        }

        /// <summary>
        /// 设置扩展字段
        /// </summary>
        public virtual void SetConfigExt(PayAccountConfig.PayAccountConfigExt ext, int channel, ServiceAccount serviceAccount)
        {

        }
    }

    /// <summary>
    /// 合并订单支付账号
    /// </summary>
    public abstract class CombinePayAccount : BasePayAccount
    {
        /// <summary>
        /// 平台服务商ID
        /// </summary>
        public long SPAccountId { get; set; }
    }
}
