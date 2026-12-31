using Mc.Mall.Enum;
using Mc.Mall.Enum.Ics;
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
    /// 智能客服账号表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class IcsAccount : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 机器人链接
        /// </summary>
        public string RobotUrl { get; set; }

        /// <summary>
        /// 机器人ID
        /// </summary>
        public string RobotId { get; set; }

        /// <summary>
        /// 机器人租户ID
        /// </summary>
        public string RobotTenantId { get; set; }

        /// <summary>
        /// 租户管理员账号
        /// </summary>
        public string TenantAdmin { get; set; }

        /// <summary>
        /// 租户管理员账号密码
        /// </summary>
        public string TenantPassword { get; set; }

        /// <summary>
        /// 同步状态 0|未同步 1|完成 2|同步中
        /// </summary>
        public int SyncStatus { get; set; } = 0;
        /// <summary>
        /// 同步时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SyncTime { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 应用类型
        /// </summary>
        public AppType AppType { get; set; }

        /// <summary>
        /// 机器人类型
        /// </summary>
        public RobotType RobotType { get; set; }

        /// <summary>
        /// 创建人id
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 更新者id
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新者
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 更新日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }   

        /// <summary>
        /// 账号状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 删除状态
        /// </summary>
        public bool IsDel { get; set; }


        /// <summary>
        /// 默认构造函数
        /// </summary>
        public IcsAccount()
        {
            CreateTime = DateTime.Now;
        }
    }
}
