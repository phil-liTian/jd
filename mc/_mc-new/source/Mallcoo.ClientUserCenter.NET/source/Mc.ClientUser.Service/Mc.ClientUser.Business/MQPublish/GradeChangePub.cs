using Mc.ClientUser.MQ;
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
    public class GradeChangePub
    {
        private static LocalCRMMQHistoryRepo localCRMMQHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<LocalCRMMQHistoryRepo>();
            }
        }
        public static void Pub(ClientUser.MQ.Model.MQGradeChange mqGrade)
        {
            try
            {
                try
                {
                    string id = String.Format("{0}_{1}_{2}_{3}_{4}", "MQGradeChange", mqGrade.MallID, mqGrade.UserID, mqGrade.GradeChangeID,mqGrade.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    localCRMMQHistoryRepo.InsertAsync(new Entity.LocalCRMMQHistory()
                    {
                        ID = id,
                        MallID = mqGrade.MallID,
                        BusData = mqGrade.ToBsonDocument(),
                        MQName = "MQGradeChange"
                    }, writeConcern: WriteConcern.Acknowledged).Wait();
                }
                catch (Exception ex)
                {
                    Loger.GetInstance.LogInfo("写入LocalCRMMQHistory异常:" + ex.Message);
                    return;
                }

                MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqGrade), "user.gradechange", "user");
            }
            catch { }
        }
    }
}
