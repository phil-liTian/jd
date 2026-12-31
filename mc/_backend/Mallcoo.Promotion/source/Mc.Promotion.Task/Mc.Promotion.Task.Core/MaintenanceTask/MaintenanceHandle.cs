using Mc.Log;
using Mc.Promotion.Task.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Service.MaintenanceTask
{
    /// <summary>
    /// 维保任务
    /// </summary>
    public class MaintenanceHandle : Handle
    {
        #region GetInstance

        private static Lazy<MaintenanceHandle> _instance = new Lazy<MaintenanceHandle>(() => new MaintenanceHandle("MaintenanceTaskService"));

        public static MaintenanceHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private MaintenanceHandle(string serverName)
            : base(serverName, 1000 * 60 * 60 * 8)   //每8个小时执行一次，1000 * 60 * 60 * 8
        {
            //服务启动的时候就去执行一次
            base.isFirst = false;
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            try
            {
                MaintenanceTaskService.ExcuteJob().Wait();
            }
            catch (Exception ex)
            {
                Log4Helper.GetInstance.Info("MaintenanceTaskService Error,message：{0}", ex.ToString());
            }
        }
    }
}
