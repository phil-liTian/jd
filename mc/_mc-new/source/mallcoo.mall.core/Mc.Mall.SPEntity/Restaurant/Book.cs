using Mc.Mall.Enum;
using Mc.Mall.Enum.Restaurant;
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
    /// 预定
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Book : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商户端主键ID
        /// </summary>
        public long ShopBookID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>		
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>		
        public string ShopName { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 第三方商户ID
        /// </summary>
        public string ThirdPartyShopID { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public BookStatus Status { get; set; }
        /// <summary>
        /// 预定位置
        /// </summary>
        public BookPosition Position { get; set; }
        /// <summary>
        /// 预定时间(毫秒)
        /// </summary>
        public long MillisecondsTime { get; set; }
        /// <summary>
        /// 预定时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BookingTime { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public GenderType Gender { get; set; }
        /// <summary>
        /// 人数
        /// </summary>
        public int PeopleNumber { get; set; }
        /// <summary>
        /// 电话
        /// </summary>
        public string Phone { get; set; }
        /// <summary>
        /// 市别
        /// </summary>
        public int APM { get; set; }
        /// <summary>
        /// 预付定金
        /// </summary>
        public double PrepayAmount { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 用户主动更新，还是推送更新
        /// </summary>
        public string UpdateParty { get; set; }
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }
        /// <summary>
        /// 积分信息
        /// </summary>
        public BonusRecord BonusRecord { get; set; }
        /// <summary>
        /// 来源平台的订单ID
        /// </summary>
        public string PartyBookID { get; set; }
        /// <summary>
        /// 排号平台
        /// </summary>
        public QueuePlatForm BookPlatForm { get; set; }
        /// <summary>
        /// 商户状态
        /// </summary>
        public string OnlineStatus { get; set; }

        public Book()
        {
            BookPlatForm = QueuePlatForm.MeiWeiBuYongDeng;
        }
    }
}
