using Mc.Custom.MP.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins.Job
{
    public class ItcClearBonusJob : IJob
    {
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
            var mid_s = "";
            var configRes = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = 10000,
                ConfigKey = "Custom_MQ_ItcClearBonusKey"
            });
            if (configRes.Code == 1)
            {
                mid_s = configRes.Data.ConfigValue;
            }
            if (string.IsNullOrEmpty(mid_s))
            {
                return;
            }

            var mallIDs = mid_s.Split(',').Select(o => long.Parse(o)).ToList();
            foreach (var mallid in mallIDs)
            {
                try
                {
                    var response = await Mc.Custom.Client.APIClient.GetInstance.MQClearItcBonus(new ClientApp.Service.ContractModel.CommonRequest
                    {
                        MallID = mallid
                    });
                    if (response.Code == 1)
                    {
                        Mc.Util.LocalLog.GetInstance.LogInfo($"清零积分");
                    }
                    else
                    {
                        Mc.Util.LocalLog.GetInstance.LogInfo($"积分清零失败：" + response.Message);
                    }
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogInfo($"积分清零失败：" + ex.ToString());
                }
            }
        }
    }
}
