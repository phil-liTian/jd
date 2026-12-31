using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.Service.HostWins.Console
{
    class Program
    {
        static Dictionary<long, Exception> errMallIDs = new Dictionary<long, Exception>();
        static void Main(string[] args)
        {
            //调试
            // WeChat.Service.HostWins.JobBusiness.WeChatStatisticsBusiness.AppUserRegisterCount("2019-11-18","2019-11-24").Wait();
            //WeChat.Service.HostWins.JobBusiness.WeChatArticleStatisticsBusiness.WeChatArticleCount("2019-11-14", "2019-11-14").Wait();
            // WeChat.Service.HostWins.JobBusiness.WeChatSourceChannelBusiness.WeChatSourceChannelCount("2019-11-23", "2019-11-23").Wait();
            ////new WuYue.WeChat.Service.HostWins.Jobs.WeChatStatisticsJob().Execute(null);
            ////new WuYue.WeChat.Service.HostWins.Jobs.WeChatArticleJob().Execute(null);
            ////new WuYue.WeChat.Service.HostWins.Jobs.WeChatSourceChannelJob().Execute(null);
            //Util.ServiceConfig.Init();
            //Mc.Util.LocalLog.GetInstance.LogInfo("WeChatAllSubDataEx 执行 " + DateTime.Now.ToString());
            //(new Jobs.WeChatAllSubDataEx()).Execute(null);
            //System.Console.WriteLine("Press [enter] to quit...");
            //System.Console.ReadLine();
            //return;

            //WeChatArticleDailyService.GetAndSaveSubData(new ContractModel.WeChat.BaseWeChatRequest()
            //{
            //    AccessToken = "",
            //    MallID = 10653,
            //    begin_date = "2020-05-11",
            //    end_date = "2020-05-11"
            //});
            //return;

            var startTime = DateTime.Parse("2020-05-11");
            var endTime = DateTime.Parse("2020-05-12");
            //var startTime = DateTime.Now.Date;
            //var endTime = DateTime.Now.Date;

            for (var tagTime = startTime; tagTime <= endTime; tagTime = tagTime.AddDays(1))
            {
                var tagDate = tagTime.ToString("yyyy-MM-dd");
                try
                {
                    //Task.Delay(200).Wait();
                    //获取订阅号列表

                    TaskA(tagDate, tagDate).Wait();


                    //JobBusiness.WeChatStatisticsBusiness.AppUserRegisterCount(tagDate, tagDate).Wait();
                    //JobBusiness.WeChatArticleStatisticsBusiness.WeChatArticleCount(tagDate, tagDate).Wait();
                    //JobBusiness.WeChatSourceChannelBusiness.WeChatSourceChannelCount(tagDate, tagDate).Wait();
                    //System.Console.WriteLine(tagDate + "  OK");
                }
                catch (Exception ex)
                {
                    do
                    {
                        System.Console.WriteLine(ex.Message);
                        System.Console.WriteLine("---------------------------");
                        System.Console.WriteLine(ex.StackTrace);
                        System.Console.WriteLine("---------------------------");
                        ex = ex.InnerException;
                    }
                    while (ex != null);
                    System.Console.WriteLine(tagDate);
                    break;
                }
            }
            Mc.Util.LocalLog.GetInstance.LogInfo("WeChatAllSubDataEx 结束 " + DateTime.Now.ToString());

            foreach (var item in errMallIDs)
            {
                Mc.Util.LocalLog.GetInstance.LogError("商场【" + item.Key + "】导入错误," + item.Value.Message, item.Value);
            }

            System.Console.WriteLine("Press [enter]*5 to quit...");
            System.Console.ReadLine();
            System.Console.ReadLine();
            System.Console.ReadLine();
            System.Console.ReadLine();
            System.Console.ReadLine();
        }

        public async static Task TaskA(string beginDate, string endDate)
        {
            var mallList = await MallInfoService.GetSubMallInfoList();
            ////只处理部分商场
            //List<long> tagMallIds = new List<long>() { 10797, 10679, 10965 };
            if (mallList.Count > 0)
            {
                foreach (var mall in mallList)
                {
                    //if (!tagMallIds.Contains(mall.MallID))
                    //{
                    //    continue;
                    //}
                    if (errMallIDs.ContainsKey(mall.MallID))
                    {
                        continue;
                    }
                    if (mall.HasSub == true)
                    {

                        try
                        {

                            //获取AccessToken
                            var accessToken = await WeChatAccessTokenService.GetAccessToken(mall.MallID, 1);
                            System.Console.WriteLine($"取得Token-{accessToken}");
                            await AppUserRegisterDailyCountService.GetAndSaveSubData(new ContractModel.WeChat.BaseWeChatRequest()
                            {
                                AccessToken = accessToken,
                                MallID = mall.MallID,
                                begin_date = beginDate,
                                end_date = endDate
                            });
                            await WeChatArticleDailyService.GetAndSaveSubData(new ContractModel.WeChat.BaseWeChatRequest()
                            {
                                AccessToken = accessToken,
                                MallID = mall.MallID,
                                begin_date = beginDate,
                                end_date = endDate
                            });
                            await WeChatSourceChannelCountService.GetAndSaveSubData(new ContractModel.WeChat.BaseWeChatRequest()
                            {
                                AccessToken = accessToken,
                                MallID = mall.MallID,
                                begin_date = beginDate,
                                end_date = endDate
                            });
                            System.Console.WriteLine($"{mall.MallID} {beginDate} OK");
                        }
                        catch (Exception ex)
                        {
                            errMallIDs.Add(mall.MallID, ex);
                        }
                        //Mc.Util.LocalLog.GetInstance.LogInfo(res + "");
                    }
                }
            }
        }
    }
}
