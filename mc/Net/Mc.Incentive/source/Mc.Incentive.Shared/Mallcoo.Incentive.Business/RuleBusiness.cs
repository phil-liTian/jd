using Mc.Incentive.Entity;

namespace Mc.Incentive.Business
{
    /// <summary>
    /// 满赠规则 通用方法
    /// </summary>
    public class RuleBusiness
    {
        #region 满赠基础规则 获取计算规则描述
        /// <summary>
        /// 满赠基础规则 获取计算规则描述
        /// </summary>
        /// <param name="isActivityHeapConsume">活动期间累计消费</param>
        /// <param name="isEverydayHeapConsume">每日累计消费</param>
        /// <param name="isSingleConsume">单笔消费</param>
        /// <returns></returns>
        public static string GetCalcuRuleDesc(bool isActivityHeapConsume, bool isEverydayHeapConsume, bool isSingleConsume)
        {
            string desc = string.Empty;

            if (isActivityHeapConsume)
            {
                desc = "活动期间累计消费";
            }
            else if (isEverydayHeapConsume)
            {
                desc = "每日累计消费";
            }
            else if (isSingleConsume)
            {
                desc = "单笔消费";
            }
            return desc;
        }
        #endregion

        #region 满赠基础规则 获取计算方式描述
        /// <summary>
        /// 满赠基础规则 获取计算方式描述
        /// </summary>
        /// <param name="isConsumeQuota">按消费额度</param>
        /// <param name="isConsumeMoney">按消费金额</param>
        /// <param name="isConsumeScore">按消费积分</param>
        /// <param name="isConsumeNumber">按消费笔数</param>
        /// <returns></returns>
        public static string GetCalcuWayDesc(bool isConsumeQuota, bool isConsumeMoney, bool isConsumeScore, bool isConsumeNumber)
        {
            string desc = string.Empty;

            #region 按消费额度
            if (isConsumeQuota)
            {
                desc = "消费额度";
                if (isConsumeMoney)
                {
                    desc += "(消费金额)";
                }
                else if (isConsumeScore)
                {
                    desc += "(积分)";
                }
            }
            #endregion

            #region 按消费笔数
            if (isConsumeNumber)
            {
                if (string.IsNullOrEmpty(desc))
                {
                    desc = "消费笔数";
                }
                else
                {
                    desc += "及消费笔数";
                }
            }
            #endregion

            return desc;
        }
        #endregion

        #region 满赠高级规则 获取满赠要求描述
        /// <summary>
        /// 满赠高级规则 获取满赠要求描述
        /// </summary>
        /// <param name="baseRule">满赠基础规则实体</param>
        /// <param name="advancedRule">满赠高级规则实体</param>
        /// <returns></returns>
        public static string GetConsumeDetailDesc(IncentiveBaseRule baseRule, IncentiveAdvancedRule advancedRule)
        {
            string desc = string.Empty;

            #region 消费额度描述
            if (baseRule.IsConsumeQuota)
            {
                if (baseRule.IsConsumeMoney)
                {
                    if (advancedRule.ConsumeMoneyMax == 0)
                    {
                        desc = string.Format("金额满{0}元", advancedRule.ConsumeMoney);
                    }
                    else
                    {
                        desc = string.Format("金额{0}-{1}元", advancedRule.ConsumeMoney, advancedRule.ConsumeMoneyMax);
                    }
                }
                if (baseRule.IsConsumeScore)
                {
                    if (advancedRule.ConsumeScoreMax == 0)
                    {
                        desc = string.Format("积分满{0}积分", advancedRule.ConsumeScore);
                    }
                    else
                    {
                        desc = string.Format("积分{0}-{1}积分", advancedRule.ConsumeScore, advancedRule.ConsumeScoreMax);
                    }
                }
            }
            #endregion

            #region 消费笔数描述
            if (baseRule.IsConsumeNumber)
            {
                desc = string.IsNullOrEmpty(desc) ? "" : string.Format("{0}，且", desc);
                if (advancedRule.ConsumeNumberMax == 0)
                {
                    desc = string.Format("{0}笔数满{1}笔", desc, advancedRule.ConsumeNumber);
                }
                else
                {
                    desc = string.Format("{0}笔数{1}-{2}笔", desc, advancedRule.ConsumeNumber, advancedRule.ConsumeNumberMax);
                }
            }
            #endregion

            return desc;
        }
        #endregion

        #region 满赠高级规则，获取是否为草稿
        /// <summary>
        /// 满赠高级规则，获取是否为草稿
        /// </summary>
        /// <param name="baseRule">满赠基础规则实体</param>
        /// <param name="advancedRule">满赠高级规则实体</param>
        /// <returns>true：草稿，false：非草稿</returns>
        public static bool AdvanceRuleIsDraft(IncentiveBaseRule baseRule, IncentiveAdvancedRule advancedRule)
        {
            bool isDraft = false;

            if (baseRule.IsConsumeQuota)
            {
                if (baseRule.IsConsumeMoney && advancedRule.ConsumeMoney == 0)
                {
                    isDraft = true;
                }
                else if (baseRule.IsConsumeScore && advancedRule.ConsumeScore == 0)
                {
                    isDraft = true;
                }
            }

            if (baseRule.IsConsumeNumber && advancedRule.ConsumeNumber == 0)
            {
                isDraft = true;
            }

            return isDraft;
        }
        #endregion
    }
}
