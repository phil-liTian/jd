using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    public class StandardTemplateUseRepository : ShoppingMallBaseRepository_Mongo<StandardTemplateUse, long>
    {
        /// <summary>
        /// 获取商场或商户下面的所有配置的可用模板
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public List<StandardTemplateUse> GetTemplateUseList(long mallId, long? sid = 0)
        {
            if (sid.HasValue && sid.Value > 0)
            {
                return base.GetList(x => x.MallID == mallId && x.ShopID == sid);
            }
            else
            {
                return base.GetList(x => x.MallID == mallId && (!sid.HasValue || sid.Value <= 0));
            }
        }
    }
}
