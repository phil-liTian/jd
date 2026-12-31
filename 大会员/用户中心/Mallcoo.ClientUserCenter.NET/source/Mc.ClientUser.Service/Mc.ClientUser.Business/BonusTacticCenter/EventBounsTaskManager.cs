using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using MongoDB.Bson;
using MongoDB.Repository;

namespace Mc.ClientUser.Business.BonusTacticCenter
{
    public class EventBounsTaskManager
    {
        
        #region 仓储
        private static EventBusTaskRepo eventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskRepo>();
            }
        }
        private static BatchBonusTaskRepo batchBonusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BatchBonusTaskRepo>();
            }
        }
        #endregion

        public static async Task AddEventBusTask(BonusHistoryUser bonusHistoryUser, bool isbatch = false)
        {
            if (bonusHistoryUser == null)
            {
                return;
            }

            //判断是否已经开卡或者已经处于开卡中状态
            //string key = string.Format("{0}{1}{2}{3}", bonusHistoryUser.MallID, bonusHistoryUser.UserID, bonusHistoryUser.BonusAction, bonusHistoryUser.RefID);
            //var isexis = await UniqueIndexCache.Instance.Exist(3, key);
            //if (isexis)
            //{
            //    return;
            //}
            if (isbatch)
            {
                BatchBonusTask ebEntity = new BatchBonusTask()
                {
                    ExternalRefID = bonusHistoryUser.RefID,
                    ProcessState = ProcessState.NotProcess,
                    BusinessType = 2,
                    BusinessChannel = 1,
                    MallID = bonusHistoryUser.MallID,
                    BusData = bonusHistoryUser.ToBsonDocument(),
                };
                await batchBonusTaskRepo.InsertAsync(ebEntity, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
            }
            else
            {
                EventBusTask ebEntity = new EventBusTask()
                {
                    ExternalRefID = bonusHistoryUser.RefID,
                    ProcessState = ProcessState.NotProcess,
                    BusinessType = 2,
                    BusinessChannel = 1,
                    MallID = bonusHistoryUser.MallID,
                    BusData = bonusHistoryUser.ToBsonDocument(),
                };
                await eventBusTaskRepo.InsertAsync(ebEntity);
            }

        }
    }
}
