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
    /// 批量上传task(暂User.MP后台会员工具使用)操作日志
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BatchUploadTaskLog : IAutoIncr<long>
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
        /// 任务关联ID
        /// </summary>
        public long RefID { get; set; }
        /// <summary>
        /// 业务类型(1:批量修改会员信息,2:批量打标签,3:批量开卡)
        /// </summary>
        public int BusinessType { get; set; }
        /// <summary>
        /// 操作类型
        /// </summary>
        public BatchUploadHandleType HandleType { get; set; }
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
        /// 任务执行前时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteBeforeTime { get; set; }
        /// <summary>
        /// 任务执行后时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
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

        public BatchUploadTaskLog()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ExecuteBeforeTime = DateTime.Now;
            ExecuteAfterTime = DateTime.Now;
        }
    }
}
