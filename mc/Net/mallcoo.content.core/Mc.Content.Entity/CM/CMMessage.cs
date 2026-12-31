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
    /// 客户留言
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CMMessage : IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 用户ID   
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 真实姓名   
        /// </summary>
        public string UserRealName { get; set; }

        /// <summary>
        /// 用户手机号   
        /// </summary>
        public string UserMobile { get; set; }

        /// <summary>
        /// 会员卡号   
        /// </summary>
        public string MallCardNo { get; set; }

        /// <summary>
        /// 客户经理ID   
        /// </summary>
        public long? ManagerID { get; set; }

        /// <summary>
        /// 账号ID   
        /// </summary>
        public long? CmsUserID { get; set; }

        /// <summary>
        /// 账号   
        /// </summary>
        public string CmsUserName { get; set; }

        /// <summary>
        /// 真实姓名  
        /// </summary>
        public string ManagerRealName { get; set; }

        /// <summary>
        /// 昵称   
        /// </summary>
        public string ManagerNickName { get; set; }

        /// <summary>
        /// 客户经理手机号   
        /// </summary>
        public string ManagerMobile { get; set; }

        /// <summary>
        /// 留言内容   
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 是否已读   
        /// </summary>
        public bool IsRead { get; set; }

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
        /// 创建时间   
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改时间   
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CMMessage()
        {
            IsRead = false;
            IsDelete = false;
            Status = Status.Normal;
            CreateTime = DateTime.Now;
        }
    }
}
