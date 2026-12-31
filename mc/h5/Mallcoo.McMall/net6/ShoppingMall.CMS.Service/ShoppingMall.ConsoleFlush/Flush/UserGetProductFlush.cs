using ShoppingMall.CMS.Business.Flush;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    /// <summary>
    /// 重新计算用户购买商品数量
    /// </summary>
    public class UserGetProductFlush
    {
        #region GetInstance
        private static Lazy<UserGetProductFlush> _lazy = new Lazy<UserGetProductFlush>(() => { return new UserGetProductFlush(); });
        public static UserGetProductFlush GetInstance => _lazy.Value;
        private UserGetProductFlush() { }
        #endregion

        public void Flush()
        {
            Console.WriteLine("欢迎使用 重新计算用户购买商品数量 程序（预计耗时 5 分钟）");

            UserGetProductFlushBusiness.GetInstance.Flush();
        }
    }
}
