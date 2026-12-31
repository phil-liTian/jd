using ShoppingMall.CMS.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    /// <summary>
    /// 刷新DistributionConsole表数据
    /// </summary>
    public class DistributionConsole
    {
        #region GetInstance
        private static Lazy<DistributionConsole> _lazy = new Lazy<DistributionConsole>(() => { return new DistributionConsole(); });
        public static DistributionConsole GetInstance => _lazy.Value;
        private DistributionConsole() { }
        #endregion

        public void Flush()
        {
            Console.WriteLine("欢迎使用刷数据程序");
            Console.ReadLine();

            DistributionFlusBusiness.GetInstance.Flush();
        }

        /// <summary>
        /// 刷分销员绑定时间、绑定状态
        /// </summary>
        public void FlushBindingStatus()
        {
            Console.WriteLine("欢迎使用刷数据程序");
            Console.ReadLine();

            DistributionFlusBusiness.GetInstance.FlushBindingStatus();
        }
    }
}
