using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.ProviderEntity
{
    /// <summary>
    /// 同步积分返回类型
    /// </summary>
    public class SyncPointsResponse : SyncPointsBaseReponses
    {
        /// <summary>
        /// 请求体
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// 返回值
        /// </summary>
        public string Result { get; set; }
    }
}
