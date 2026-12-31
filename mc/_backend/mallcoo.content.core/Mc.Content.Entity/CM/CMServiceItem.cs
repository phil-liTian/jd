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
    /// 服务事项
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CMServiceItem : IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 服务ID   
        /// </summary>
        public long ServiceID { get; set; }


        /// <summary>
        /// 用户ID   
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 服务事项类型   
        /// </summary>
        public ItemType ItemType { get; set; }

        /// <summary>
        /// 客户消费   
        /// </summary>
        public ItemConsume ItemConsume { get; set; }

        /// <summary>
        /// 代客泊车/代客取车      
        /// </summary>
        public ItemPark ItemPark { get; set; }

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
        /// 构造函数
        /// </summary>
        public CMServiceItem()
        {
            IsDelete = false;
            Status = Status.Normal;
            CreateTime = DateTime.Now;
        }

    }
}
