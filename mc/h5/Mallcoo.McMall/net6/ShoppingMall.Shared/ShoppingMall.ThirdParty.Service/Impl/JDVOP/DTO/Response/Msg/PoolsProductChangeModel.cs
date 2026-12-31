using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response.Msg
{
    public class PoolsProductChangeModel
    {

        /// <summary>
        /// 商品编号
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// 1添加，2删除
        /// </summary>
        public int State { get; set; }

    }
}
