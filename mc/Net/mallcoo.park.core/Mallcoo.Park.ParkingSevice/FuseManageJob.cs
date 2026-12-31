using Mc.MessageCenter.Protocol.Std;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;
using Quartz;
using SmsHelper;
using SmsHelper.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Park.ParkingSevice
{

    [DisallowConcurrentExecutionAttribute]
    public class FuseManageJob : IJob
    {
        private readonly ILogger _logger = RepositoryContainer.Resolve<ILoggerFactory>().CreateLogger<FuseManageJob>();
        private InterfaceFuseLogRepo interfaceFuseLogRepo = RepositoryContainer.Resolve<InterfaceFuseLogRepo>();
        private static string _3rdServiceUrl =Mallcoo.AspNetCore.ConfigurationManager.AppSettings["3rdServiceUrl"];
        private static string _3rdhttpServiceUrl =Mallcoo.AspNetCore.ConfigurationManager.AppSettings["3rdHttpUrl"];

        public async Task Execute(IJobExecutionContext context)
        {
            var smsList = await interfaceFuseLogRepo.GetListAsync(x => x.IsNotify == false);
            foreach (var sms in smsList)
            {
                //log.Error("预警短信通知 s interfaceFuseLog.ID=" + sms.ID + " IsNotify=" + sms.IsNotify);
                var persons = string.IsNullOrWhiteSpace(sms.NotifyPersons) ? new List<string>() : sms.NotifyPersons.Split(',').ToList();
                string messageType = "0";
                if (!sms.IsOnlyDeveloper)
                {
                    var resPerson = await GetNotifyPersons(sms.MallID);
                    persons.AddRange(resPerson.Item2);
                    messageType = resPerson.Item1;
                }

                persons = persons.Distinct().ToList();

                //多台部署，防止执行多次
                var entity = await interfaceFuseLogRepo.FindOneAndUpdateAsync(x => x.ID == sms.ID && x.IsNotify == false, x => x.Set(m => m.IsNotify, true).Set(m => m.NotifyPersons, string.Join(",", persons)), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                if (entity == null)
                    continue;
                foreach (var phone in persons)
                {
                    try
                    {
                        if (string.IsNullOrWhiteSpace(phone)) continue;
                        if (messageType == "2")
                        {
                            SmsOutSideHelper.SingleMuSend(new Sms
                            {
                                MallID = sms.MallID,
                                Mobile = phone,
                                Message = sms.NotifyMsg,
                                SmsSendType = SmsSendType.Content
                            });
                        }
                        else
                        {
                            SmsOutSideHelper.SingleSend(new Sms()
                            {
                                MallID = sms.MallID,
                                Mobile = phone,
                                Message = sms.NotifyMsg,
                                SmsSendType = SmsSendType.Content
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(string.Format("MallID:{0}的商场手机号{1}发送短信异常，原因：{2}", sms.MallID, phone, ex.Message));
                    }
                }

                //log.Error("预警短信通知 e interfaceFuseLog.ID=" + sms.ID + " IsNotify=" + entity.IsNotify);
                //await interfaceFuseLogRepo.FindOneAndUpdateAsync(x => x.ID == sms.ID, x => x.Set(m => m.IsNotify, true).Set(m => m.NotifyPersons, string.Join(",", persons)), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
            }
        }

        private async Task<Tuple<string, List<string>>> GetNotifyPersons(long mallID)
        {
            List<string> persons = new List<string>();
            var client = new System.Net.Http.HttpClient();
            string messageType = string.Empty;
            try
            {
                //var resStr = await client.GetStringAsync(string.Concat(_3rdServiceUrl, "Data/GetContacts?mallid=", mallID, "&type=park"));
                //JObject contentJO = JObject.Parse(resStr);
                //if ((int)contentJO["m"] == 1)
                //{
                //    JArray array = (JArray)contentJO["d"];
                //    persons = array.Select(p => (string)p["Mobile"]).ToList();
                //}
                var content = new StringContent("{\"MallID\":"+ mallID + ",\"Type\":1}", Encoding.UTF8, "application/json");
                var resStr = await client.PostAsync(string.Concat(_3rdhttpServiceUrl, "Common/WatchContracts"), content);
                if (resStr.IsSuccessStatusCode)
                {
                    var responseContent = await resStr.Content.ReadAsStringAsync();
                    JObject contentJO = JObject.Parse(responseContent);
                    if ((int)contentJO["m"] == 1)
                    {
                        JArray array = (JArray)contentJO["d"]["Mobiles"];
                        persons = array.Select(x => (string)x).ToList();
                        messageType = (string)contentJO["d"]["MessageType"];
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format("MallID:{0}获取商场手机号异常，原因：{1}", mallID, ex.Message));
            }

            return new Tuple<string, List<string>>(messageType, persons);
        }
    }
}
