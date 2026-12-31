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
    public class InterfaceRecoverLog : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 熔断记录ID
        /// </summary>
        public string InterfaceFuseLogID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 接口ID
        /// </summary>
        public string InterfaceID { get; set; }

        /// <summary>
        /// 方法名
        /// </summary>
        public string MethodName { get; set; }

        ///// <summary>
        ///// 是否执行
        ///// </summary>
        //public bool IsRun { get; set; }

        ///// <summary>
        ///// 执行次数
        ///// </summary>
        //public int RunTimes { get; set; }

        /// <summary>
        /// 是否恢复
        /// </summary>
        public bool IsRecovery { get; set; }

        /// <summary>
        /// 下次轮循时间 （接口熔断恢复job）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? NextRunTime { get; set; }

        /// <summary>
        /// 下次轮循间隔 (分钟)
        /// </summary>
        public int NextRunInterval { get; set; }

        public string Remark { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 恢复时间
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
        /// job执行状态 false|可执行，true|已执行
        /// </summary>
        public bool? Executed { get; set; }


        public InterfaceRecoverLog()
        {
            //IsRun = false;
            //RunTimes = 0;
            IsRecovery = false;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Executed = false;
        }
    }
}
