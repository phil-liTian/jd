using Mallcoo.Lib.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 酉无忌送祝福活动祝福明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WineBlessActivityDetails : BaseEntity, IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 祝福Code，GUID格式
        /// </summary>
        public string BlessCode { get; set; }
        /// <summary>
        /// 参与活动配置ID
        /// </summary>
        public long ActConfigID { get; set; }
        /// <summary>
        /// 活动期数标识
        /// </summary>
        public string ActConfigRoundNo { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 祝福发起人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 祝福发起人昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 祝福发起人用户中心昵称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 祝福发起人头像
        /// </summary>
        public string HeadImg { get; set; }

        /// <summary>
        /// 祝福发起人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        ///祝福发起人是否为分享官
        /// </summary>
        public bool IsDistributor { get; set; }

        /// <summary>
        /// 祝福首次发起时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FirstTime { get; set; }
        /// <summary>
        /// 祝福语
        /// </summary>
        public string BlessMsg { get; set; }
        /// <summary>
        /// 祝福是否已经被接受
        /// </summary>
        public bool IsAccetpBless { get; set; }

        /// <summary>
        /// 祝福接受人ID
        /// </summary>
        public long AcceptUID { get; set; }

        /// <summary>
        /// 祝福接受人昵称
        /// </summary>
        public string AcceptNickName { get; set; }

        /// <summary>
        /// 祝福接受人头像
        /// </summary>
        public string AcceptHeadImg { get; set; }

        /// <summary>
        /// 祝福接受人手机号
        /// </summary>
        public string AcceptMobile { get; set; }
        /// <summary>
        /// 祝福接收人用户中心昵称
        /// </summary>
        public string AcceptUserName { get; set; }
        /// <summary>
        /// 祝福首次收下时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? FirstAcceptTime { get; set; }
        /// <summary>
        /// 祝福发起人是否获得券
        /// </summary>
        public bool IsGetCoupon { get; set; }
        /// <summary>
        /// 祝福接受人是否获得券
        /// </summary>
        public bool IsAcceptBless { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public WineBlessActivityDetails()
        {
            BlessCode = Guid.NewGuid().ToString("N");
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
