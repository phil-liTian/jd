using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 新鸿基  券规则设置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XHJParkCouponSet : IAutoIncr<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 停车券 是否智选
        /// </summary>
        public bool CouponIsIntellegent { get; set; }

        /// <summary>
        /// 停车券 是否允许超过实付
        /// </summary>
        public bool CouponCanExceed { get; set; }

        /// <summary>
        /// 券使用限制  1:每天x张|0:不限|2:每次使用
        /// </summary>
        public int CouponLimitType { get; set; }

        /// <summary>
        /// 券使用限制 设定每天使用张数
        /// </summary>
        public int CouponUseNumber { get; set; }

        /// <summary>
        /// 券使用限制 设定每次使用张数
        /// </summary>
        public int CouponUseNumberEveryTime { get; set; }

        /// <summary>
        /// 使用次数限制, 0：不限制；1：每日最多使用
        /// </summary>
        public int LimitMemberType { get; set; }

        /// <summary>
        /// 限制使用次数
        /// </summary>
        public long LimitMemberCount { get; set; }

        /// <summary>
        /// 会员等级限制，主要用到卡等级ID
        /// </summary>
        public List<MemberRight> CardLimitList { get; set; }

        /// <summary>
        /// 绑定频次 0：每日；1：每周；2：每月
        /// </summary>
        public int LimitType { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        public XHJParkCouponSet()
        {
            CreateTime = DateTime.Now;
        }
    }
}
