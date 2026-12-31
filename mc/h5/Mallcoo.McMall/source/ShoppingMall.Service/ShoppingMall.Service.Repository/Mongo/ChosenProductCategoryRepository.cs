using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository
{
    public class ChosenProductCategoryRepository : ShoppingMallBaseRepository_Mongo<ProductChosenCategory, long>
    {
    }
}
