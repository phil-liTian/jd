using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{

    /// <summary>
    /// 商户账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopAccount : IAutoIncr<long>
    {
        /// <summary>
        ///商户号ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 电商平台账号Id
        /// </summary>
        public long PlatformAccountID { get; set; }
        /// <summary>
        /// 商场
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 账号类型
        /// </summary>
        public MerchantAccountType AccountType { get; set; }
        /// <summary>
        /// 商户状态
        /// </summary>
        public ShopState ShopStatus { get; set; }
        /// <summary>
        /// 支付业务状态
        /// </summary>
        public PayBusinessStatus PayBusinessStatus { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 操作人Id
        /// </summary>
        public long UpdatorId { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }



        #region   手续费相关新增字段
        /// <summary>
        /// 手续费类型
        /// </summary>
        public ShopChargeType? ChargeType { get; set; }

        /// <summary>
        /// 商户手续费费率（千分比）
        /// </summary>
        public double ShopChargeRate { get; set; }
        #endregion

    }
}
