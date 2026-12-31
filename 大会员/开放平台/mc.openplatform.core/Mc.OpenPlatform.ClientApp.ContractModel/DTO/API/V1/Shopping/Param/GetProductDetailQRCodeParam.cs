using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shopping.Param
{
    /// <summary>
    /// 获取商品详情页 微信小程序太阳码接口入参
    /// </summary>
    public class GetProductDetailQRCodeParam
    {
        /// <summary>
        /// 微信小程序appId
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品规格属性值ID
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 大屏渠道码
        /// </summary>
        public string ChannelCode { get; set; }
    }
}
