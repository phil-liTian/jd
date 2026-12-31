using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 表业务操作记录(商场状态)
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BzOperateLog : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        ///操作表
        /// </summary>
        public TableType TableType { get; set; }

        /// <summary>
        ///变更前状态
        /// </summary>
        public Status BeforeStatus { get; set; }

        /// <summary>
        ///变更后状态
        /// </summary>
        public Status AfterStatus { get; set; }

        /// <summary>
        ///创建时间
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
        ///操作描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        ///备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public BzOperateLog()
        {
            CreateTime = DateTime.Now;
        }

    }
    

}
