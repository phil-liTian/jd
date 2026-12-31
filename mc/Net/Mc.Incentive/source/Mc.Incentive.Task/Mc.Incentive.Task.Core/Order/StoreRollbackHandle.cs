using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Core.Order
{
    /// <summary>
    /// 库存退回任务
    /// </summary>
    public class StoreRollbackHandle : Handle
    {
        #region GetInstance

        private static Lazy<StoreRollbackHandle> _instance = new Lazy<StoreRollbackHandle>(() => new StoreRollbackHandle("满赠库存退换任务"));

        public static StoreRollbackHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion
        private StoreRollbackHandle(string serverName)
            : base(serverName)
        { }

        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(ConfigHelper.StoreRollbackTime);
        }

        protected override Action ProcessWorkAction
        {
            get
            {
                return ProcessWork;
            }
        }

        private new void ProcessWork()
        {
            try
            {
                StoreRollbackTask.GetInstance.StoreRollback().Wait();
                //Mc.Log.Log4Helper.GetInstance.Info("StoreRollbackHandle job start");
            }
            catch (Exception ex)
            {
                Mc.Log.Log4Helper.GetInstance.Error("StoreRollbackHandle error，{0}", ex);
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
