using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 资金账单单次获取任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FundBillSingleGainTask : TaskBase, IAutoIncr<long>
    {
        /// <summary>
        /// 提现单号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 平台账号Id
        /// </summary>
        public long SPMchId { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 账单日期
        /// </summary>
        public string BillDate { get; set; }
        /// <summary>
        /// 错误原因
        /// </summary>
        public string ErrorMsg { get; set; }
        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 下次执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExeTime { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public override string GetSerchKey()
        {
            if (SPMchId > 0)
            {
                return SPMchId.ToString();
            }
            return MchNo??"0";
        }
    }
}
