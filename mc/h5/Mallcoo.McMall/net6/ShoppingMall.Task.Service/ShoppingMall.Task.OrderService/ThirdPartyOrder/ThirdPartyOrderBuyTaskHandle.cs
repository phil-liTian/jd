using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class ThirdPartyOrderBuyTaskHandle : DelHandle
    {
        #region GetInstance

        private static Lazy<ThirdPartyOrderBuyTaskHandle> _instance = new Lazy<ThirdPartyOrderBuyTaskHandle>(() => new ThirdPartyOrderBuyTaskHandle("ThirdPartyOrderBuyTaskService"));

        public static ThirdPartyOrderBuyTaskHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        private ThirdPartyOrderBuyTaskHandle(string serverName)
            : base(serverName)
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serverName"></param>
        public ThirdPartyOrderBuyTaskHandle()
            : base("ThirdPartyOrderBuyTaskService")
        {

        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <returns></returns>
        protected override TimeSpan GetIntervalMilliseconds()
        {
            return TimeSpan.FromSeconds(WebConfig.ThirdPartyOrderBuyTaskTime);
        }

        protected override Action ProcessWorkAction
        {
            get { return ProcessJob; }
        }

        private void ProcessJob()
        {
            try
            {
                //Loger.GetInstance.LogInfo("ThirdPartyOrderBuyTaskService is execute");

                //ThirdPartyOrderBuyTaskService service = new ThirdPartyOrderBuyTaskService();

                //service.DisposeThirdPartyOrder();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("ThirdPartyOrderBuyTaskService Error,message：{0}", ex.ToString());
            }
        }
    }
}
