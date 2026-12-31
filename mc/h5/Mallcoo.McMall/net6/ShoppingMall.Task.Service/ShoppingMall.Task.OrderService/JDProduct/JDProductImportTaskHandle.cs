using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class JDProductImportTaskHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<JDProductImportTaskHandle> _instance = new Lazy<JDProductImportTaskHandle>(() => new JDProductImportTaskHandle("JDProductImportTaskService"));

        public static JDProductImportTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        private JDProductImportTaskHandle(string serverName)
            : base(serverName)
        {

        }
        /// <summary>
        /// 重载
        /// </summary>
        /// <param name="serverName"></param>
        public JDProductImportTaskHandle()
            : base("JDProductImportTaskService")
        {

        }
        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(WebConfig.JDProductImportTaskTime);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            try
            {
                //Loger.GetInstance.LogInfo("JDProductImportTaskService is execute");

                //JDProductImportTaskService service = new JDProductImportTaskService();

                //System.Threading.Tasks.Task.Run(async () =>
                //{
                //    Stopwatch swatch = Stopwatch.StartNew();
                //    swatch.Start();
                //    await service.JDProductImport();

                //    swatch.Stop();
                //    Loger.GetInstance.LogInfo("【JDProductImportTaskService】执行时间:" + swatch.ElapsedMilliseconds.ToString());
                //});
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("JDProductImportTaskService Error,message：{0}", ex.ToString());
            }
        }
    }
}
