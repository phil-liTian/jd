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
    /// 员工分享官送酒拉新活动记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class StaffLaXinActivity: BaseEntity,Repository.IEntity.IAutoIncr<long>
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
        /// 活动配置ID
        /// </summary>
        public long ActConfigID { get; set; }

        /// <summary>
        /// 员工分享官ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string Batch { get; set; }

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
        /// 完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CompletedTime { get; set; }

        /// <summary>
        /// 总分享次数
        /// </summary>
        public int ShareTotalQty { get; set; }

        /// <summary>
        /// 已分享次数
        /// </summary>
        public int SharedQty { get; set; }


        /// <summary>
        /// 剩余分享次数
        /// </summary>
        public int RemainShareQty { get; set; }

        /// <summary>
        /// 是否完成
        /// </summary>
        public bool IsCompleted { get; set; }

        /// <summary>
        /// 是否无资格（若无库存后，后面加入库存，员工分享官进入页面时，再次发放分享奖励）
        /// </summary>
        public bool NoCertifcate { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public StaffLaXinActivity()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
