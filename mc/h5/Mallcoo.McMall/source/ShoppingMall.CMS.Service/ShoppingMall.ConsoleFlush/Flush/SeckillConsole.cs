using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    public class SeckillConsole
    {
        #region GetInstance
        private static Lazy<SeckillConsole> _lazy = new Lazy<SeckillConsole>(() => { return new SeckillConsole(); });
        public static SeckillConsole GetInstance => _lazy.Value;
        private SeckillConsole() { }
        #endregion
        public void Flush()
        {
            Console.WriteLine("欢迎使用秒杀老数据更新程序");
            Console.WriteLine("0. 请检查对应的数据连接配置是否为准确");
            Console.WriteLine("如果已经准备好，请直接输入回车键开始刷数据（预计耗时 20 秒钟）");
            Console.ReadLine();

            SeckillFlushBusiness.GetInstance.Flush();
        }
    }
}
