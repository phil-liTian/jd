using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    /// <summary>
    /// 处理订单的提货时间
    /// </summary>
    public class ReceiptTimeConsole
    {
        #region GetInstance
        private static Lazy<ReceiptTimeConsole> _lazy = new Lazy<ReceiptTimeConsole>(() => { return new ReceiptTimeConsole(); });
        public static ReceiptTimeConsole GetInstance => _lazy.Value;
        private ReceiptTimeConsole() { }
        #endregion

        /// <summary>
        /// 刷新订单确认收货时间
        /// </summary>
        public void Flush()
        {
            Console.WriteLine("欢迎使用处理订单提货时间刷数据程序");
            Console.WriteLine("要使用此程序前，请先完成以下几条：");
            Console.WriteLine("1. 相关需求已经全部上线");
            Console.WriteLine("如果以上已经全部完成，请直接输入回车键开始刷数据（预计耗时 20 秒钟）");
            Console.ReadLine();

            ReceiptTimeFlushBusiness.GetInstance.Flush();
        }
    }
}
