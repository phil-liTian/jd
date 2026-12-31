using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.LaXin;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 员工开单作业 参与用户
    /// </summary>
    public class StaffLaXinActItemRepository : ShoppingMallCustomBaseRep_Mongo<StaffLaXinActItem, long>
    {
        public List<StaffLaXinActItem> GetListByIds(long mallID, IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ActID) && x.MallID == mallID);
            var sort = Sort.Ascending(x => x.CreateTime);

            return GetList(filter, sort: sort);
        }
    }
}
