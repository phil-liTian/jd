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
    public class ReceiveFullGiftServiceJob : IJob
    {
        private const int ExMallID = 11125;
        private string MallExConfigKey = "CustomService_ReceiveFullGiftService";
        public void Execute(IJobExecutionContext context)
        {
            ExecuteAsync(context).Wait();
        }

        private async Task ExecuteAsync(IJobExecutionContext context)
        {
            try
            {
                Mc.Util.LocalLog.GetInstance.LogInfo($"开始统计领取式满赠定制报表");
                var tagTime = DateTime.Now.AddDays(-1);
                var startTime = new DateTime(tagTime.Year, tagTime.Month, tagTime.Day, 0, 0, 0);
                var endTime = startTime.AddDays(1);
                var exConfig = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest()
                {
                    MallID = ExMallID,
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
                        //Mc.Util.LocalLog.GetInstance.LogInfo("当前环境不处理数据");
                        return;
                    }
                    await ReceiveFullGiftBusiness.BuildData(mallId, startTime, endTime);
                    await ReceiveFullGiftBusiness.BuildData2(mallId, startTime, endTime);
                    //endtime会自动加一天，所以直接使用开始时间
                    await ReceiveFullGiftBusiness.BuildData3(mallId, startTime, startTime);
                    //IMS满赠
                    await ReceiveFullGiftBusiness.BuildData5(mallId, startTime);
                    //处理可能存在的撤销核销的券 按默认24小时算
                    await ReceiveFullGiftBusiness.BuildData6(mallId, startTime.AddDays(-1), startTime);
                }
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo(ex.ToString());
            }
            finally
            {
                Mc.Util.LocalLog.GetInstance.LogInfo($"统计结束{Environment.NewLine}");
            }
        }
    }
}
