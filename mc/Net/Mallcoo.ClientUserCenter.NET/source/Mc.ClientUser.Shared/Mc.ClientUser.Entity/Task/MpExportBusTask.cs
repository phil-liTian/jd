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
    /// MP后台导出业务任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MpExportBusTask : IAutoIncr<long>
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
        /// 业务类型(1:User; 2:MallCard; 3:BonusHistoryUser; 4:ConsBonusHistory,5:posticketbonus导出,6:csticketbonus导出,7:consumebonuscheck导出,100:删除task)
        /// </summary>
        public int BusinessType { get; set; }

        /// <summary>
        /// 查询条件(Json对象)
        /// </summary>
        public string FilterExp { get; set; }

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
        /// 执行次数
        /// </summary>
        public int RunNumber { get; set; }

        /// <summary>
        /// 是否锁定（推送TSP之后更改为True）
        /// </summary>
        public bool IsLocked { get; set; }

        /// <summary>
        ///MP后台用户ID
        /// </summary>
        public long MpUserID { get; set; }

        /// <summary>
        ///MP导出表ID
        /// </summary>
        public long ExportExcelID { get; set; }

        /// <summary>
        ///导出数
        /// </summary>
        public long ExportCount { get; set; }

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
        public MpExportBusTask()
        {
            ProcessState = ProcessState.NotProcess;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
