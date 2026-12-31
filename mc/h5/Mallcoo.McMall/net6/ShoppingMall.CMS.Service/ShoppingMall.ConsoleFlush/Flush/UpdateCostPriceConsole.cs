using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    public class UpdateCostPriceConsole
    {
        #region GetInstance
        private static Lazy<UpdateCostPriceConsole> _lazy = new Lazy<UpdateCostPriceConsole>(() => { return new UpdateCostPriceConsole(); });
        public static UpdateCostPriceConsole GetInstance => _lazy.Value;
        private UpdateCostPriceConsole() { }
        #endregion
        public void Flush() {
            Console.WriteLine("欢迎使用成本价格刷数据程序");
            Console.WriteLine("要使用此程序前，请先完成以下几条：");
            Console.WriteLine("1. 数据库相应表字段是否已经添加");
            Console.WriteLine("如果以上已经全部完成，请直接输入回车键开始刷数据（预计耗时 20 秒钟）");
            Console.ReadLine();
            Stopwatch sw = new Stopwatch();
            sw.Start();
            UpdateCostPriceFlushBusiness.GetInstance.Update(sw);
            sw.Stop();
            TimeSpan ts2 = sw.Elapsed;
            Console.WriteLine("本次共花费{0}ms.", ts2.TotalMilliseconds);
            Console.ReadLine();
        }
    }
}
