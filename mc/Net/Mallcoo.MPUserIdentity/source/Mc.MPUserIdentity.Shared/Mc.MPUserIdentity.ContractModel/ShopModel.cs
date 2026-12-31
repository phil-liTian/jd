using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel
{
    /// <summary>
    /// 商家
    /// </summary>
    public class ShopModel
    {
        /// <summary>
        /// 商家ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商家Logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string Name { get; set; }

    }
}
