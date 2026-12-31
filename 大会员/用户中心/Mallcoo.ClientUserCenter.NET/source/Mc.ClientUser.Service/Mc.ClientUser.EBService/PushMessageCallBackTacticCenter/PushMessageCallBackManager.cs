using Mc.ClientUser.Entity.Consumes;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.Mall.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.ClientUser.Code;
using Newtonsoft.Json;

namespace Mc.ClientUser.EBService.PushMessageCallBackTacticCenter
{
    public class PushMessageCallBackManager
    {
        #region
        private static EventBusTaskRepo eventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskRepo>();
            }
        }
        private static EventBusTaskLogRepo eventBusTaskLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskLogRepo>();
            }
        }
        #endregion
        public static async Task Exec(Mc.ClientUser.Entity.Task.EventBusTask ebTask)
        {
            
        }
    }
}
