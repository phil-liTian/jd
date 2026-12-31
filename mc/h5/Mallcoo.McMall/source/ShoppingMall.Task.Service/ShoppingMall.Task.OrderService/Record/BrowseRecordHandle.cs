using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Record
{
    public class BrowseRecordHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<BrowseRecordHandle> _instance = new Lazy<BrowseRecordHandle>(() => new BrowseRecordHandle("BrowseRecordService"));

        public static BrowseRecordHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private BrowseRecordHandle(string serverName)
            : base(serverName, 1000 * 30)
        {

        }

        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        public BrowseRecordHandle()
            : base("BrowseRecordService", 1000 * 30)
        {

        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(30);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            try
            {
                //Loger.GetInstance.LogInfo("BrowseRecordService is execute");
                //BrowseRecordService.Job();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("BrowseRecordService Error,message：{0}", ex.ToString());
            }
        }
    }
}
