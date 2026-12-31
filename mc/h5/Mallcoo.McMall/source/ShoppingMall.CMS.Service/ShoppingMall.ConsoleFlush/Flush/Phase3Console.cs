using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    /// <summary>
    /// 积分商城 3 期 上线前刷需求
    /// </summary>
    public class Phase3Console
    {
        #region GetInstance
        private static Lazy<Phase3Console> _lazy = new Lazy<Phase3Console>(() => { return new Phase3Console(); });
        public static Phase3Console GetInstance => _lazy.Value;
        private Phase3Console() { }
        #endregion

        public void Flush()
        {
            Console.WriteLine("欢迎使用 积分商城3期 需求刷数据程序");
            Console.WriteLine("要使用此程序前，请先完成以下几条：");
            Console.WriteLine("1. 整个积分商城项目已经全部下线禁止使用。");
            Console.WriteLine("2. mysql(poingmall)和mongodb（MallcooShoppingMall）已经做过数据库级别的完整备份。");
            Console.WriteLine("3. 相关的mysql数据库结构已经全部调整。");
            Console.WriteLine("4. 积分商城相关项目已经全部发布线上（shopping.mp、shopping.mpapi、shopping.task、shopping.m、shopping.api）。");
            Console.WriteLine("如果以上已经全部完成，请直接输入回车键开始刷数据（预计耗时 5 分钟）");
            Console.ReadLine();

            Phase3FlushBusiness.GetInstance.Flush();

        }

        public void FixData()
        {
            Console.WriteLine("欢迎使用 积分商城3期 需求刷数据程序");
            Console.WriteLine("要使用此程序前，请先完成以下几条：");
            Console.WriteLine("1. 整个积分商城项目已经全部下线禁止使用。");
            Console.WriteLine("2. mysql(poingmall)和mongodb（MallcooShoppingMall）已经做过数据库级别的完整备份。");
            Console.WriteLine("3. 相关的mysql数据库结构已经全部调整。");
            Console.WriteLine("4. 积分商城相关项目已经全部发布线上（shopping.mp、shopping.mpapi、shopping.task、shopping.m、shopping.api）。");
            Console.WriteLine("如果以上已经全部完成，请直接输入回车键开始刷数据（预计耗时 5 分钟）");
            Console.ReadLine();

            Phase3FlushBusiness.GetInstance.FixData();
        }
    }
}
