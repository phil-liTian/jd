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
    /// 运费模板
    /// </summary>
    public class DeliverTemplateRepository : ShoppingMallBaseRepository_Mongo<DeliverTemplate, long>
    {
        /// <summary>
        /// 根据主键集合获取对应的运费模板集合
        /// </summary>
        /// <param name="ids">主键集合</param>
        /// <returns></returns>
        public List<DeliverTemplate> GetListByIDs(IEnumerable<long> ids)
        {
            return base.GetList(x => ids.Contains(x.ID) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }
    }
}
