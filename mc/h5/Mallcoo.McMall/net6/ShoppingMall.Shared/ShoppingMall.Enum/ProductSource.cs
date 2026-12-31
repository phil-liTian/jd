using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 来源
    /// The source of the prodcut
    /// </summary>
    public enum ProductSource
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        None = 0,

        /// <summary>
        /// 自建|1 
        /// </summary>
        SelfCreated = 1,

        ///// <summary>
        ///// 公共商品库导入的商品|2
        ///// </summary>
        //ImportFromPCL = 2,

        ///// <summary>
        ///// 公共商品库商品模板
        ///// </summary>
        //PCLTemplate=3,

        /// <summary>
        /// 公共
        /// </summary>
        PublicProduct = 4,

        /// <summary>
        /// 集团公共
        /// </summary>
        GroupPublicProduct = 5,

        /// <summary>
        /// 第三方导入商品
        /// </summary>
        ThirdPartProduct=9,
    }

    public enum ExportType
    {
        /// <summary>
        /// 公共商品库层
        /// </summary>
        PCL=1,

        /// <summary>
        /// 商场层
        /// </summary>
        Mall=2,

        /// <summary>
        /// 商户层
        /// </summary>
        Shop=3,
    }
}
