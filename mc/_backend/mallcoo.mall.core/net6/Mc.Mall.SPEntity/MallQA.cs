using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 商场反馈互动 
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallQA : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场id 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户头像
        /// </summary>
        public string UserPhoto { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string UserNickName { get; set; }

        /// <summary>
        /// 用户手机
        /// </summary>
        public string UserMobile { get; set; }

        /// <summary>
        /// 用户会员卡号
        /// </summary>
        public string UserCardNo { get; set; }

        /// <summary>
        /// 反馈内容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 图片列表
        /// </summary>
        public List<Photo> PhotoList { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 是否读取
        /// </summary>
        public bool IsRead { get; set; }

        /// <summary>
        ///是否已回复
        /// </summary>
        public bool IsReply { get; set; }

        /// <summary>
        /// 回复内容
        /// </summary>
        public string ReContent { get; set; }

        /// <summary>
        /// 回复图片列表
        /// </summary>
        public List<Photo> RePhotoList { get; set; }

        /// <summary>
        /// 回复人名称
        /// </summary>
        public string ReUserName { get; set; }

        /// <summary>
        /// 回复人ID
        /// </summary>
        public long ReUserID { get; set; }

        /// <summary>
        /// 回复时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ReTime { get; set; }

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
        /// 标签ID
        /// </summary>
        public List<long> LableID { get; set; }

        /// <summary>
        /// 反馈来源    1.用户端，2.客服台
        /// </summary>

        public int SourceType { get; set; }

        /// <summary>
        /// 称呼/姓名
        /// </summary>
        public string UserName        { get; set; }


        public MallQA()
        {
            SourceType = 1;
            IsRead = false;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
        [BsonIgnoreExtraElements]
        public class Photo
        {
            /// <summary>
            ///图片相对路径
            /// </summary>
            public string Url;
            /// <summary>
            /// 图片宽度
            /// </summary>
            public int Width;
            /// <summary>
            /// 图片高度
            /// </summary>
            public int Height;
        }
        }

    ///// <summary>
    ///// 消息
    ///// </summary>
    //[Serializable]
    //[BsonIgnoreExtraElements]
    //public class MallQAMessage
    //{
    //    /// <summary>
    //    /// GUID
    //    /// </summary>       
    //    public long ID { get; set; }
    //    public long MallID { get; set; }
    //    public long UID { get; set; }

    //    /// <summary>
    //    /// 类型
    //    /// </summary>
    //    public QAType Type { get; set; }

    //    /// <summary>
    //    /// 内容
    //    /// </summary>
    //    public string Content { get; set; }

    //    /// <summary>
    //    /// 时间
    //    /// </summary>
    //    [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
    //    public DateTime CreateTime { get; set; }

    //    /// <summary>
    //    /// 创建人姓名
    //    /// </summary>
    //    public string Creator { get; set; }

    //    /// <summary>
    //    /// 创建人ID
    //    /// </summary>
    //    public long? CreatorID { get; set; }

    //    /// <summary>
    //    /// 图片列表
    //    /// </summary>
    //    public List<Photo> PhotoList { get; set; }

    //    /// <summary>
    //    /// 构造函数
    //    /// </summary>
    //    /// <param name="id"></param>
    //    /// <param name="type"></param>
    //    /// <param name="content"></param>
    //    /// <param name="createtime"></param>
    //    public MallQAMessage()
    //    {
    //        CreateTime = DateTime.Now;
    //    }
    //}
}
