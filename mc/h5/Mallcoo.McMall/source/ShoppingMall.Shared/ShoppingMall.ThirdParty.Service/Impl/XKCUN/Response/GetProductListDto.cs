using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Response
{

    /// <summary>
    /// 商品列表
    /// </summary>
    public class GetProductListDto
    {
        /// <summary>
        /// 总数
        /// </summary>
        public int total { get; set; }


        /// <summary>
        ///商品数据
        /// </summary>
        public List<Goods> data { get; set; }

    }

    /// <summary>
    /// 商品集合
    /// </summary>
    public class Goods
    {
        /// <summary>
        /// 供应商商品id
        /// </summary>
        public string goods_id { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string goods_name { get; set; }

        /// <summary>
        /// 有效期开始时间，毫秒
        /// </summary>
        public string validity_start { get; set; }

        /// <summary>
        /// 有效期结束时间，毫秒
        /// </summary>
        public string validity_end { get; set; }

        /// <summary>
        /// 上架时间。毫秒时间戳
        /// </summary>
        public string uppertime { get; set; }

        /// <summary>
        /// 下架时间，毫秒时间戳
        /// </summary>
        public string under_time { get; set; }

        /// <summary>
        /// sku 集合
        /// </summary>
        public List<SkuDto> goods_sku { get; set; }

        /// <summary>
        /// 适用门店信息
        /// </summary>
        public BusinessDto business { get; set; }
    }

}
