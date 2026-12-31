using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ReceiveFullGiftService.Business;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ReceiveFullGiftService.Job
{
    public class ReceiveFullGiftServiceCancelUseJob : IJob
    {
        private string MallExConfigKey = "CustomService_ReceiveFullGiftService";
        public void Execute(IJobExecutionContext context)
        {
            ExecuteAsync(context).Wait();
        }

        private async Task ExecuteAsync(IJobExecutionContext context)
        {
            try
            {
                Mc.Util.LocalLog.GetInstance.LogInfo($"开始处理撤销核销数据");
                var tagTime = DateTime.Now.AddDays(-1);
                var startTime = new DateTime(tagTime.Year, tagTime.Month, tagTime.Day, 0, 0, 0);
                var endTime = startTime.AddDays(1);
                var exConfig = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest()
                {
                    MallID = 10008,
                    ConfigKey = MallExConfigKey
                });
                if (exConfig.Code != 1)
                {
                    Mc.Util.LocalLog.GetInstance.LogInfo("未配置领取式满赠定制报表");
                    return;
                }
                var mallIds = exConfig.Data.ConfigValue.Split(',').Select(o => long.Parse(o)).ToArray();
                foreach (var mallId in mallIds)
                {
                    //预发布环境不处理数据
                    if (Configs.Config.EnvironmentType == "1")
                    {
                        return;
                    }
                    await ReceiveFullGiftBusiness.CancelUse(mallId);
                }
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo(ex.ToString());
            }
            finally
            {
                Mc.Util.LocalLog.GetInstance.LogInfo($"撤销核销处理结束{Environment.NewLine}");
            }
        }
    }
}
