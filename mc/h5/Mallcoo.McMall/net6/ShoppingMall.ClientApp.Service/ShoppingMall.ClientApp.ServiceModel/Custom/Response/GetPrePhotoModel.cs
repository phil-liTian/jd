using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 根据 酒标以及酒标背景Id 获取 合成图
    /// </summary>
    public class GetPrePhotoModel
    {

        /// <summary>
        ///合成图片地址
        /// </summary>
        public string Url { get; set; }
    }
}
