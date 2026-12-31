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
    /// 券权益
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CouponRightsSet : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券类型 1|代金券
        /// </summary>
        public int CouponType { get; set; }

        /// <summary>
        /// 券使用限制  1:每天x张|2:每次(单)x张|0:不限
        /// </summary>
        public int CouponLimitType { get; set; } = 0;

        /// <summary>
        /// 券使用限制 设定每天使用张数
        /// </summary>
        public int CouponUseNumber { get; set; }

        /// <summary>
        /// 券使用限制 设定每次使用张数
        /// </summary>
        public int CouponUseNumberEverytime { get; set; }

        /// <summary>
        /// 是否智选
        /// </summary>
        public bool IsIntellegent { get; set; }

        #region 创建更新信息及状态
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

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
        #endregion
        /// <summary>
        /// 无参构造
        /// </summary>
        public CouponRightsSet()
        {
            Status = Status.Normal;
            CreateTime = UpdateTime = DateTime.Now;
            CouponType = 1;
        }
    }
}
