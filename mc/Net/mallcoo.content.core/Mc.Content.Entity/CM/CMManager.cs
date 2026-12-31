using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.Enum.CM;
using Mc.Content.Enum.Common;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.Content.Entity.CM
{
    /// <summary>
    /// 客户经理
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CMManager : IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 账号ID   
        /// </summary>
        public long CmsUserID { get; set; }

        /// <summary>
        /// 账号   
        /// </summary>
        public string CmsUserName { get; set; }

        /// <summary>
        /// 真实姓名   
        /// </summary>
        public string RealName { get; set; }

        /// <summary>
        /// 昵称   
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 手机号   
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 微信   
        /// </summary>
        public string WeChat { get; set; }

        /// <summary>
        /// 邮箱   
        /// </summary>
        public string Email { get; set; }


        /// <summary>
        /// 格言/座右铭   
        /// </summary>
        public string Motto { get; set; }

        /// <summary>
        /// 标签   
        /// </summary>
        public List<string> Labels { get; set; }

        /// <summary>
        /// 角色类型类型ID   
        /// </summary>
        public RoleType RoleType { get; set; }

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
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改人ID   
        /// </summary>
        public long? UpdatorID { get; set; }

        /// <summary>
        /// 修改人   
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 修改时间   
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 备注   
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 点赞数   
        /// </summary>
        public int Land { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CMManager() {
            IsDelete = false;
            Status = Status.Normal;
            CreateTime = DateTime.Now;
        }
    }
}
