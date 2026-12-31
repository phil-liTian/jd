using ShoppingMall.CMS.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    public class ProductCostPriceUpdateConsole
    {
        #region GetInstance
        private static Lazy<ProductCostPriceUpdateConsole> _lazy = new Lazy<ProductCostPriceUpdateConsole>(() => { return new ProductCostPriceUpdateConsole(); });
        public static ProductCostPriceUpdateConsole GetInstance => _lazy.Value;
        private ProductCostPriceUpdateConsole() { }
        #endregion

        public void Flush()
        {
            Console.WriteLine("欢迎使用商场公共商品库商品成本价更新程序");
            Console.WriteLine("0. 请检查对应的数据连接配置是否为准确");
            Console.WriteLine("如果已经准备好，请直接输入回车键开始刷数据（预计耗时 10 分钟左右）");
            Console.ReadLine();
            ProductCostPriceUpdateBusiness.GetInstance.Flush();
        }
    }
}
