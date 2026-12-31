using Mallcoo.Liteapp.Intercept.Filter.Model;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Liteapp.Intercept.Filter.Apollo
{
    /// <summary>
    /// apollo配置信息
    /// </summary>
    public class ApolloAppConfig
    {
        /// <summary>
        /// 项目配置字典（key：业务标识，value：对应配置，只有0和1）
        /// </summary>
        public ConcurrentDictionary<string, string> ProjectConfigDic { get; set; }

        /// <summary>
        /// 配置校验
        /// </summary>
        /// <returns></returns>
        internal bool IsValid()
        {
            if (ProjectConfigDic == null || ProjectConfigDic.Count == 0)
            {
                return false;
            }

            return true;
        }
    }
}
