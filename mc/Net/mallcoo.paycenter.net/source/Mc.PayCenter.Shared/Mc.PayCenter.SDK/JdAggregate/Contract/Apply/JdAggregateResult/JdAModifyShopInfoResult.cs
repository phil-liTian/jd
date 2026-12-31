using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 修改店铺信息返回结果集
    /// </summary>
    public class JdAModifyShopInfoResult
    {
        /// <summary>
        /// 店铺编号
        /// </summary>
        [JsonProperty("shopNum")]
        public string ShopNum { get; set; }
    }
}
