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
    /// 票据实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Ticket : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商户端主键ID
        /// </summary>
        public long ShopTicketID { get; set; }

        /// <summary>
        /// 队列ID
        /// </summary>
        public long TicketQueueID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 应用类型
        /// </summary>
        public int AppType { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>		
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 座位类型ID
        /// </summary>		
        public long SitInfoID { get; set; }

        /// <summary>
        /// 票据类型
        /// </summary>		
        public TicketType TicketType { get; set; }

        /// <summary>
        /// 票号
        /// </summary>
        public int TicketNum { get; set; }

        /// <summary>
        /// 显示号码
        /// </summary>
        public string TicketDisplay { get; set; }

        /// <summary>
        /// 领号时间
        /// </summary>		
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime TicketDate { get; set; }

        /// <summary>
        /// 日期毫秒数
        /// </summary>
        public long MillisecondsTime { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 排号平台
        /// </summary>
        public QueuePlatForm QueuePlatForm { get; set; }

        /// <summary>
        /// 来源平台用户ID
        /// </summary>
        public string PartyUID { get; set; }

        /// <summary>
        /// 来源平台的TicketID
        /// </summary>
        public string PartyTicketID { get; set; }

        /// <summary>
        /// 来源平台的座位类型
        /// </summary>
        public string PartySitName { get; set; }

        /// <summary>
        /// 这个票还需等待数，暂时给第三方用
        /// </summary>
        public int WaitCount { get; set; }
        /// <summary>
        /// 预计等待时间
        /// </summary>
        public string WaitTime { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>       
        public string Mobile { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>       
        public string UserName { get; set; }

        /// <summary>
        ///人数
        /// </summary>
        public int PeopleNum { get; set; }

        /// <summary>
        /// 提前通知数
        /// </summary>		
        public int PreNotifyNum { get; set; }

        /// <summary>
        /// 票据状态;
        /// </summary>
        public TicketStatus TicketStatus { get; set; }

        /// <summary>
        /// 是否通知
        /// </summary>
        public bool IsNotified { get; set; }

        /// <summary>
        /// 叫号时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CallingTime { get; set; }

        #region other

        /// <summary>
        /// 状态
        /// </summary>		
        public Status Status { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 积分信息
        /// </summary>
        public BonusRecord BonusRecord { get; set; }

        /// <summary>
        /// 取消是否退还积分
        /// </summary>
        public bool  IsCancelReturnBonus { get; set; }

        /// <summary>
        /// 是否是vip排号
        /// </summary>
        public bool IsVipQueue { get; set; }
        /// <summary>
        /// 排号是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        #endregion

        /// <summary>
        /// 订单状态
        /// </summary>
        public TicketOrderStatus OrderStatus { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public Ticket()
        {
            Status = Status.Normal;
            IsNotified = false;
            TicketStatus = TicketStatus.Normal;
            CallingTime = null;
            UpdateTime = DateTime.Now;
            IsSuccess = true;
        }


    }
}
