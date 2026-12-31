using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.Client
{
    /// <summary>
    /// 优惠活动接口客户端
    /// </summary>
    public partial class APIClient
    {
        #region 测试

        /// <summary>
        /// 同步
        /// </summary>
        /// <returns></returns>
        public string Test()
        {
            return _client.Get<string>(APIUrl.Test);
        }

        /// <summary>
        /// 异步
        /// </summary>
        /// <returns></returns>
        public async Task<string> TestAsync()
        {
            return await _client.GetAsync<string>(APIUrl.Test);
        }

        #endregion 
    }
}
