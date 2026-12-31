using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.Business.Flush;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    /// <summary>
    /// 集团层公共商品库相关刷数据
    /// </summary>
    public class GroupPubProductConsole
    {
        #region GetInstance
        private static Lazy<GroupPubProductConsole> _lazy = new Lazy<GroupPubProductConsole>(() => { return new GroupPubProductConsole(); });
        public static GroupPubProductConsole GetInstance => _lazy.Value;
        private GroupPubProductConsole() { }
        #endregion

        public void Flush()
        {
            Console.WriteLine("欢迎使用集团公共商品库需求刷数据程序");
            Console.WriteLine("要使用此程序前，请先完成以下几条：");
            Console.WriteLine("如果以上已经全部完成，请直接输入回车键开始刷数据（预计耗时 20 秒钟）");
            Console.ReadLine();

            GroupPubProducFlushtBusiness.GetInstance.Flush();
        }
    }
}
