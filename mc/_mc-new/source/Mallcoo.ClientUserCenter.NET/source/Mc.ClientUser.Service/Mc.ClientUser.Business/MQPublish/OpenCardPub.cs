using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Util;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MQPublish
{
    /// <summary>
    /// 会员开卡事件
    /// </summary>
    public class OpenCardPub
    {
        private static LocalCRMMQHistoryRepo localCRMMQHistoryRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<LocalCRMMQHistoryRepo>();
            }
        }
        public static void Pub(MQMallCard mqMallCard)
        {
            try
            {
                try
                {
                    string id = String.Format("{0}_{1}_{2}_{3}_{4}", "MQMallCard", mqMallCard.MallID, mqMallCard.Mobile, mqMallCard.CardNo, mqMallCard.ID);
                    localCRMMQHistoryRepo.InsertAsync(new Entity.LocalCRMMQHistory()
                    {
                        ID = id,
                        MallID = mqMallCard.MallID,
                        BusData = mqMallCard.ToBsonDocument(),
                        MQName = "MQMallCard"
                    }, writeConcern: WriteConcern.Acknowledged).Wait();
                }
                catch (Exception ex)
                {
                    Loger.GetInstance.LogInfo("写入LocalCRMMQHistory异常:" + ex.Message);
                    return;
                }

                MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqMallCard), "user.mallcard", "user");
            }
            catch { }
        }
    }
}
