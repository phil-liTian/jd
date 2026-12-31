using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Shared.Tools.Network
{
    /// <summary>
    /// 网络相关工具集合
    /// </summary>
    public class Tools
    {
        #region 验证作用域

        /// <summary>
        /// 验证作用域
        /// </summary>
        /// <param name="url">需要验证作用域的URL</param>
        /// <param name="ScopeList">作用域集合</param>
        /// <returns></returns>
        public static bool IsVerificationScope(string url, List<string> ScopeList)
        {
            bool isScope = false;
            foreach (var item in ScopeList)
            {
                if (!url.Contains("://"))
                    url = "http://" + url;

                if (new Uri(url).Host.Contains(item))
                {
                    isScope = true;
                    break;
                }
            }

            return isScope;
        }

        #endregion
    }
}
