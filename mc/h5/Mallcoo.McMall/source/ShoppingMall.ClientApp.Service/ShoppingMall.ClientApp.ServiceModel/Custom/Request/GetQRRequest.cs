using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取私定二维码商品相关信息
    /// </summary>
    public class GetQRRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 私定码唯一标识
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 用户微信openID
        /// </summary>
        public string OpenID { get; set; }
    }
}
