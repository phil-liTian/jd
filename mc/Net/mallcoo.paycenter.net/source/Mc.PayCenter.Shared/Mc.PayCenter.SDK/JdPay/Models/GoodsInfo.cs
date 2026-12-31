using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdPay.Models
{
    public class GoodsInfo
    {
        /// <summary>
        /// 商品编号
        /// </summary>
        [HttpParam("id")]
        [JsonProperty("id")]
        public string Id { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        [HttpParam("name")]
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// 商品类型
        /// </summary>
        [HttpParam("type")]
        [JsonProperty("type")]
        public string Type { get; set; }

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
        
    }
}
