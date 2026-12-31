using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Config
{
    /// <summary>
    /// 
    /// </summary>
    public class GetShopIDsByMallAndChannelRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 渠道ID集合
        /// </summary>
        public List<long> ChannelIDs { get; set; }
    }
}
