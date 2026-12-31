using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.ThirdProductSync
{
    /// <summary>
    /// 第三方商品导入
    /// </summary>
    public interface IThirdProductService
    {
        /// <summary>
        /// 商品导入
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        Result Import3tpProducts(Import3tpProductRequest request, OperatorUser user);
    }
}
