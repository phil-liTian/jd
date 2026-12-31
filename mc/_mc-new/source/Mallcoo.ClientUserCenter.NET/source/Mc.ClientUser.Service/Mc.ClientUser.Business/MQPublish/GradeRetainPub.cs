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
    /// 会员保级成功事件
    /// </summary>
    public class GradeRetainPub
    {
        private static LocalCRMMQHistoryRepo localCRMMQHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<LocalCRMMQHistoryRepo>();
            }
        }
        public static void Pub(MQGradeRetain mqGradeRetain)
        {
            try
            {
                try
                {
                    string id = String.Format("{0}_{1}_{2}_{3}_{4}", "MQGradeRetain", mqGradeRetain.MallID, mqGradeRetain.UserID, mqGradeRetain.TargetCardID,mqGradeRetain.ExecutionTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    localCRMMQHistoryRepo.InsertAsync(new Entity.LocalCRMMQHistory()
                    {
                        ID = id,
                        MallID = mqGradeRetain.MallID,
                        BusData = mqGradeRetain.ToBsonDocument(),
                         MQName= "MQGradeRetain"
                    }, writeConcern: WriteConcern.Acknowledged).Wait();
                }
                catch (Exception ex)
                {
                    Loger.GetInstance.LogInfo("写入LocalCRMMQHistory异常:" + ex.Message);
                    return;
                }

                MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqGradeRetain), "usertopic.graderetain." + mqGradeRetain.MallID, "usertopic");
            }
            catch { }
        }
    }
}
