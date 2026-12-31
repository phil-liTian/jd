using Mc.Incentive.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.MP.ContractModel
{
    /// <summary>
    /// 返回满增赠送的规则内容
    /// </summary>
    public class IncentiveRuleResponse
    {
        /// <summary>
        /// 高级规则ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 满赠活动高级规则名称
        /// </summary>
        public string Name { get; set; }

        #region 消费限制（金额/积分、笔数）
        /// <summary>
        /// 消费金额最小值【消费金额大于等于XX元】
        /// </summary>
        public double ConsumeMoney { get; set; }

        /// <summary>
        /// 消费金额最大值【消费金额小于等于XX元】
        /// </summary>
        public double ConsumeMoneyMax { get; set; }

        /// <summary>
        /// 消费积分最小值【消费积分大于等于XX】
        /// </summary>
        public double ConsumeScore { get; set; }

        /// <summary>
        /// 消费积分最大值【消费积分小于等于XX】
        /// </summary>
        public double ConsumeScoreMax { get; set; }

        /// <summary>
        /// 消费笔数最小值【消费笔数大于等于XX笔】
        /// </summary>
        public int ConsumeNumber { get; set; }

        /// <summary>
        /// 消费笔数最大值【消费笔数小于等于XX笔】
        /// </summary>
        public int ConsumeNumberMax { get; set; }
        #endregion

        /// <summary>
        /// 满赠要求
        /// </summary>
        public string IncentiveAsk { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public string StateDesc { get; set; }

        /// <summary>
        /// 是否为草稿（true：草稿）
        /// </summary>
        public bool IsDraft { get; set; }

        /// <summary>
        /// 赠送内容(积分)
        /// </summary>
        public string ScoreContent { get; set; }

        /// <summary>
        /// 赠送内容(抽奖)
        /// </summary>
        public List<string> LotteryContentList { get; set; }

        /// <summary>
        /// 赠送内容(券)
        /// </summary>
        public List<string> CouponContentList { get; set; }

        /// <summary>
        /// 权重排序（数字越大的排在越前面）
        /// </summary>
        public int Rank { get; set; }
    }
}
