using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 通用账号体系
    /// 这个文件夹里面未来所有的商场的支付账号模型全部删掉
    /// 新账号体系不一定要求返回的内容和原来的结构一样
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CommonPayAccount : BasePayAccount
    {
        ///// <summary>
        ///// 支付渠道
        ///// </summary>
        //public int ChannelId { get; set; }

        /// <summary>
        /// 这个ID用来判断当前账号是否已经配置
        /// </summary>
        public string MerchantNo { get; set; }
        /// <summary>
        /// 这个作为一个扩展字段，表示这个应用的AppId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 账号信息
        /// </summary>
        public BsonDocument AccountDocument { get; set; }

        [BsonIgnore]
        public override bool Enabled => !string.IsNullOrWhiteSpace(MerchantNo);
        /// <summary>
        /// 获取AppId
        /// </summary>
        /// <returns></returns>
        public override string GetAppId()
        {
            return AppId;
        }
        /// <summary>
        /// 获取商户Id
        /// </summary>
        /// <returns></returns>
        public override string GetMchId()
        {
            return MerchantNo;
        }
    }
}
