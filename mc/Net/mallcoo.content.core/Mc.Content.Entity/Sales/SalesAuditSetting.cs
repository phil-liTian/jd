using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Content.Entity.Sales
{
    /// <summary>
    /// 审核配置-商场是否开启审核分组
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class SalesAuditSetting : IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 是否打开配置[默认不开启]
        /// </summary>
        public bool IsOpenAuditGroup { get; set; } = false;
        /// <summary>
        /// 状态【-1、删除；0、冻结；1、正常】
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人（上传者）
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///  修改人ID 
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 构造
        /// </summary>
        public SalesAuditSetting()
        {
            IsOpenAuditGroup = false;
        }

        public SalesAuditSetting(long mallID, bool isOpenAuditGroup, long userID, string userName)
        {
            MallID = mallID;
            IsOpenAuditGroup = isOpenAuditGroup;
            Remark = "";
            CreatorID = userID;
            Creator = userName;
            CreateTime = DateTime.Now;
            UpdatorID = userID;
            Updator = userName;
            UpdateTime = DateTime.Now;
            Status = 1;
        }
    }
}
