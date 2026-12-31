using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    ///京东聚合支付查询商铺信息返回结果集
    /// </summary>
    public class JdAQueryShopInfoResult
    {
        /// <summary>
        ///商铺信息集合
        /// </summary>
        [JsonProperty("shopList")]
        public List<JdAQueryShopInfoModel> ShopList { get; set; }
    }


    /// <summary>
    /// 京东聚合支付查询商铺信息返回实体
    /// </summary>
    public class JdAQueryShopInfoModel
    {
        /// <summary>
        /// 店铺编号
        /// </summary>
        [JsonProperty("shopNum")]
        public string ShopNum { get; set; }
        /// <summary>
        /// 店铺名称
        /// </summary>
        [JsonProperty("shopName")]
        public string ShopName { get; set; }
        /// <summary>
        /// 店铺地址
        /// </summary>
        [JsonProperty("address")]
        public string Address { get; set; }
        /// <summary>
        /// 店铺联系人手机号
        /// </summary>
        [JsonProperty("mobilePhone")]
        public string MobilePhone { get; set; }
        /// <summary>
        /// 经营类型
        /// </summary>
        [JsonProperty("microBizType")]
        public string MicroBizType { get; set; }
    }
}
