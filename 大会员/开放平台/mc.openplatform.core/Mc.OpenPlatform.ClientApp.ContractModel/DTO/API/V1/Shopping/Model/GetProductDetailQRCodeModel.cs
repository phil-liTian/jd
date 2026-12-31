using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shopping.Model
{
    /// <summary>
    /// 获取商品详情 微信小程序 太阳码 接口出参
    /// </summary>
    public class GetProductDetailQRCodeModel
    {
        /// <summary>
        /// 图片地址 base64格式
        /// </summary>
        public string ImgUrl { get; set; }
    }
}
