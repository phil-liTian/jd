using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.LaXin
{
    /// <summary>
    /// 员工分享官拉新活动配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class StaffLaXinActConfig:BaseEntity, Repository.IEntity.IAutoIncr<long>
    {

        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动参与名额
        /// </summary>
        public int Qty { get; set; }

        /// <summary>
        /// 活动参与剩余名额
        /// </summary>
        public int RemainQty { get; set; }

        /// <summary>
        /// 分享次数
        /// </summary>
        public int ShareQty { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string Batch { get;set; }

        /// <summary>
        /// 起始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }


        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public StaffLaXinActConfig()
        {
            CreateTime = DateTime.Now;
            UpdateTime  = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
