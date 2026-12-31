using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 支付渠道
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallPayChannel : IEntity<string>
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 支付名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 支付描述
        /// </summary>
        public string Desc { get; set; }

        public AuthChannel Auth { get; set; }

        /// <summary>
        /// 是否逻辑删除
        /// </summary>
        public bool IsDel { get; set; }

        /// <summary>
        /// 绑定时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Creater { get; set; }

        /// <summary>
        /// 更新时间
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
    }

    /// <summary>
    /// 支付渠道订单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallPayChannelOrder : IEntity<string>
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        public List<AuthOrder> AuthOrders { get; set; }

        /// <summary>
        /// 是否逻辑删除
        /// </summary>
        public bool IsDel { get; set; }

        /// <summary>
        /// 绑定时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Creater { get; set; }

        /// <summary>
        /// 更新时间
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

        /// <summary>
        /// 顺序类型，0为商场，1为猫酷
        /// </summary>
        public int type { get; set; } = 0;

    }

    public class AuthOrder
    {
        public string Name { get; set; }

        public string ID { get; set; }

        public long pos { get; set; }
    }

    public class AuthOrderModel
    {
        public long MallID { get; set; }

        public string MallName { get; set; }

        public string Name { get; set; }

        public string ID { get; set; }

        public long pos { get; set; }
    }
}
