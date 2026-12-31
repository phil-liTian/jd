using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
   
    public class ProductFlushConsole
    {
        #region GetInstance
        private static Lazy<ProductFlushConsole> _lazy = new Lazy<ProductFlushConsole>(() => { return new ProductFlushConsole(); });
        public static ProductFlushConsole GetInstance
        {
            get { return _lazy.Value; }
        }
        private ProductFlushConsole() { }
        #endregion 

        public void Flush()
        {
            Console.WriteLine("欢迎使用商品表刷数据程序");
            Console.WriteLine("要使用此程序前，请先完成以下几条：");
            Console.WriteLine("如果以上已经全部完成，请直接输入回车键开始刷数据（预计耗时 1 分钟）");
            Console.ReadLine();

            ProductFlushBusiness.GetInstance.Flush();
        }

        public void ProductHistoryFlush() {
            Console.WriteLine("欢迎使用商品历史上下架刷数据程序");
            Console.WriteLine("要使用此程序前，请先完成以下几条：");
            Console.WriteLine("0. 请检查对应的数据连接配置是否为准确");
            Console.WriteLine("如果以上已经全部完成，请直接输入回车键开始刷数据（预计耗时 5 分钟）");
            Console.ReadLine();

            ProductFlushBusiness.GetInstance.ProductHistoryFlush();
        }
    }
}
