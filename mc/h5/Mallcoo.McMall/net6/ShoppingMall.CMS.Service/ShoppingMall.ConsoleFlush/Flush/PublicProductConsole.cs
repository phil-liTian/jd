using ShoppingMall.CMS.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    /// <summary>
    /// 公共商品需求上线需要刷的数据
    /// </summary>
    public class PublicProductConsole
    {
        #region GetInstance
        private static Lazy<PublicProductConsole> _lazy = new Lazy<PublicProductConsole>(() => { return new PublicProductConsole(); });
        public static PublicProductConsole GetInstance
        {
            get { return _lazy.Value; }
        }
        private PublicProductConsole() { }
        #endregion 

        public void Flush()
        {
            Console.WriteLine("欢迎使用公共商品库需求刷数据程序");
            Console.WriteLine("要使用此程序前，请先完成以下几条：");
            Console.WriteLine("1. 整个积分商城项目已经全部下线禁止使用。");
            Console.WriteLine("2. mysql(poingmall)和mongodb（MallcooShoppingMall）已经做过数据库级别的完整备份。");
            Console.WriteLine("3. 相关的mysql数据库结构已经全部调整。");
            Console.WriteLine("4. 积分商城相关项目已经全部发布线上（shopping.mp、shopping.mpapi、shopping.task、shopping.m、shopping.api）。");
            Console.WriteLine("如果以上已经全部完成，请直接输入回车键开始刷数据（预计耗时 1 分钟）");
            Console.ReadLine();

            PublicProductFlushBusiness.GetInstance.Flush();
        }
    }
}
