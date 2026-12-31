using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class InterfaceFuseLog : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 接口ID
        /// </summary>
        public string InterfaceID { get; set; }

        /// <summary>
        /// 方法索引
        /// </summary>
        public int MethodIndex { get; set; }

        /// <summary>
        /// 方法名
        /// </summary>
        public string MethodName { get; set; }

        /// <summary>
        /// 方法描述
        /// </summary>
        public string MethodMemo { get; set; }

        /// <summary>
        /// 是否恢复
        /// </summary>
        public bool IsRecovery { get; set; }

        /// <summary>
        /// 是否通知
        /// </summary>
        public bool IsNotify { get; set; }

        /// <summary>
        /// 通知的人
        /// </summary>
        public string NotifyPersons { get; set; }

        /// <summary>
        /// 通知文案
        /// </summary>
        public string NotifyMsg { get; set; }

        /// <summary>
        /// 是否仅通知开发
        /// </summary>
        public bool IsOnlyDeveloper { get; set; }

        /// <summary>
        /// 报文
        /// </summary>
        public string HttpItem { get; set; }

        /// <summary>
        /// 0|熔断， 1|预警
        /// </summary>
        public int FuseType { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 下次轮循时间 （接口熔断恢复job）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? NextRunTime { get; set; }

        /// <summary>
        /// 下次轮循间隔 (分钟)
        /// </summary>
        public int NextRunInterval { get; set; }

        /// <summary>
        /// 0|待处理 1|恢复中 2|已恢复
        /// </summary>
        public int RecoverState { get; set; }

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

        public InterfaceFuseLog()
        {
            CreateTime = DateTime.Now;
        }

        public InterfaceFuseLog(long mallID, string interfaceId, int index, string methodName, string methodMemo, string httpItem, DateTime startTime)
        {
            MallID = mallID;
            InterfaceID = interfaceId;
            MethodIndex = index;
            MethodName = methodName;
            MethodMemo = methodMemo;
            HttpItem = httpItem;
            StartTime = startTime;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
