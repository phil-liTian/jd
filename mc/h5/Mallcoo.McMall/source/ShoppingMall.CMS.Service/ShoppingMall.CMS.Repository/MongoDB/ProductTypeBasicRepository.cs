using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    public class ProductTypeBasicRepository : ShoppingMallBaseRepository_Mongo<ProductTypeBasic, long>
    {
        public List<ProductTypeBasic> GetRoots()
        {
            return this.GetList(r => r.ParentID == 0).ToList();
        }
    }
}
