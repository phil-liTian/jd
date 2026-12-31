using Mc.ClientUser.Service.TaskService.BatchUpLoadEBTask;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.BatchUpLoadEBTask
{
    public class BatchUpLoadEBTaskServiceHandler : Util.Handle
    {
        #region GetInstance

        private static BatchUpLoadEBTaskServiceHandler _instance = null;
        private static List<int> _businessType = new List<int>();
        private static int _intervalSecond = 5;

        public static BatchUpLoadEBTaskServiceHandler GetInstance(string serverName, int intervalMilliseconds, List<int> businessType, int intervalSecond)
        {
            _businessType = businessType;
            _intervalSecond = intervalSecond;
            if (_instance == null)
            {
                _instance = new BatchUpLoadEBTaskServiceHandler(serverName, intervalMilliseconds);
            }
            return _instance;
        }

        #endregion

        private BatchUpLoadEBTaskServiceHandler(string serverName, int intervalMilliseconds)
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
            BatchUpLoadEBTaskService.BatchUpLoadEBTaskJob(_businessType, _intervalSecond).Wait();
        }
    }
}
