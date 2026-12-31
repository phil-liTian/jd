using Mc.Log;
using Mc.Promotion.Task.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Service.PromotionTask
{
    /// <summary>
    /// 活动报名有问题的单据处理
    /// </summary>
    public class PromotionSignHandle : Handle
    {
        #region GetInstance

        private static Lazy<PromotionSignHandle> _instance = new Lazy<PromotionSignHandle>(() => new PromotionSignHandle("PromotionSignTaskService"));

        public static PromotionSignHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每三分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private PromotionSignHandle(string serverName)
            : base(serverName)
        {
            //服务启动的时候就去执行一次
            base.isFirst = false;
        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            var time = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["PromotionSignTaskTime"]);
            if(time <= 0)
            {
                time = 180;
            }
            return TimeSpan.FromSeconds(time);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            try
            {
                Log4Helper.GetInstance.Info("PromotionSignTaskService is execute");
                PromotionSignTaskService.PromotionSignJob().Wait();
            }
            catch (Exception ex)
            {
                Log4Helper.GetInstance.Info("PromotionSignTaskService Error,message：{0}", ex.ToString());
            }
        }
    }
}
