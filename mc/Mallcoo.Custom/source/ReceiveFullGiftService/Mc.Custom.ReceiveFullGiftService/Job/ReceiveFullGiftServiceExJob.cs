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
    public class ReceiveFullGiftServiceExJob : IJob
    {
        private const int ExMallID = 11125;
        private string MallExConfigKey = "CustomService_ReceiveFullGiftServiceEx";
        public void Execute(IJobExecutionContext context)
        {
            ExecuteAsync(context).Wait();
        }

        private async Task ExecuteAsync(IJobExecutionContext context)
        {
            bool isRun = false;
            try
            {
                var exConfig = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest()
                {
                    MallID = ExMallID,
                    ConfigKey = MallExConfigKey
                });
                if (exConfig.Code != 1)
                {
                    //未配置，终止
                    return;
                }
                string[] exConfigValues = exConfig.Data.ConfigValue.Split(',');
                var mallId = long.Parse(exConfigValues[0]);
                var startTime = DateTime.Parse(exConfigValues[1]);
                var endTime = DateTime.Parse(exConfigValues[2]);
                //var tagTime = DateTime.Parse(exConfigValues[3]);
                if (DateTime.Now.ToString("yyyy-MM-dd HH:mm") == exConfigValues[3])
                {

                    Mc.Util.LocalLog.GetInstance.LogInfo($"开始统计领取式满赠定制报表-手动");
                    isRun = true;
                    //预发布环境使用奇数分钟
                    if (Configs.Config.EnvironmentType == "1" && DateTime.Now.Minute % 2 == 0)
                    {
                        return;
                    }
                    //正式环境使用偶数分钟
                    else if (Configs.Config.EnvironmentType == "2" && DateTime.Now.Minute % 2 == 1)
                    {
                        return;
                    }
                    switch (exConfigValues[4].Trim())
                    {
                        case "1":
                            await ReceiveFullGiftBusiness.BuildData(mallId, startTime, endTime);
                            break;
                        case "2":
                            await ReceiveFullGiftBusiness.BuildData2(mallId, startTime, endTime);
                            break;
                        case "20":
                            int _r = await ReceiveFullGiftBusiness.BuildData2(mallId, startTime, endTime, true);
                            //临时日志
                            var _exConfig = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest()
                            {
                                MallID = ExMallID,
                                ConfigKey = "Debug_Msg," + _r + "。",
                            });
                            break;
                        case "3":
                            await ReceiveFullGiftBusiness.BuildData3(mallId, startTime, endTime);
                            break;
                        //case "4":
                        //    //IMS满赠
                        //    await ReceiveFullGiftBusiness.BuildData4(mallId, startTime);
                        //    break;
                        case "5":
                            //IMS满赠
                            var _log5 = "";
                            try
                            {
                                _log5 = "" + await ReceiveFullGiftBusiness.BuildData5(mallId, startTime);
                            }
                            catch (Exception ex)
                            {
                                _log5 = $"{_log5},【{ex.Message}】{ex.StackTrace}";
                            }

                            //临时日志
                            var _exConfig5 = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest()
                            {
                                MallID = ExMallID,
                                ConfigKey = "Debug_Msg," + _log5,
                            });
                            break;
                        case "6":
                            await ReceiveFullGiftBusiness.BuildData6(mallId, startTime, endTime);
                            break;
                        case "all":
                            await ReceiveFullGiftBusiness.BuildData(mallId, startTime, endTime);
                            await ReceiveFullGiftBusiness.BuildData2(mallId, startTime, endTime);
                            await ReceiveFullGiftBusiness.BuildData3(mallId, startTime, endTime);
                            //IMS满赠
                            await ReceiveFullGiftBusiness.BuildData5(mallId, startTime);
                            await ReceiveFullGiftBusiness.BuildData6(mallId, startTime.AddDays(-1), endTime.AddDays(-1));
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo(ex.ToString());

                //临时日志
                var exConfig = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest()
                {
                    MallID = ExMallID,
                    ConfigKey = $"{MallExConfigKey}_{ex.Message}",
                });
            }
            finally
            {
                if (isRun == true)
                {
                    Mc.Util.LocalLog.GetInstance.LogInfo($"手动统计结束{Environment.NewLine}");
                }
            }
        }
    }
}
