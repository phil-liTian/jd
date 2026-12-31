using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model;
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
    /// 积分变更事件
    /// </summary>
    public class BonusChangePub
    {
        private static LocalCRMMQHistoryRepo localCRMMQHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<LocalCRMMQHistoryRepo>();
            }
        }
        public static void Pub(MQBonusChange mqBonusChange)
        {
            try
            {
                try
                {
                    string id = String.Format("{0}_{1}_{2}_{3}_{4}", "MQBonusChange", mqBonusChange.MallID, mqBonusChange.UserID, mqBonusChange.RefID,(int)mqBonusChange.BonusAction);
                    localCRMMQHistoryRepo.InsertAsync(new Entity.LocalCRMMQHistory()
                    {
                        ID = id,
                        MallID = mqBonusChange.MallID,
                        BusData = mqBonusChange.ToBsonDocument(),
                         MQName= "MQBonusChange"
                    }, writeConcern: WriteConcern.Acknowledged).Wait();
                }
                catch (Exception ex)
                {
                    Loger.GetInstance.LogInfo("写入LocalCRMMQHistory异常:"+ex.Message);
                    return;
                }
                MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBonusChange), "user.bonuschange", "user");
                //增加按MallID路由exchange，给定制使用
                MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBonusChange), "usertopic.bonuschange." + mqBonusChange.MallID, "usertopic");
            }
            catch { }
        }
    }
}
