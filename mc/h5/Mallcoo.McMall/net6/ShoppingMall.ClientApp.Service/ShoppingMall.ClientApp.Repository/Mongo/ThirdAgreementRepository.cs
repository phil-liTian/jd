using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 第三方协议
    /// </summary>
    public class ThirdAgreementRepository: ShoppingMallBaseRepository_Mongo<ThirdAgreement, long>
    {
        public ThirdAgreement GetInfoByType(ThirdApiType type)
        {
            var filter = Filter.Where(o => o.Type == type);
            var project = Projection.Include(x => x.Content);
            return base.Get(filter,project);
        }
    }
}
