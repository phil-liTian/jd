using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.TaskService.ConsumeReturnTask
{
    public class ConsumeReturnService
    {

        #region 仓储
        private static ReturnBonusHistoryRepo returnBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnBonusHistoryRepo>();
            }
        }
        /// <summary>
        /// /同步最大次数
        /// </summary>
        private const int SyncTimes = 5;
        private static List<Task> taskList = new List<Task>();

        #endregion
        public static async Task ConsumeReturn()
        {
            var list = await returnBonusHistoryRepo.GetListAsync(t => t.SyncState == SyncState.Processing && t.Status == Mall.Enum.Status.Normal, limit: 10);
            if (list != null)
            {

                foreach (var l in list)
                {
                    var task =await  Task.Factory.StartNew(async () =>
                    {
                        try
                        {
                            //if(l.)
                        }
                        catch (Exception ex)
                        {

                        }
                    });

                    taskList.Add(task);
                }
                Task.WaitAll(taskList.ToArray());
            }
        }
    }
}
