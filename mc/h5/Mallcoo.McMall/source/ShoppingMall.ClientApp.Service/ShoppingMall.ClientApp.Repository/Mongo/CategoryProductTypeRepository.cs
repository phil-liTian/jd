using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    public class CategoryProductTypeRepository : ShoppingMallBaseRepository_Mongo<ProductType, long>
    {
        #region 商品类型列表
        /// <summary>
        /// 获取商品类型列表
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public IEnumerable<ProductType> GetList(long mid)
        {
            return base.GetList(x => x.MallID == mid && x.IsParent == true);
        }
        #endregion
    }
}
