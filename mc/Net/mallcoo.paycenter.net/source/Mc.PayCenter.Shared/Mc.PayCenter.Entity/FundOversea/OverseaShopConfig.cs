using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.FundOversea
{
    /// <summary>
    /// 境外商户基础信息配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OverseaShopConfig : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 境外卖家经营主体名称
        /// </summary>
        public string OverseaBusinessName { get; set; }

        /// <summary>
        /// 境外卖家店铺名称
        /// </summary>
        public string OverseaShopName { get; set; }

        /// <summary>
        /// 收款人识别号，1-128长度
        /// </summary>
        public string PayeeId { get; set; }

        /// <summary>
        /// 商户账号Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 店铺Id，冗余，禁止参与业务使用
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 币种
        /// </summary>
        public CurrencyType Currency { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 变更时间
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
    }

}
