using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity.Task
{
    /// <summary>
    /// 修改手机号业务异步任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ChangeMobileBusTask : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 当前手机号
        /// </summary>
        public string OldMobile { get; set; }
        /// <summary>
        /// 新手机号
        /// </summary>
        public string NewMobile { get; set; }
        /// <summary>
        /// 执行次数
        /// </summary>
        public int RunNumber { get; set; }
        /// <summary>
        ///执行状态
        /// </summary>
        public ProcessState ProcessState { get; set; }
        /// <summary>
        /// 异常提示消息
        /// </summary>
        public string ErrMessage { get; set; }
        /// <summary>
        ///任务执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RunTime { get; set; }

        /// <summary>
        /// 是否锁定（推送TSP之后更改为True）
        /// </summary>
        public bool IsLocked { get; set; }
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
        /// <summary>
        /// 构造函数
        /// </summary>
        public ChangeMobileBusTask()
        {
            ProcessState = ProcessState.NotProcess;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
