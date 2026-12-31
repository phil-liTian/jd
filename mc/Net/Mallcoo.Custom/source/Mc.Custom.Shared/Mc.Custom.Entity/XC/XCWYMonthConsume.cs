using Mc.Custom.Enum.XC;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XC
{
    /// <summary>
    /// 新城集团
    /// 消费者 月度消费账单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class XCWYMonthConsume : LIDEntity
    {
        /// <summary>
        /// 账单时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BillingTime { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 消费总金额
        /// </summary>
        public double TotalAmount { get; set; }
        /// <summary>
        /// 消费总积分
        /// </summary>
        public double TotalBonus { get; set; }
        /// <summary>
        /// 消费店铺数
        /// </summary>
        public int ShopCount { get; set; }
        /// <summary>
        /// 消费商户列表
        /// </summary>
        public List<ConsumerShop> ShopList { get; set; }
        /// <summary>
        /// 缴费停车次数
        /// </summary>
        public int ParkingPayCount { get; set; }
        /// <summary>
        ///缴费停车优惠金额
        /// </summary>
        public double ParkingPayAllowance { get; set; }
        /// <summary>
        /// 消费等级标签
        /// </summary>
        public ConsumeLevel ConsumeLevel { get; set; }
        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
    /// <summary>
    /// 消费商户信息
    /// </summary>
    public class ConsumerShop
    {
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
    }


}
