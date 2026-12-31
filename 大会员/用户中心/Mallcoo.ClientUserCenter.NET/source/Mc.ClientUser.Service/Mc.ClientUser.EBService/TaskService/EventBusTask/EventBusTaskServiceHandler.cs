using Mc.ClientUser.Service.TaskService.EventBusTask;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.EventBusTask
{
    public class EventBusTaskServiceHandler : Util.Handle
    {
        #region GetInstance

        //private static Lazy<EventBusTaskServiceHandler> _instance = new Lazy<EventBusTaskServiceHandler>(() => new EventBusTaskServiceHandler("EventBusTaskService"));
        private static EventBusTaskServiceHandler _instance = null;
        private static List<int> _businessType = new List<int>();
        private static int _intervalSecond = 5;

        public static EventBusTaskServiceHandler GetInstance(string serverName, int intervalMilliseconds, List<int> businessType, int intervalSecond)
        {
            _businessType = businessType;
            _intervalSecond = intervalSecond;
            if (_instance == null)
            {
                _instance = new EventBusTaskServiceHandler(serverName, intervalMilliseconds);
            }
            return _instance;
        }

        #endregion

        private EventBusTaskServiceHandler(string serverName, int intervalMilliseconds)
            : base(serverName, intervalMilliseconds)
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
            EventBusTaskService.EventBusTaskJob(_businessType, _intervalSecond).Wait();
        }
    }
}
