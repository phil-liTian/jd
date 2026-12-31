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
    [Serializable]
    [BsonIgnoreExtraElements]
    public class GroupItem : IAutoIncr<long>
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
        #endregion

        #region 状态
        /// <summary>
        /// 参团状态
        /// </summary>
        public OfferedGroupStatus OfferedStatus { get; set; }

        /// <summary>
        /// 拼团状态
        /// </summary>
        public GroupStatus GroupStatus { get; set; }

        #endregion

        #region 订单信息
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        ///拼团ID
        /// </summary>
        public long GroupId { get; set; }
        #endregion

        #region  用户信息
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
        /// 用户身份(团长或者团员)
        /// </summary>
        public GroupIdentityType IdentityType { get; set; }

        #endregion

        #region 时间
        /// <summary>
        /// 下单时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 参团成功时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OffertdSuccessTime { get; set; }
        /// <summary>
        /// 参团失败时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OfferedFailedTime { get; set; }
        #endregion
    }
}
