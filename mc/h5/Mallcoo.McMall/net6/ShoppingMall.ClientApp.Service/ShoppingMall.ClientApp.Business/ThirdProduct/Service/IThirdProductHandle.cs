using ShoppingMall.ClientApp.Business.ThirdProduct.Model;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.ThirdProduct.Service
{
    /// <summary>
    /// 第三方商品
    /// </summary>
    public interface IThirdProductHandle
    {

        /// <summary>
        /// 获取接口类型
        /// </summary>
        /// <returns></returns>
        ProductSource3TP GetType();

        /// <summary>
        /// 校验商品库存
        /// </summary>
        /// <param name="skuModel"></param>
        /// <param name="userAddress"></param>
        /// <returns></returns>
        Result<List<CheckProductStockModel>> CheckSkuStock(List<CheckProductStockModel> skuModel, UserAddress userAddress);
    }
}
