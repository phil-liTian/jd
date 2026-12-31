using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Entity.Config
{
    /// <summary>
    /// 微信接口签名认证配置表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxApiConfig : IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 商场向微信支付申请的appid
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 商场在微信支付下的商户号
        /// </summary>
        public string MchId { get; set; }
        /// <summary>
        /// 是否子商户号
        /// </summary>
        public bool IsChildMch { get; set; }
        /// <summary>
        /// 商场微信支付证书文件
        /// </summary>
        public string Cert { get; set; }
        /// <summary>
        /// 证书密钥
        /// </summary>
        public string CertKey { get; set; }
        /// <summary>
        /// 支付密钥
        /// </summary>
        public string PayKey { get; set; }

        #region 通用字段
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        #endregion
    }
}
