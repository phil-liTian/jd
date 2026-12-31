using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.Service.HostWins.Jobs
{
    public class WeChatAllSubDataEx : IJob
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
            var exConfig = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = 10653,
                ConfigKey = "WeChatAllSubDataEx",
            });
            if (exConfig.Code == 1)
            {
                var configs = exConfig.Data.ConfigValue.Split(',');
                if (configs[0] == DateTime.Now.ToString("yyyy-MM-dd HH:mm"))
                {
                    Mc.Util.LocalLog.GetInstance.LogInfo("WeChatAllSubDataEx 执行 " + DateTime.Now.ToString());
                    var startTime = DateTime.Parse(configs[1]);
                    var endTime = DateTime.Parse(configs[2]);
                    for (var tagTime = startTime; tagTime <= endTime; tagTime = tagTime.AddDays(1))
                    {
                        var tagDate = tagTime.ToString("yyyy-MM-dd");
                        await JobBusiness.WeChatStatisticsBusiness.AppUserRegisterCount(tagDate, tagDate);
                        await JobBusiness.WeChatArticleStatisticsBusiness.WeChatArticleCount(tagDate, tagDate);
                        await JobBusiness.WeChatSourceChannelBusiness.WeChatSourceChannelCount(tagDate, tagDate);
                    }
                    Mc.Util.LocalLog.GetInstance.LogInfo("WeChatAllSubDataEx 结束 " + DateTime.Now.ToString());
                }
            }

        }
    }
}
