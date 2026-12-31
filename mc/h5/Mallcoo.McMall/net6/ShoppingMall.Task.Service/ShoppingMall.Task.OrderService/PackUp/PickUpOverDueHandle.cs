using ShoppingMall.Task.OrderService.PackUp;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public  class PickUpOverDueHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<PickUpOverDueHandle> _instance = new Lazy<PickUpOverDueHandle>(() => new PickUpOverDueHandle("PickUpOverDueService"));

        public static PickUpOverDueHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        private PickUpOverDueHandle(string serverName)
            : base(serverName, 1000 * 30)
        {

        }


        /// <summary>
        /// 每一分钟执行一次Job
        /// </summary>
        /// <param name="serverName"></param>
        public PickUpOverDueHandle()
            : base("PickUpOverDueService", 1000 * 30)
        {

        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(3);
        }
        protected override Action ProcessWorkAction => ProcessJob;

        private void ProcessJob()
        {
            try
            {
                //Stopwatch swatch = Stopwatch.StartNew();
                //swatch.Start();

                //Loger.GetInstance.LogInfo("PickUpOverDueService is execute");
                //PickUpOverDueService.GetInstance.Job();
                //swatch.Stop();
                //Loger.GetInstance.LogInfo("【PickUpOverDueService】执行时间:" + swatch.ElapsedMilliseconds.ToString());
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("PickUpOverDueService Error,message：{0}", ex.ToString());
            }
        }
    }
}
