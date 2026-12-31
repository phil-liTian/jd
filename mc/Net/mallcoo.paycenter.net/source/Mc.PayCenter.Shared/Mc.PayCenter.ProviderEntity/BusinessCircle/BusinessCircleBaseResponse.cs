using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.ProviderEntity.BusinessCircle
{

    /// <summary>
    /// 
    /// </summary>
    public class BusinessCircleBaseResponse
    {
        /// <summary>
        /// 错误码	
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 错误提示
        /// </summary>
        public string message { get; set; }
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }
    }
}
