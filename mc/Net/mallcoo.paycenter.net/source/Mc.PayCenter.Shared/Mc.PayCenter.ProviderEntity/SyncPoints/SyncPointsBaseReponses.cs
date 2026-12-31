using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.ProviderEntity
{
    /// <summary>
    /// 同步积分返回值
    /// </summary>
    public class SyncPointsBaseReponses
    {
        /// <summary>
        /// 错误码	
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 错误提示
        /// </summary>
        public string message { get; set; }
    }
}
