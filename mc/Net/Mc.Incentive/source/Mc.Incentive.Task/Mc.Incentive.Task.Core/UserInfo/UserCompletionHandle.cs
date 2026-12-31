using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Core.UserInfo
{
    /// <summary>
    /// 所有表的用户信息补全Handle
    /// </summary>
    public class UserCompletionHandle : Handle
    {
        #region GetInstance
        private static Lazy<UserCompletionHandle> _lazy = new Lazy<UserCompletionHandle>(() => { return new UserCompletionHandle("所有表的用户信息补全任务"); });
        public static UserCompletionHandle GetInstance => _lazy.Value;
        private UserCompletionHandle(string serverName) : base(serverName) { }
        #endregion

        protected override Action ProcessWorkAction
        {
            get
            {
                return ProcessWork;
            }
        }

        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(ConfigHelper.UserCompletionTime);
        }

        private new void ProcessWork()
        {
            try
            {
                UserCompletionTask.GetInstance.Completion().Wait();
                //Mc.Log.Log4Helper.GetInstance.Info("UserCompletionHandle job start");
            }
            catch (Exception ex)
            {
                Mc.Log.Log4Helper.GetInstance.Info("UserCompletionHandle error，{0}", ex);
            }
        }

        protected override Action StopCheckAction
        {
            get
            {
                return null;
            }
        }
    }
}
