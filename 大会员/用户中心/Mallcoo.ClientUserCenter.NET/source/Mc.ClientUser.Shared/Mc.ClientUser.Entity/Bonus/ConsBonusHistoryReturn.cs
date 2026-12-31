using Mc.ClientUser.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 退消费积分记录（目前给第三方上传数据试用）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ConsBonusHistoryReturn : IAutoIncr<long>
    { /// <summary>
      /// 编号
      /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 积分动作类型
        /// </summary>
        public BonusAction BonusAction { get; set; }
        /// <summary>
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }
        /// <summary>
        /// 商家Code
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        ///用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 消费交易单号
        /// </summary>
        public string ConsumeTradeNo { get; set; }
        /// <summary>
        /// 退货时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ReturnTime { get; set; }
        /// <summary>
        /// 退货金额
        /// </summary>
        public double? ReturnAmount { get; set; }
        /// <summary>
        /// 退货积分
        /// </summary>
        public double ReturnBonus { get; set; }
        /// <summary>
        /// 第三方会员卡ID
        /// </summary>
        public string CardID { get; set; }
        /// <summary>
        /// 交易编号
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        public ConsBonusHistoryReturn()
        {
            CreateTime = DateTime.Now;
        }
    }
}
