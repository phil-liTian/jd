using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request
{
    /// <summary>
    /// 验券
    /// </summary>
    public class VerifyCodeRequest
    {
        /// <summary>
        /// 验券标识，从验券准备接口获取的，用于幂等。
        /// </summary>
        [JsonProperty("verify_token")]
        public string VerifyToken { get; set; }

        /// <summary>
        /// 交易系统单号，从验券准备接口获取。
        /// </summary>
        [JsonProperty("order_id")]
        public string OrderId { get; set; }

        /// <summary>
        /// 验券准备接口返回的加密券码，传入几份表示核销几份
        /// </summary>
        [JsonProperty("certificates")]
        public List<certificateM> Certificates { get; set; }


        /// <summary>
        /// 核销的商铺 POI 信息，最多 1024 个字节。 
        /// 注意： 商品库商品下单的订单必填。 
        /// 此字段为 json string，按下面结构填入所需字段后序列化成 string。
        /// </summary>
        [JsonProperty("poi_info")]
        public string PoiInfo { get; set; }

    }

    /// <summary>
    /// poi info 序列化实体
    /// </summary>
    public class PoiInfoM {

        /// <summary>
        /// 核销店铺名称，参考商铺同步接口中的店铺名称（name）字段。
        /// 团购类商品库商品下单的订单必填。
        /// </summary>
        [JsonProperty("shop_name")]
        public string ShopName { get; set; }

        /// <summary>
        /// 核销门店的外部店铺 id，参考商铺同步接口中的接入方店铺 id（supplier_ext_id）字段
        /// 团购类商品库商品下单的订单必填。
        /// </summary>
        [JsonProperty("ext_valid_shop_id")]
        public string ExtValidShopId { get; set; }

        /// <summary>
        /// 核销门店对应的抖音 poi_id，参考商铺同步接口中的抖音 poi_id 字段
        /// 团购类商品库商品下单的订单必填。
        /// </summary>
        [JsonProperty("valid_poi_id_str")]
        public string ValidPoiIdStr { get; set; }


    }

    public class certificateM {
        /// <summary>
        /// 加密券码。在验券接口传入
        /// </summary>
        [JsonProperty("encrypted_code")]
        public string EncryptedCode { get; set; }

        /// <summary>
        /// 券 id，在验券接口传入
        /// </summary>
        [JsonProperty("certificate_id")]
        public string CertificateId { get; set; }
    }
}
