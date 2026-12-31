using Mc.ClientUser.Repository;
using Mc.ClientUser.MQ;
using Mc.ClientUser.Util;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using System;

namespace Mc.ClientUser.Business.MQPublish
{
    public class DouyinMallCardPub
    {
        private static LocalCRMMQHistoryRepo localCRMMQHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<LocalCRMMQHistoryRepo>();
            }
        }

        public static void Pub(ClientUser.MQ.Model.MQDouyinMallCard mqDouyin)
        {
            try
            {
                try
                {
                    string id = String.Format("{0}_{1}_{2}_{3}", "MQDouyinMallCard", mqDouyin.ProjectType, mqDouyin.UserID, mqDouyin.OpenId);
                    localCRMMQHistoryRepo.InsertAsync(new Entity.LocalCRMMQHistory()
                    {
                        ID = id,
                        MallID = mqDouyin.MallID,
                        BusData = mqDouyin.ToBsonDocument(),
                        MQName = "MQDouyinOpenCard"
                    }, writeConcern: WriteConcern.Acknowledged).Wait();
                }
                catch (Exception ex)
                {
                    Loger.GetInstance.LogInfo("写入LocalCRMMQHistory异常:" + ex.Message);
                    return;
                }

                MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqDouyin), "user.douyinmallcard", "user");
            }
            catch { }
        }


    }
}
