using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.ChangShaIFS
{
    /// <summary>
    /// 长沙IFS定制发放抽奖机会
    /// </summary>
    public class LotteryCustomManage : LBaseMPEntity
    {
        /// <summary>
        /// 会员手机号
        /// </summary>
        [SubDisplayName("会员手机号", 1)]
        public string Mobile { get; set; }
        /// <summary>
        /// 会员姓名
        /// </summary>
        [SubDisplayName("会员姓名", 2)]
        public string UserName { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        [SubDisplayName("会员卡号", 3)]
        public string CardNo { get; set; }
        /// <summary>
        /// 用户id
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 抽奖ID
        /// </summary>
        [SubDisplayName("抽奖ID", 4)]
        public long LotteryId { get; set; }
        /// <summary>
        /// 抽奖名称
        /// </summary>
        [SubDisplayName("抽奖名称s", 5)]
        public string LotteryName { get; set; }
        /// <summary>
        /// 改变次数
        /// </summary>
        [SubDisplayName("机会调整",6)]
        public int Count { get; set; }

        [SubDisplayName("操作时间", 8)]
        public override DateTime CreateTime { get => base.CreateTime; set => base.CreateTime = value; }
        [SubDisplayName("操作人", 7)]
        public override string Creator { get => base.Creator; set => base.Creator = value; }
    }
}
