using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ConsoleFlush.Flush
{
    /// <summary>
    /// jdvop工具
    /// </summary>
    public class JDVOPConsole
    {
        #region GetInstance
        private static Lazy<JDVOPConsole> _lazy = new Lazy<JDVOPConsole>(() => { return new JDVOPConsole(); });
        public static JDVOPConsole GetInstance => _lazy.Value;
        private JDVOPConsole() { }
        #endregion

        /// <summary>
        /// 生成
        /// </summary>
        public void Generate()
        {
            Console.WriteLine($"生成的最终url是：{JDVOPCommon.GetAuthorizeForVopUrl()}");
        }
    }
}
