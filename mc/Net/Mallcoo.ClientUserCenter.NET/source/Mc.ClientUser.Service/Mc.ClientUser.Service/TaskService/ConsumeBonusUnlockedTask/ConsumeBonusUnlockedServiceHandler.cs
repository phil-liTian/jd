using Mc.ClientUser.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.TaskService.ConsumeBonusUnlockedTask
{
    public class ConsumeBonusUnlockedServiceHandler : Handle
    {
        #region GetInstance

        private static Lazy<ConsumeBonusUnlockedServiceHandler> _instance = new Lazy<ConsumeBonusUnlockedServiceHandler>(() => new ConsumeBonusUnlockedServiceHandler("ConsumeBonusUnlockedService"));

        public static ConsumeBonusUnlockedServiceHandler GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private ConsumeBonusUnlockedServiceHandler(string serverName)
            : base(serverName, 30 * 1000)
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
            ConsumeBonusUnlockedService.ConsumeBonusUnlockedJob().Wait();
        }
    }
}
