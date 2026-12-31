using Mc.ClientUser.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.Task
{
    [BsonIgnoreExtraElements]
    public class EventBusTaskLog : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// EventBusTaskID
        /// </summary>
        public long EventBusTaskID { get; set; }
        /// <summary>
        /// 任务关联 子ID2
        /// </summary>
        public string RefID2 { get; set; }
        /// <summary>
        /// 任务关联 子ID1
        /// </summary>
        public string RefID1 { get; set; }
        /// <summary>
        /// 任务关联ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 外部关联ID
        /// </summary>
        public string ExternalRefID { get; set; }
        /// <summary>
        /// 执行次数
        /// </summary>
        public int RunNumber { get; set; }
        /// <summary>
        /// 业务类型(1:消费积分)
        /// </summary>
        public int BusinessType { get; set; }
        /// <summary>
        ///是否成功
        /// </summary>
        public bool IsSucess { get; set; }
        /// <summary>
        /// 业务执行code
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 异常提示消息
        /// </summary>
        public string ErrMessage { get; set; }
        /// <summary>
        /// 前置回调Code
        /// </summary>
        public string PreCallCode { get; set; }
        /// <summary>
        /// 前置回调异常消息
        /// </summary>
        public string PreCallErrMessage { get; set; }
        /// <summary>
        /// 后置回调Code
        /// </summary>
        public string BackCallCode { get; set; }
        /// <summary>
        /// 后置回调异常消息
        /// </summary>
        public string BackCallErrMessage { get; set; }
        /// <summary>
        /// 任务执行前时间
        /// </summary>
        public DateTime ExecuteBeforeTime { get; set; }
        /// <summary>
        /// 任务执行后时间
        /// </summary>
        public DateTime ExecuteAfterTime { get; set; }
        


        #region 基础字段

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

        public EventBusTaskLog()
        {
            DateTime now = DateTime.Now;
            CreateTime = now;
            UpdateTime = now;
            Code = "1";
            PreCallCode = "1";
            BackCallCode = "1";
        }

    }
}
