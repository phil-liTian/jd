using Mc.Mall.Enum;
using Mc.MPUserIdentity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Repository
{
    public class MallRepo : BaseRepo_SP_Mall_Mongo<Mc.Mall.GeneralEntity.Mall, long>
    {
        #region 读取
        /// <summary>
        /// 读取商场
        /// </summary>
        /// <param name="city"></param>
        /// <param name="name"></param>
        /// <param name="pageindex"></param>
        /// <param name="pagesize"></param>
        /// <returns></returns>
        public List<Mc.Mall.GeneralEntity.Mall> GetList(string city, string name, int pageIndex = 1, int pageSize = 10)
        {
            //var queryableList = base.QueryableCollection();
            //if (!string.IsNullOrEmpty(city))
            //{
            //    queryableList = queryableList.Where(x => x.City.StartsWith(city));
            //}
            //if (!string.IsNullOrEmpty(name))
            //{
            //    string lowerName=name.ToLower();
            //    queryableList = queryableList.Where(x => x.Name.ToLower().Contains(lowerName) || x.ENName.ToLower().Contains(lowerName) || x.PinYin.ToLower().Contains(lowerName));
            //}

            //queryableList = queryableList.Where(x => x.Status == Status.Normal);

            ////设定排序
            //IOrderedQueryable<Mc.MPUserIdentity.Entity.Mall> query = queryableList.OrderBy(x => x.PinYin);
            ////检索分页数据
            //long count = 0;
            //var list = GetPageList(out count, query, true, pageindex, pagesize);
            //return list;
            var filter = Filter.Where(x => x.Status == Status.Normal);
            if (!string.IsNullOrEmpty(city))
            {
                filter = filter & Filter.Where(x => x.City.StartsWith(city));
            }
            if (!string.IsNullOrEmpty(name))
            {
                string lowerName = name.ToLower();
                filter = filter & Filter.Where(x => x.Name.ToLower().Contains(lowerName) || x.ENName.ToLower().Contains(lowerName) || x.PinYin.ToLower().Contains(lowerName));
            }

            var sort = Sort.Ascending(x => x.PinYin);

            return GetList(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize).ToList();

        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Mc.MPUserIdentity.Entity.Mall GetByID(long id)
        {
            try
            {
                return base.Get(id);
            }
            catch (Exception ex)
            {
                return new Entity.Mall();
            }
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public List<Mc.MPUserIdentity.Entity.Mall> GetListByIDList(List<long> idList)
        {
            //var queryableList = base.QueryableCollection();
            //queryableList = queryableList.Where(x => idList.Contains(x.ID));
            //queryableList = queryableList.Where(x => x.Status == Status.Normal);
            ////设定排序
            //IOrderedQueryable<Mc.MPUserIdentity.Entity.Mall> query = queryableList.OrderBy(x => x.ID);
            //long count = 0;
            //var list = GetPageList(out count, query, false);
            //return list;

            var filter = Filter.Where(x => idList.Contains(x.ID) && x.Status == Status.Normal);
            var sort = Sort.Ascending(x => x.ID);
            return GetList(filter, sort: sort).ToList();
        }

        #endregion 
    }
}
