using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    public class MoneyOffConsole
    {
        #region GetInstance
        private static Lazy<MoneyOffConsole> _lazy = new Lazy<MoneyOffConsole>(() => { return new MoneyOffConsole(); });
        public static MoneyOffConsole GetInstance => _lazy.Value;
        private MoneyOffConsole() { }
        #endregion

        public void Flush()
        {
            Console.WriteLine("欢迎使用满减老数据更新程序");
            Console.WriteLine("0. 请检查对应的数据连接配置是否为准确");
            Console.WriteLine("如果已经准备好，请直接输入回车键开始刷数据（预计耗时 20 秒钟）");
            Console.ReadLine();

            MoneyOffFlushBusiness.GetInstance.Flush();
        }
    }
}
