using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Repository
{
    public class ShopRepo: BaseRepo_SP_Mall_Mongo<Shop, long>
    {
        public List<Shop> GetList(long? mallId, string name, string city, int limit=10)
        {
            //var queryableList = base.QueryableCollection();
            //if (!string.IsNullOrEmpty(city))
            //{
            //    queryableList = queryableList.Where(x => x.City.StartsWith(city));
            //}
            //if (mallId.HasValue && mallId.Value > 0)
            //{
            //    queryableList = queryableList.Where(x => x.MallID == mallId.Value);
            //}
            //if (!string.IsNullOrEmpty(name))
            //{
            //    //string lowerName=name.ToLower();
            //    //queryableList = queryableList.Where(x => x.Name.Contains(name) || x.PinYin.Contains(name) || x.ENName.Contains(name));
            //    string lowerName = name.ToLower();
            //    queryableList = queryableList.Where(x => x.Name.ToLower().Contains(lowerName) || x.ENName.ToLower().Contains(lowerName) || x.PinYin.ToLower().Contains(lowerName));
            //}

            //queryableList = queryableList.Where(x => x.Status == Status.Normal);

            ////设定排序
            //IOrderedQueryable<Shop> query = queryableList.OrderBy(x => x.Name);
            ////检索分页数据
            //long count = 0;
            //try
            //{
            //    var list = GetPageList(out count, query, true, 1, limit);
            //    return list;
            //}
            //catch (Exception ex)
            //{ 
            //}
            //return new List<Shop>();


            var filter = Filter.Empty;
            if (!string.IsNullOrEmpty(city))
            {
                filter = filter & Filter.Where(x => x.City.StartsWith(city));
            }
            if (mallId.HasValue && mallId.Value > 0)
            {
                filter = filter & Filter.Where(x => x.MallID == mallId.Value);
            }
            if (!string.IsNullOrEmpty(name))
            {
                //string lowerName=name.ToLower();
                //queryableList = queryableList.Where(x => x.Name.Contains(name) || x.PinYin.Contains(name) || x.ENName.Contains(name));
                string lowerName = name.ToLower();
                filter = filter & Filter.Where(x => x.Name.ToLower().Contains(lowerName) || x.ENName.ToLower().Contains(lowerName) || x.PinYin.ToLower().Contains(lowerName));
            }

            //设定排序
            var sort = Sort.Ascending(x => x.Name);
            //检索分页数据
            long count = 0;

            var list = GetPageList(out count, filter, true, 1, limit);
            return list;

        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Shop GetByID(long id)
        {
            return base.Get(id);
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public List<Shop> GetListByIDList(List<long> idList)
        {
            var filter = Filter.Where(x => idList.Contains(x.ID) && x.Status == Status.Normal);

            long count = 0;
            var list = GetPageList(out count, filter, false, sort: Sort.Descending(x => x.ID));
            return list;

            //var queryableList = base.QueryableCollection();
            //queryableList = queryableList.Where(x => idList.Contains(x.ID));
            //queryableList = queryableList.Where(x => x.Status == Status.Normal);
            ////设定排序
            //IOrderedQueryable<Shop> query = queryableList.OrderBy(x => x.ID);
            //long count = 0;
            //var list = GetPageList(out count, query, false);
            //return list;
        }

    }
}
