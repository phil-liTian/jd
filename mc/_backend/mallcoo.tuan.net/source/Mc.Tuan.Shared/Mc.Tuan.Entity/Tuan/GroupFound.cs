using Mc.Tuan.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    //拼团信息表
    [Serializable]
    [BsonIgnoreExtraElements]
    public  class GroupFound :IAutoIncr<long>
    {
        /// <summary>
        ///主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        #region 团购信息
        /// <summary>
        /// 团购Id
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 团购名称
        /// </summary>
        public string TuanName { get; set; }
        /// <summary>
        /// 成团人数
        /// </summary>
        public int GroupPeopleNumber { get; set; }
        /// <summary>
        /// 参团人数
        /// </summary>
        public int OfferedNumber { get; set; }
        /// <summary>
        /// 是否有拼主价
        /// </summary>
        public GroupMasterPriceType? HasMasterPriceType { get; set; }

        #endregion

        #region 状态
        /// <summary>
        /// 拼团状态
        /// </summary>
        public GroupStatus GroupStatus  { get; set; }

        #endregion

        #region 时间
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 拼团成功时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FormSuccessTime { get; set; }
        /// <summary>
        /// 拼团失败时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FormFailedTime { get; set; }
        /// <summary>
        /// 拼团截止时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpireTime { get; set; }
        /// <summary>
        /// 开团时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OpenGroupTime { get; set; }
        #endregion

        #region  团长信息

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 用户Id
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 成团方式
        /// </summary>
        public FoundGroupWayType? FoundGroupWay { get; set; }

        #endregion


    }
}
