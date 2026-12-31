using Mallcoo.Lib.Enum;
using ShoppingMall.ClientApp.ServiceModel.Custom.Order;
using ShoppingMall.Enum;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.BatchCustom
{
    /// <summary>
    /// 批量定制单配置Model
    /// </summary>
    public class BatchCustomConfigModel
    {
        /// <summary>
        /// 企业微信图片
        /// </summary>
        public string WeCom { get; set; }

        /// <summary>
        /// 批量下单门槛，单位：元，如6000元
        /// </summary>
        public decimal MinAmount { get; set; }
    }
}
