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
    /// 大礼包
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GiftPackage: IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键  
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 优惠关联ID
        /// </summary>
        public long PID { get; set; }

        /// <summary>
        /// 是否开启礼包
        /// </summary>
        public bool IsOpenPackage { get; set; }

        /// <summary>
        /// 有效期开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartDate { get; set; }

        /// <summary>
        /// 有效期结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndDate { get; set; }

        /// <summary>
        /// 礼包领取条件
        /// </summary>
        public GetCondition GetCondition { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 礼包类型
        /// </summary>
        public GiftPackageType GiftPackageType { get; set; }
        /// <summary>
        /// 可显示领取天数（领取有效期）
        /// </summary>
        public int GetDays { get; set; }

        /// <summary>
        ///记录创建时间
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
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        public GiftPackage()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
                
        }
    }
}
