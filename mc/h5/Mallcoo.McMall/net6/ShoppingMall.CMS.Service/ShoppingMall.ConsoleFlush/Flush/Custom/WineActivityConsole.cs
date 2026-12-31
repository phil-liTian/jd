using ShoppingMall.CMS.Business.Flush.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush.Custom
{
    /// <summary>
    /// 酉无忌 三五好友酒局 数据处理
    /// </summary>
    public class WineActivityConsole
    {
        #region GetInstance
        private static Lazy<WineActivityConsole> _lazy = new Lazy<WineActivityConsole>(() => { return new WineActivityConsole(); });
        public static WineActivityConsole GetInstance => _lazy.Value;
        private WineActivityConsole() { }
        #endregion

        /// <summary>
        /// 刷新之前没有活动批次号的酒局
        /// </summary>
        public void FlushActNo()
        {
            Console.WriteLine("欢迎使用三五好友酒局-刷新之前没有活动批次号酒局的程序");
            Console.WriteLine($"1. 请检查使用的默认活动号已与产品确认（当前使用的活动号：{WineActivityFlushBusiness.FLUSH_ACTNO_DEFAULT}）");
            Console.WriteLine("如果已经准备好，请直接输入回车键开始刷数据（预计耗时 5 秒钟）");
            Console.ReadLine();

            WineActivityFlushBusiness.GetInstance.FlushActNo();

            Console.ReadLine();
        }



        /// <summary>
        /// 刷新用户参与次数记录
        /// </summary>
        public void FlushLimit()
        {
            Console.WriteLine("欢迎使用三五好友酒局-聚合11月10号用户创建酒局次数的程序");
            Console.WriteLine($"1. 本程序会先将 用户参与次数记录表（WineActivityUserLimit）全表进行清理，然后再重新聚合，请先确认好");
            Console.WriteLine("如果已经准备好，请直接输入回车键开始刷数据（预计耗时 10 秒钟）");
            Console.ReadLine();

            WineActivityFlushBusiness.GetInstance.FlushLimit();

            Console.ReadLine();
        }
    }
}
