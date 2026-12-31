using Mc.ClientUser.Repository;
using Mc.ClientUser.Util;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MQPublish
{
    /// <summary>
    /// 消费积分事件
    /// </summary>
    public class ConsumeBonusPub
    {
        private static LocalCRMMQHistoryRepo localCRMMQHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<LocalCRMMQHistoryRepo>();
            }
        }

        public static void Pub(ClientUser.MQ.Model.MQConsumeBonus mqconsume)
        {
            try
            {
                try
                {
                    string id = String.Format("{0}_{1}_{2}_{3}", "MQConsumeBonus", mqconsume.MallID, mqconsume.UserID, mqconsume.TradeID);
                    localCRMMQHistoryRepo.InsertAsync(new Entity.LocalCRMMQHistory()
                    {
                        ID = id,
                        MallID = mqconsume.MallID,
                        BusData = mqconsume.ToBsonDocument(),
                        MQName = "MQConsumeBonus"
                    }, writeConcern: WriteConcern.Acknowledged).Wait();
                }
                catch(Exception ex)
                {
                    Loger.GetInstance.LogInfo("写入LocalCRMMQHistory异常:" + ex.Message);
                    return;
                }
                
                Mc.ClientUser.MQ.MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqconsume), "user.consumebonus", "user");

            }
            catch (Exception ex)
            {

            }
        }
    }
}
