using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 酉无忌酒局活动
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WineActivity : BaseEntity, Repository.IEntity.IAutoIncr<long>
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
        /// 组局人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 组局人昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 组局人头像
        /// </summary>
        public string HeadImg { get; set; }

        /// <summary>
        /// 组局人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 活动状态
        /// </summary>
        public WineActivityStatus ActStatus { get; set; }

        /// <summary>
        /// 酒局时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ActivityTime { get; set; }

        /// <summary>
        /// 参与人总数量
        /// </summary>
        public int ParticipantCount { get; set; }

        /// <summary>
        /// 所属省id
        /// </summary>
        public int ProvinceID { get; set; }

        /// <summary>
        /// 所属省份名称
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所属城市ID
        /// </summary>
        public int CityID { get; set; }

        /// <summary>
        /// 所属城市名称
        /// </summary>
        public string City { get; set; }

        ///// <summary>
        ///// 所属街区ID
        ///// </summary>
        //public int DistrictID { get; set; }

        ///// <summary>
        ///// 所属街区名称
        ///// </summary>
        //public string District { get; set; }

        ///// <summary>
        ///// 乡镇、街道ID
        ///// </summary>
        //public int TownID { get; set; }

        ///// <summary>
        ///// 乡镇、街道名称
        ///// </summary>
        //public string Town { get; set; }

        #region 合成酒瓶动画
        /// <summary>
        /// 合成时间（ComposedAnimate 为 true 时有值）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ComposedTime { get; set; }

        /// <summary>
        /// 合成动画（true：已触发，false：未触发）
        /// </summary>
        public bool ComposedAnimate { get; set; }
        #endregion

        #region 领券
        /// <summary>
        /// 是否已领券（true：已领券，false：未领券）
        /// </summary>
        public bool GetCoupon { get; set; }

        /// <summary>
        /// 领券时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime GetCouponTime { get; set; }
        #endregion

        /// <summary>
        /// 活动批次号
        /// </summary>
        public string ActNo { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public WineActivity()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ActStatus = WineActivityStatus.InProgress;
            ComposedTime = default(DateTime);
            Status = Status.Normal;
        }
    }
}
