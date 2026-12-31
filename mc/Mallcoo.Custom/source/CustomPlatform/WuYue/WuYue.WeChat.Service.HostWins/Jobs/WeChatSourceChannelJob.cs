using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.Service.HostWins.Jobs
{
   public  class WeChatSourceChannelJob: IJob
    {
        /// <summary>
        /// 定时触发时执行的方法
        /// </summary>
        /// <param name="context"></param>
        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                try
                {
                    await ExecuteAsync(context);
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
                }
            };
            ac.Invoke();
        }
        private async Task ExecuteAsync(IJobExecutionContext context)
        {
            Mc.Util.LocalLog.GetInstance.LogInfo("WeChatSourceChannelJob 执行 " + DateTime.Now.ToString());
            var tagDate = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
            await JobBusiness.WeChatSourceChannelBusiness.WeChatSourceChannelCount(tagDate,tagDate);

        }
    }
}
