using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.OpenService.Repository
{
    /// <summary>
    /// 物流公司仓储
    /// </summary>
    public class ExpressCompanyRepository : ShoppingMallBaseRepository_Mongo<ExpressCompany, long>
    {
    }
}
