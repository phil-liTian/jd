using Mc.ClientUser.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.TaskService.ThirdPartMemberTask
{
    public class ThirdPartMemberBindServiceHandler : Handle
    {
        #region GetInstance

        private static Lazy<ThirdPartMemberBindServiceHandler> _instance = new Lazy<ThirdPartMemberBindServiceHandler>(() => new ThirdPartMemberBindServiceHandler("ThirdPartMemberBindService"));

        public static ThirdPartMemberBindServiceHandler GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private ThirdPartMemberBindServiceHandler(string serverName)
            : base(serverName)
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
            ThirdPartMemberBindService.ThirdPartMemberBindJob().Wait();
        }
    }
}
