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
    /// 评论
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class Comment : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 评论人猫酷号
        /// </summary>
        public long UID;

        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName;

        /// <summary>
        /// 用户手机
        /// </summary>
        public string UserMobile;

        /// <summary>
        /// 用户会员卡号
        /// </summary>
        public string UserCardNo;

        /// <summary>
        /// 头像
        /// </summary>
        public string UserAvatar;

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID;

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName;

        /// <summary>
        /// 评论类别
        /// </summary>
        public CommentType CommentType;

        /// <summary>
        /// 关联ID
        /// </summary>
        public long? RID;

        /// <summary>
        /// (关联类型：如：ShopType商户类型)
        /// </summary>
        public int? RType;

        /// <summary>
        ///关联名称
        /// </summary>
        public string RName;

        /// <summary>
        /// 酷评,10分制
        /// </summary>
        public float Score;

        /// <summary>
        ///评论内容
        /// </summary>
        public string Content;

        /// <summary>
        ///相关照片（可上传多张图片，以“，”分隔）
        /// </summary>
        public string Photo;

        /// <summary>
        /// ip地址
        /// </summary>
        public string IP;

        /// <summary>
        /// 统计时间
        /// </summary>
        public long MillisecondsTime;

        /// <summary>
        ///评论时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CommentTime;

        /// <summary>
        /// 评论来源,1：安卓，2：IOS，3：Web
        /// </summary>
        public DataSource Source;

        /// <summary>
        ///状态
        /// </summary>
        public Status Status;

        /// <summary>
        ///是否已回复
        /// </summary>
        public bool IsReply;

        /// <summary>
        ///回复内容
        /// </summary>
        public string ReplyContent;

        /// <summary>
        /// 人均消费
        /// </summary>
        public double PerPay;

        /// <summary>
        ///回复人ID
        /// </summary>
        public long ReplyUserID;

        /// <summary>
        ///回复人名称
        /// </summary>
        public string ReplyUser;

        /// <summary>
        ///回复时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ReplyTime;

        /// <summary>
        /// 地区名称
        /// </summary>
        public string City;

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime;

        /// <summary>
        ///修改人ID
        /// </summary>
        public long? UpdatorID;

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator;

        /// <summary>
        /// 构造函数
        /// </summary>
        public Comment()
        {
            CommentTime = DateTime.Now;
            DateTime minValue = new DateTime(1970, 1, 1);
            MillisecondsTime = Convert.ToInt64(Math.Floor((CommentTime.Date - minValue).TotalMilliseconds));
            Status = Status.Normal;
            IsReply = false;
        }
    }
}
