using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP
{
    /// <summary>
    /// jdvop 常量
    /// </summary>
    public static class JDVOPConstant
    {
        /// <summary>
        /// 授权认证回调url
        /// </summary>
        public const string AUTHORIZE_FOR_VOP_REDIRECT_URL = "https://openapi-t.mallcoo.cn";

        /// <summary>
        /// 授权认证url
        /// </summary>
        public const string AUTHORIZE_URL = "https://open-oauth.jd.com/oauth2/";

        /// <summary>
        /// 图片路径基础url
        /// </summary>
        public const string IMAGE_BASE_URL = "https://img13.360buyimg.com/";


        /// <summary>
        /// n4(100*100px) 为图片大小
        /// </summary>
        public const string IMAGE_BASE_URL_N4 = "n4";

        /// <summary>
        /// 商品图片(640*640px)
        /// </summary>
        public const string IMAGE_BASE_URL_PRODUCT_IMAGE = "s640x640_";
    }
}
