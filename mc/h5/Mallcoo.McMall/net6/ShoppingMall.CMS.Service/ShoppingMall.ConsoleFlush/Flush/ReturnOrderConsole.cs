using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    /// <summary>
    /// 指定退款订单 修复
    /// </summary>
    public class ReturnOrderConsole
    {
        #region GetInstance
        private static Lazy<ReturnOrderConsole> _lazy = new Lazy<ReturnOrderConsole>(() => { return new ReturnOrderConsole(); });
        public static ReturnOrderConsole GetInstance
        {
            get { return _lazy.Value; }
        }
        private ReturnOrderConsole() { }
        #endregion

        public void Flush()
        {
            Console.WriteLine("欢迎使用退款单更新程序");
            Console.WriteLine("0. 请检查对应的数据连接配置是否为准确");
            Console.WriteLine("如果已经准备好，请直接输入回车键开始刷数据（预计耗时 20 秒钟）");
            Console.ReadLine();

            ReturnOrderFlushBusiness.GetInstance.Flush(2395921, 2031759);
        }
    }
}
