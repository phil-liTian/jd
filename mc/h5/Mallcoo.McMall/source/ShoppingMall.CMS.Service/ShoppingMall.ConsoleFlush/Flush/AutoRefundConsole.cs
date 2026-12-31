using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    public class AutoRefundConsole
    {
        #region GetInstance
        private static Lazy<AutoRefundConsole> _lazy = new Lazy<AutoRefundConsole>(() => { return new AutoRefundConsole(); });
        public static AutoRefundConsole GetInstance => _lazy.Value;
        private AutoRefundConsole() { }
        #endregion
        public void Flush()
        {
            Console.WriteLine("欢迎使用自动退款、自动完成程序");
            Console.WriteLine("0. 请检查对应的数据连接配置、ShoppingService站点URL配置是否为准确");
            Console.WriteLine("1. 自动退款：请在执行目录生成一个‘AutoRefundOrderNos.txt’文件，将需要自动退款的OrderNo存入文本，每行一条OrderNo数据");
            Console.WriteLine("2. 自动完成：请在执行目录生成一个‘AutoCompleteOrderNos.txt’文件，将需要自动完成交易的OrderNo存入文本，每行一条OrderNo数据");
            Console.WriteLine("如果已经准备好，请直接输入回车键开始刷数据（预计耗时 20 秒钟）");
            Console.ReadLine();

            AutoRefundBusiness.GetInstance.Flush();
        }
    }
}
