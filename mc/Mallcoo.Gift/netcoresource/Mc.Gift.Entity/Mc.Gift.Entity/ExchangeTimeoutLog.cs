using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Entity
{
    /// <summary>
    /// 礼品兑换 -- 超时记录表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ExchangeTimeoutLog : Repository.IEntity.IEntity<string>
    {
        /// <summary>
        ///主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 礼品ID
        /// </summary>
        public long GiftID { get; set; }

        /// <summary>
        /// 礼品兑换记录ID
        /// </summary>
        public long RecordID { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户卡id
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 用户卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 消耗积分
        /// </summary>
        public double TotalBonus { get; set; }

        /// <summary>
        /// 操作日志
        /// </summary>
        public List<OpItem> OpItems { get; set; }

        /// <summary>
        /// 重试次数
        /// </summary>
        public int ReTryTimes { get; set; }

        /// <summary>
        /// 操作是否成功
        /// </summary>
        public bool IsOpSuccess { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }

    /// <summary>
    /// 操作日志
    /// </summary>
    public class OpItem
    {
        /// <summary>
        /// 接口状态码 1:成功 0:失败 :超时
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OpTime { get; set; }
    }
}
