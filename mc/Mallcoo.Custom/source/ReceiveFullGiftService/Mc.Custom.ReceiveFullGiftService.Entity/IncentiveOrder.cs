using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ReceiveFullGiftService.Entity
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class IncentiveOrder : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        public string OrderNumber { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long IBRID { get; set; }
        /// <summary>
        /// 礼品ID
        /// </summary>
        public long IARID { get; set; }
        /// <summary>
        /// 礼品名称
        /// </summary>
        public string IARName { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        public List<SmallTicketModel> SmallTicketList { get; set; }
        public int SendIARCount { get; set; }
        public bool IsSubtractScore { get; set; }
        public int SubtractScore { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        public int OrderState { get; set; }
        public int SendState { get; set; }
        public int ReturnOrderState { get; set; }
        public int DataSource { get; set; }
        public int State { get; set; }

        [Serializable]
        [BsonIgnoreExtraElements]
        public class SmallTicketModel
        {
            public long InnerID { get; set; }
            public string InnerSerialID { get; set; }
            public string OuterSerialID { get; set; }
            public int CommercialTypeID { get; set; }
            public string CommercialTypeName { get; set; }
            public long ShopID { get; set; }
            public string ShopName { get; set; }
            /// <summary>
            /// 商场ID
            /// </summary>
            public long MallID { get; set; }
            /// <summary>
            /// 商场名称
            /// </summary>
            public string MallName { get; set; }
            public double Money { get; set; }
            public double Bonus { get; set; }
            [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
            public DateTime TradeTime { get; set; }
        }
    }
}
