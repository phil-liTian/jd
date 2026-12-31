using Mc.Log;
using Mc.Promotion.Task.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Service.ShopPGTask
{
    /// <summary>
    /// 商户的是否有优惠和是否有团购
    /// </summary>
    public class ShopPGHandle : Handle
    {
        #region GetInstance

        private static Lazy<ShopPGHandle> _instance = new Lazy<ShopPGHandle>(() => new ShopPGHandle("ShopPGTaskService"));

        public static ShopPGHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private ShopPGHandle(string serverName)
            : base(serverName, 1000 * 60 * 60 * 8)   //每8个小时执行一次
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
                Log4Helper.GetInstance.Info("ShopPGTaskService is execute");
                ShopPGTaskService.shopPGJob().Wait();
            }
            catch (Exception ex)
            {
                Log4Helper.GetInstance.Info("ShopPGTaskService Error,message：{0}", ex.ToString());
            }
        }
    }
}
