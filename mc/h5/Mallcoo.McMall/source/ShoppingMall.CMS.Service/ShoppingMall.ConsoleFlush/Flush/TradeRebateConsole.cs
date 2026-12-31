using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
   
    public class TradeRebateConsole
    {
        #region GetInstance
        private static Lazy<TradeRebateConsole> _lazy = new Lazy<TradeRebateConsole>(() => { return new TradeRebateConsole(); });
        public static TradeRebateConsole GetInstance
        {
            get { return _lazy.Value; }
        }
        private TradeRebateConsole() { }
        #endregion 

        public void Flush()
        {
            Console.WriteLine("欢迎使用TradeRebate刷数据程序");
            Console.WriteLine("该程序将通过TradeRebateNo找到对应的Order, 并将Order表上的OrderTradeID赋值到TradeRebate表的OrderTradeID上");
            Console.WriteLine("如果以上已经全部完成，请直接输入回车键开始刷数据（预计耗时 1 分钟）");
            Console.ReadLine();

            TradeRebateFlushBusiness.GetInstance.Flush();
        }
    }
}
