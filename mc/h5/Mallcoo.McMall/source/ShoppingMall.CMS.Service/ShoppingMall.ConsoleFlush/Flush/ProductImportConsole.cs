using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    /// <summary>
    /// 商品导入
    /// </summary>
    public class ProductImportConsole
    {
        #region GetInstance
        private static Lazy<ProductImportConsole> _lazy = new Lazy<ProductImportConsole>(() => { return new ProductImportConsole(); });
        public static ProductImportConsole GetInstance => _lazy.Value;
        private ProductImportConsole() { }
        #endregion


        public void Import()
        {
            Console.WriteLine("欢迎使用 电商期 需求刷数据程序");
            Console.WriteLine("要使用此程序前，请先完成以下几条：");
            Console.WriteLine("1. 数据配置正确。");
            Console.WriteLine("2. 当前导入Excel文件,必须要在当前文件夹下。");
            Console.WriteLine("3. 确定当前商场Id 与商户Id。");
            Console.WriteLine("如果以上已经全部完成，请直接输入回车键开始刷数据（预计耗时 5 分钟）");
            Console.ReadLine();

            //ProductImportBusiness.GetInstance.Import("批量商品导入.xls", 12064);

        }
    }
}
