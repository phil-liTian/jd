using Mc.ClientUser.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.TaskService.EventBusTask
{
    public class EventBusTaskServiceHandler : Handle
    {
        #region GetInstance

        private static Lazy<EventBusTaskServiceHandler> _instance = new Lazy<EventBusTaskServiceHandler>(() => new EventBusTaskServiceHandler("EventBusTaskService"));

        public static EventBusTaskServiceHandler GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private EventBusTaskServiceHandler(string serverName)
            : base(serverName,1*1000)
        { }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }
        protected override Action StopCheckAction
        {
            get
            {
               return StopCheckJob;
            }
        }
        private void StopCheckJob()
        { }

        private void ProcessJob()
        {
            EventBusTaskService.EventBusTaskJob().Wait();
        }
    }
}
