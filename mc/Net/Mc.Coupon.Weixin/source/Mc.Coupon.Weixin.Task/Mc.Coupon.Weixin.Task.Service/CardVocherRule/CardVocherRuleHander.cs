using Mc.Util;
using System;

namespace Mc.Coupon.Weixin.Task.Service.CardVocherRule
{
    public class CardVocherRuleHander : Handle
    {
        #region GetInstance

        private static Lazy<CardVocherRuleHander> _instance = new Lazy<CardVocherRuleHander>(() => new CardVocherRuleHander("CardVocherRuleOverdueService"));

        public CardVocherRuleHander(string serverName, int intervalMilliseconds = 60000) : base(serverName, intervalMilliseconds)
        {
        }

        public static CardVocherRuleHander GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private CardVocherRuleHander(string serverName)
            : base(serverName)
        {
            //服务启动的时候就去执行一次
            base.isFirst = true;
        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            var time = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["RuleOverDueTime"]);
            if (time <= 0)
            {
                time = 60;
            }
            return TimeSpan.FromMinutes(time);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            try
            {
                if (DateTime.Now.Hour == 1)
                {
                    //凌晨一点执行一次所有批次信息的同步
                    CardVocherRuleService.StockAsync().Wait();
                    //生成券使用明细下载任务
                    CardVocherRuleService.CreateDownloadTask().Wait();
                }
                if (DateTime.Now.Hour == 2)
                {
                    //凌晨2点执行退还占用
                    CardVocherRuleService.Overdue().Wait();
                }
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex, ex.ToString());
            }
        }
    }
}