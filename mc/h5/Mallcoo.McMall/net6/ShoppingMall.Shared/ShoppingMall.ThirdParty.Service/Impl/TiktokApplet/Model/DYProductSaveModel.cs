using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model
{
    /// <summary>
    /// 抖音商品保存
    /// </summary>
    public class DYProductSaveModel : TiktokAppletBaseModel
    {
        /// <summary>
        /// 创建/更新商品成功后产生
        /// </summary>
        [JsonProperty("product_id")]
        public string ProductId { get; set; }
    }
}
