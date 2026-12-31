using Mc.Incentive.Enum;
using Mc.Incentive.Enum.Other;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity
{
    /// <summary>
    /// 发抽奖机会记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SendLottery
    {
        /// <summary>
        /// 抽奖机会记录ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 抽奖ID(Lottery.BasicInformation._id)
        /// </summary>
        public long BIID { get; set; }

        /// <summary>
        /// 抽奖名称(Lottery.BasicInformation.Name)
        /// </summary>
        public string BIName { get; set; }

        /// <summary>
        /// 活动类型（新版抽奖使用）
        /// </summary>
        public int LotteryType { get; set; }

        /// <summary>
        /// 抽奖版本（新版抽奖使用）
        /// </summary>
        public LotteryVersionType Version { get; set; }

        /// <summary>
        /// 抽奖Url（C端查看详情）
        /// </summary>
        public string LotteryUrl { get; set; }

        /// <summary>
        /// 需赠送的抽奖机会数
        /// </summary>
        public int SendCount { get; set; }

        /// <summary>
        /// 发放状态
        /// </summary>
        public SendStateType SendState { get; set; }

        /// <summary>
        /// 发放描述
        /// </summary>
        public string SendMsg { get; set; }

        /// <summary>
        /// 发放时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SendTime { get; set; }

        /// <summary>
        /// 退货状态
        /// </summary>
        public ReturnStateType ReturnState { get; set; }

        /// <summary>
        /// 退货描述
        /// </summary>
        public string ReturnMsg { get; set; }

        /// <summary>
        /// 退货时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ReturnTime { get; set; }
    }
}
