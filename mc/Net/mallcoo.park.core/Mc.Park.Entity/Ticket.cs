using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    [BsonIgnoreExtraElements]
    public class Ticket : IEntity<string>
    {

        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        ///  
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///  销售日期
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        ///  销售时间
        /// </summary>
        public string Time { get; set; }

        /// <summary>
        ///  销售店铺号
        /// </summary>
        public string ShopNo { get; set; }

        /// <summary>
        ///  收银机号
        /// </summary>
        public string CashNo { get; set; }

        /// <summary>
        ///  销售单号
        /// </summary>
        public string TradeNo { get; set; }

        /// <summary>
        ///  金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        ///  创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///  核销状态
        /// </summary>
        public VerifyStatus Status { get; set; }

        /// <summary>
        ///  更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Ticket()
        {
            MallID = 0;
            Amount = 0;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = VerifyStatus.NotVerify;

        }
    }
}
