using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.Business.Flush.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush.Custom
{
   /// <summary>
   /// 定制相关
   /// </summary>
    public class CustomConsole
    {
        #region GetInstance
        private static Lazy<CustomConsole> _lazy = new Lazy<CustomConsole>(() => { return new CustomConsole(); });
        public static CustomConsole GetInstance => _lazy.Value;
        private CustomConsole() { }
        #endregion

        /// <summary>
        /// 请检查好相关配置
        /// </summary>
        public void Flush()
        {
            Console.WriteLine("欢迎使用定制单更新所属渠道的程序");
            Console.WriteLine($"1. 请检查好相关配置");
            Console.WriteLine("如果已经准备好，请直接输入回车键开始刷数据（预计耗时 5 分钟）");
            Console.ReadLine();

             CustomOrderBusiness.GetInstance.FlushOrderChannel(10365).GetAwaiter();

            Console.ReadLine();
        }
    }
}
