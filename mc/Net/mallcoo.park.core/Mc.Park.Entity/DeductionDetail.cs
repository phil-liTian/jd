using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 抵扣详情
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DeductionDetail
    {
        /// <summary>
        /// 抵扣类型
        /// </summary>
        public DeductionType Type { get; set; }

        /// <summary>
        /// 抵扣标识 （积分为积分数，其他均为ID）
        /// </summary>
        public string Identify { get; set; }

        /// <summary>
        /// 抵扣时长
        /// </summary>
        public int Minutes { get; set; }

        /// <summary>
        /// 抵扣金额
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 抵扣字段
        /// 商场补贴:1 会员权益:2  商场停车券:3 商场积分:4 付费会员权益:5 停车随机立减优惠:6 停车费减免:7 新能源车缴费优惠:8
        /// 商场积分抵扣Pro:9 会员停车优惠Pro:10
        /// </summary>
        public string OrderRecord { get; set; }

        /// <summary>
        /// 第三方优惠类型时候，显示该字段，为优惠项
        /// </summary>
        public string RightsName { get; set; }

        public DeductionDetail() { }

        public DeductionDetail(DeductionType type, string identify, int minutes, int amount)
        {
            Type = type;
            Identify = identify;
            Minutes = minutes;
            Amount = amount;
        }

        public DeductionDetail(DeductionType type, string identify, int minutes, int amount,string orderRecord,string rightsName):this(type,identify,minutes,amount)
        {
            OrderRecord = orderRecord;
            RightsName = rightsName;
        }

        public override string ToString()
        {
            return string.Format("<Amount>{3}</Amount><Identify>{0}</Identify><Minutes>{2}</Minutes><Type>{1}</Type><OrderRecord>{4}</OrderRecord>"
                , Identify, (int)Type, Minutes, Amount, OrderRecord);
        }

        public DeductionDetail DeepClone()
        {
            return new DeductionDetail
            {
                Type = this.Type,
                Identify = this.Identify,
                Minutes = this.Minutes,
                Amount = this.Amount
            };
        }

        public DeductionDetail ConvertAmount(DeductionDetail detail)
        {
            return new DeductionDetail
            {
                Type = detail.Type,
                Identify = detail.Identify,
                Minutes = detail.Minutes,
                Amount = (int)Math.Round(detail.Amount / (double)100.0, 2, MidpointRounding.AwayFromZero)
            };
        }
    }
}
