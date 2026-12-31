using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    public class RefundOrderDataConsole
    {
        private static Lazy<RefundOrderDataConsole> _lazy = new Lazy<RefundOrderDataConsole>(() => { return new RefundOrderDataConsole(); });
        public static RefundOrderDataConsole GetInstance => _lazy.Value;
        private RefundOrderDataConsole() { }


        public void Flush()
        {
            Console.WriteLine("欢迎使用退款数据矫正程序");
            Console.WriteLine("请检查对应的数据连接配置、ShoppingService站点URL配置是否为准确");
            Console.WriteLine("如果已经准备好，请直接输入回车键开始刷数据（预计耗时 60 秒钟）");
            Console.ReadLine();

            RefundOrderDataBusiness.GetInstance.Flush();
        }
    }
}
