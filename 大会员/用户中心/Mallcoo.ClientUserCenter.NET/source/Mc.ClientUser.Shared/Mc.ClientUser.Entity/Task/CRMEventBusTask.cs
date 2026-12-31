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
    [BsonIgnoreExtraElements]
    public class CRMEventBusTask : IAutoIncr<long>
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
        ///CRM用户ID
        /// </summary>
        public string CrmUserID { get; set; }
        /// <summary>
        ///手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// CRM类型(1:CRM2.0; 2:CRM3.0)
        /// </summary>
        public int CRMType { get; set; }
        /// <summary>
        /// 执行次数
        /// </summary>
        public int RunNumber { get; set; }
        /// <summary>
        /// 业务类型(1:积分清零预提醒; 2:积分清零,3:积分变更,4:会员开卡)
        /// </summary>
        public int BusinessType { get; set; }
        /// <summary>
        /// 业务数据
        /// </summary>
        public object BusData { get; set; }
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

        public CRMEventBusTask()
        {
            ProcessState = ProcessState.NotProcess;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
