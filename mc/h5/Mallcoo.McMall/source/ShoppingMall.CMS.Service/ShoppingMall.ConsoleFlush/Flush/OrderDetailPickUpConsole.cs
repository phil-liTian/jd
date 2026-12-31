using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    public class OrderDetailPickUpConsole
    {
        #region GetInstance
        private static Lazy<OrderDetailPickUpConsole> _lazy = new Lazy<OrderDetailPickUpConsole>(() => { return new OrderDetailPickUpConsole(); });
        public static OrderDetailPickUpConsole GetInstance => _lazy.Value;
        private OrderDetailPickUpConsole() { }
        #endregion

        public void Flush()
        {
            Console.WriteLine("欢迎使用订单自提刷入PickUpCompleteDate程序");
            Console.WriteLine("0. 请检查对应的数据连接配置是否为准确");
            Console.WriteLine("如果已经准备好，请直接输入回车键开始刷数据（预计耗时 20 秒钟）");
            Console.ReadLine();

            OrderDetailPickUpFlushBusiness.GetInstance.Flush();
        }
    }
}
