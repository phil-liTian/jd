using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using MongoDB.Bson;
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
    /// 查询用户授权任务实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class QueryUserAuthTask : TaskBase, IEntity<String>
    {
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 第三方商户编号
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// appId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// appId
        /// </summary>
        public string OpenId { get; set; }
        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExeTime { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount { get; set; }
        /// <summary>
        /// 错误消息
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        /// 下次执行间隔
        /// </summary>
        public int Interval { get; set; }

        /// <summary>
        /// 线下支付渠道
        /// </summary>
        public OffLinePayChannel OffLineChannel { get; set; }

        public QueryUserAuthTask()
        {
            ErrMsg = "";
            Interval = 5;
        }

        public override string GetSerchKey()
        {
            return OpenId;
        }
    }
}
