using Mc.Promotion.Task.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Promotion.Task.Service.PromotionTask
{
    public class PromotionReceiveHandel : Handle
    {
        #region GetInstance

        private static Lazy<PromotionReceiveHandel> _instance = new Lazy<PromotionReceiveHandel>(() => new PromotionReceiveHandel("PromotionReceiveService"));

        public static PromotionReceiveHandel GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private PromotionReceiveHandel(string serverName)
            : base(serverName)
        { }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            var time = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ActivityTaskTime"]);
            if (time <= 0)
            {
                time = 10;
            }
            return TimeSpan.FromSeconds(time);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            PromotionReceiveService.ExportReceiveRecordList().Wait();
        }
    }
}
