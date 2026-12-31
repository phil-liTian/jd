using MongoDB.Driver;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 商场数据字典类型
    /// </summary>
    public class MallDataDictRepository : ShoppingMallBaseRepository_Mongo<MallDataDict, long>
    {

        /// <summary>
        /// 获取分页数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Tuple<long, List<MallDataDict>> GetList(long mallID, MallDataDictType type,int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(x => x.MallID == mallID&& type==x.DictType && x.Status != Mallcoo.Lib.Enum.Status.Deleted);
            var project = Projection.Exclude(x => x.Updator).Exclude(t => t.UpdateTime).Exclude(t => t.UpdatorID);
            var sort = Sort.Descending(t => t.ID);
            var count = this.Count(filter);
            var list = this.GetList(filter: filter, projection: project, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<MallDataDict>>(count, list);
        }

        /// <summary>
        /// 获取下拉选择数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public List<MallDataDict> GetSelectData(long mallID, MallDataDictType type) {
            var filter = Filter.Where(x => x.MallID == mallID && type == x.DictType && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var project = Projection.Include(x => x.Content).Include(t => t.ID);
            var sort = Sort.Descending(t => t.ID);
            return this.GetList(filter: filter, projection: project, sort: sort);
        }

    }
}
