using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 酉无忌送祝福活动
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WineBlessActivity : BaseEntity, Repository.IEntity.IAutoIncr<long>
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
        /// 参与活动配置ID
        /// </summary>
        public long ActConfigID { get; set; }
        /// <summary>
        /// 活动期数标识
        /// </summary>
        public string ActConfigRoundNo { get; set; }

        /// <summary>
        /// 发起人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 发起人昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 发起人头像
        /// </summary>
        public string HeadImg { get; set; }

        /// <summary>
        /// 发起人手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        ///是否分享官
        /// </summary>
        public bool IsDistributor { get; set; }

        /// <summary>
        /// 首次发起时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FirstTime { get; set; }
        /// <summary>
        /// 最后一次发起时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastTime { get; set; }
        /// <summary>
        /// 最后一次接受祝福时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? LastAcceptTime { get; set; }
        /// <summary>
        /// 接受祝福总数
        /// </summary>
        public int AcceptSum { get; set; }
        /// <summary>
        /// 祝福榜排序
        /// </summary>
        public int BlessSortNum { get; set; }
        /// <summary>
        /// 获得券数量
        /// </summary>
        public int GetCouponSum { get; set; }
        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public WineBlessActivity()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
