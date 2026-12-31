using ShoppingMall.CMS.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    /// <summary>
    /// 刷新MallConfig表数据
    /// </summary>
    public class MallConfigConsole
    {
        #region GetInstance
        private static Lazy<MallConfigConsole> _lazy = new Lazy<MallConfigConsole>(() => { return new MallConfigConsole(); });
        public static MallConfigConsole GetInstance => _lazy.Value;
        private MallConfigConsole() { }
        #endregion

        public void Flush()
        {
            Console.WriteLine("欢迎使用公共商品库需求刷数据程序");
            Console.WriteLine("要使用此程序前，请先完成以下几条：");
            Console.WriteLine("如果以上已经全部完成，请直接输入回车键开始刷数据（预计耗时 20 秒钟）");
            Console.ReadLine();

            MallConfigFlushBusiness.GetInstance.Flush();
        }
    }
}
