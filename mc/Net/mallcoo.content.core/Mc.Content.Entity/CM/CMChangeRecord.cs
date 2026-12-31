using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.Enum.Common;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.Content.Entity.CM
{
    /// <summary>
    /// 客户经理变更记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CMChangeRecord : IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 客户ID   
        /// </summary>
        public long CustomerID { get; set; }

        /// <summary>
        /// 用户ID   
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 真实姓名   
        /// </summary>
        public string UserRealName { get; set; }

        /// <summary>
        /// 客户经理ID（变更前）   
        /// </summary>
        public long? ManagerIDBefore { get; set; }

        /// <summary>
        /// 账号（变更前）   
        /// </summary>
        public string CmsUserNameBefore { get; set; }

        /// <summary>
        /// 真实姓名（变更前）   
        /// </summary>
        public string ManagerRealNameBefore { get; set; }

        /// <summary>
        /// 客户经理ID（变更后）   
        /// </summary>
        public long? ManagerIDAfter { get; set; }

        /// <summary>
        /// 账号（变更后）  
        /// </summary>
        public string CmsUserNameAfter { get; set; }

        /// <summary>
        /// 真实姓名（变更后）   
        /// </summary>
        public string ManagerRealNameAfter { get; set; }

        /// <summary>
        /// 商场ID   
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称   
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 状态   
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 是否删除   
        /// </summary>
        public bool IsDelete { get; set; }

        /// <summary>
        /// 创建人ID   
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人   
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 创建时间   
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// 备注   
        /// </summary>
        public string Remark { get; set; }


        /// <summary>
        /// 构造函数
        /// </summary>
        public CMChangeRecord()
        {
            IsDelete = false;
            Status = Status.Normal;
            CreateTime = DateTime.Now;
        }
    }
}
