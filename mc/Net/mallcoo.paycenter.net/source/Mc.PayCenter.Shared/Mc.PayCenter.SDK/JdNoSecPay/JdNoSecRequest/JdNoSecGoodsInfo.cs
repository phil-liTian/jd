using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    public class JdNoSecGoodsInfo
    {
       /// <summary>
        /// 商品名称
        /// </summary>
        [HttpParam("name")]
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>
        /// 商品单价
        /// </summary>
        [HttpParam("price")]
        [JsonProperty("price")]
        public long Price { get; set; }
        /// <summary>
        /// 商品数量
        /// </summary>
        [HttpParam("num")]
        [JsonProperty("num")]
        public long Num { get; set; }
        ///// <summary>
        ///// 店铺 ID
        ///// </summary>
        //[HttpParam("shopId")]
        //[JsonProperty("shopId")]
        //public string ShopId { get; set; }
        ///// <summary>
        ///// 店铺名称
        ///// </summary>
        //[HttpParam("shopName")]
        //[JsonProperty("shopName")]
        //public string ShopName { get; set; }
        ///// <summary>
        ///// 扩展字段
        ///// </summary>
        //[HttpParam("extMap")]
        //[JsonProperty("extMap")]
        //public string ExtMap { get; set; }




    }
}
