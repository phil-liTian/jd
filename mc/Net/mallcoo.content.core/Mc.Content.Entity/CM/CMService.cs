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
    /// 服务记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CMService : IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 服务记录单号   
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// 用户ID   
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 真实姓名   
        /// </summary>
        public string UserRealName { get; set; }

        /// <summary>
        /// 手机号   
        /// </summary>
        public string UserMobile { get; set; }

        /// <summary>
        /// 会员卡号   
        /// </summary>
        public string MallCardNo { get; set; }

        /// <summary>
        /// 服务类型枚举   
        /// </summary>
        public ServiceType ServiceType { get; set; }

        /// <summary>
        /// 服务开始时间 
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ServiceStartTime { get; set; }

        /// <summary>
        /// 服务结束时间   
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ServiceEndTime { get; set; }

        /// <summary>
        /// 服务描述   
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 服务状态   
        /// </summary>
        public ServiceStatus ServiceStatus { get; set; }

        /// <summary>
        /// 图片地址   
        /// </summary>
        public string PhotoList { get; set; }
        

        /// <summary>
        /// 客户经理ID  
        /// </summary>
        public long ManagerID { get; set; }

        /// <summary>
        /// 客户经理账号ID 
        /// </summary>
        public long CmsUserID { get; set; }

        /// <summary>
        /// 客户经理账号   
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
        /// 构造函数
        /// </summary>
        public CMService()
        {
            IsDelete = false;
            Status = Status.Normal;
            ServiceStatus = ServiceStatus.NoComplete;
            CreateTime = DateTime.Now;
        }

    }
}
