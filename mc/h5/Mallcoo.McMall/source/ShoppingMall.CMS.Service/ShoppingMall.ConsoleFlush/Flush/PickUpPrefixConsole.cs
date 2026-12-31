using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    public class PickUpPrefixConsole
    {
        #region GetInstance
        private static Lazy<PickUpPrefixConsole> _lazy = new Lazy<PickUpPrefixConsole>(() => { return new PickUpPrefixConsole(); });
        public static PickUpPrefixConsole GetInstance => _lazy.Value;
        private PickUpPrefixConsole() { }
        #endregion
        public void Flush()
        {
            Console.WriteLine("欢迎使用自提码添加前缀程序");
            Console.WriteLine("如果已经准备好，请直接输入回车键开始刷数据（预计耗时 20 秒钟）");
            Console.ReadLine();

            PickUpPrefixFlushBusiness.GetInstance.Flush();
        }
    }
}
