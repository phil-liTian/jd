using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 首页--分类精选
    /// </summary>
    public class ChosenCustomerCategoryRepository : ShoppingMallBaseRepository_Mongo<CustomerCategoryChosen, long>
    {
        #region 获取首页--分类精选
        /// <summary>
        /// 首页--分类精选
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public IEnumerable<CustomerCategoryChosen> GetList(long mid)
        {
            IEnumerable<CustomerCategoryChosen> list = base.GetList(x => x.MallID == mid);
            return list;
        }
        #endregion
    }
}
