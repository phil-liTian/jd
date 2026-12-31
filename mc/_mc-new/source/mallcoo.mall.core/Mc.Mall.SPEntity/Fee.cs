using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 手续费(内部类,用于其他表的字段)
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Fee
    {
        /// <summary>
        /// 支付类型
        /// </summary>
        public PayType PayType;

        /// <summary>
        /// 手续费(百分比值,单位:%)
        /// </summary>
        public double HandleFee;

        /// <summary>
        /// 服务费(单位:￥)
        /// </summary>
        public double ServiceFee;

        /// <summary>
        /// 构造函数
        /// </summary>
        public Fee()
        {
            this.PayType = PayType.AliPay;
            this.HandleFee = 2.5;
            this.ServiceFee = 1;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="payType"></param>
        /// <param name="handleFee"></param>
        /// <param name="serviceFee"></param>
        public Fee(PayType payType, double handleFee, double serviceFee)
        {
            this.PayType = payType;
            this.HandleFee = handleFee;
            this.ServiceFee = serviceFee;
        }
    }
}
