using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Task.Service.UseNotice
{
    /// <summary>
    /// 券核销数据推送给第三方Task
    /// </summary>
    public class UseNoticeTaskHandle : Handle
    {
        #region GetInstance
        private static Lazy<UseNoticeTaskHandle> _lazy = new Lazy<UseNoticeTaskHandle>(() => new UseNoticeTaskHandle("券核销数据推送给第三方任务"));
        public static UseNoticeTaskHandle GetInstance => _lazy.Value;
        #endregion

        private UseNoticeTaskHandle(string serverName)
            : base(serverName)
        {

        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            int time = int.Parse(System.Configuration.ConfigurationManager.AppSettings["UseNoticeTaskTime"]);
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
                UseNoticeTaskService.GetInstance.Start().Wait();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex, ex.ToString());
            }
        }
    }
}
