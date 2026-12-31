using System;
using Mc.ClientUser.MQ;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Util;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Mc.ClientUser.MQ.Model.PubModel;

namespace Mc.ClientUser.Business.MQPublish;

public class DouyinUserAuthPub
{
    private static LocalCRMMQHistoryRepo localCRMMQHistoryRepo
    {
        get
        {
            return RepositoryContainer.Resolve<LocalCRMMQHistoryRepo>();
        }
    }
    
    public static void Pub(MQDouyinUserAuth userAuth)
    {
        try
        {
            try
            {
                string id = String.Format("{0}_{1}_{2}_{3}_{4}", "MQDouyinUserAuth", userAuth.MallID, userAuth.UserID,userAuth.OpenID,userAuth.EventTime.ToString("YYYYMMddHHmmssfff"));
                localCRMMQHistoryRepo.InsertAsync(new Entity.LocalCRMMQHistory()
                {
                    ID = id,
                    MallID = userAuth.MallID,
                    BusData = userAuth.ToBsonDocument(),
                    MQName = "MQDouyinUserAuth"
                }, writeConcern: WriteConcern.Acknowledged).Wait();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("写入LocalCRMMQHistory异常:" + ex.Message);
                return;
            }

            MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(userAuth), "user.douyinuserauth", "user");
        }
        catch { }
    }
    
    
}