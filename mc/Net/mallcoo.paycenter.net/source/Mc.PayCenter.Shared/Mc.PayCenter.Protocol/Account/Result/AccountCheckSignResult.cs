using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 查看用户是否签约
    /// </summary>
    public class AccountCheckSignResult
    {
        /// <summary>
        /// 是否已经签约
        /// </summary>
        public bool HasSign { get; set; }
    }
}
