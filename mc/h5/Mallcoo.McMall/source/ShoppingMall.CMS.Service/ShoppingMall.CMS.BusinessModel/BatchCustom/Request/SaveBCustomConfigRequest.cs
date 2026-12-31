using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.BatchCustom.Request
{
    /// <summary>
    /// 批量定制单配置
    /// </summary>
    public class SaveBCustomConfigRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 批量下单门槛，单位：元，如6000元
        /// </summary>
        public decimal MinAmount { get; set; }

        /// <summary>
        ///  企业微信
        /// </summary>
        public string WeCom { get; set; }
    }
}
