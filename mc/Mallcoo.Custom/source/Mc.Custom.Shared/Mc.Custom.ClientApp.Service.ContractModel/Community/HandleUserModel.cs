using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// 处理用户
    /// </summary>
    public class HandleUserModel
    {
        /// <summary>
        /// 用户id
        /// </summary>
        public long  UID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<long> Ids { get; set; }
    }
}
