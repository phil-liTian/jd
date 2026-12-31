using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Response
{
    /// <summary>
    /// 适用门店信息
    /// </summary>
    public class BusinessDto
    {
        /// <summary>
        /// 品牌名称
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 适用门店集合
        /// </summary>
        public List<StoreDto> store { get; set; }
    }
}
