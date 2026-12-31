using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.Repository;
using MongoDB.Driver;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 城市区域
    /// </summary>
    public class RegionRepository : ShoppingMallBaseRepository_Mongo<Region, int>
    {
        private List<int> _pCodes = new List<int> { 710000, 810000, 820000, 990000 };

        /// <summary>
        /// 获取区域列表
        /// </summary>
        /// <param name="parentId"></param>
        /// <param name="type">0 全部 1 过滤港澳台以及海外</param>
        /// <returns></returns>
        public IEnumerable<ShoppingMall.Entity.Region> GetList(int parentId, int type=0)
        {
            if (parentId == 0 && type == 1)
            {
                return this.GetList(x => x.ParentID == parentId && !_pCodes.Contains(x.ID));
            }
            return this.GetList(x => x.ParentID == parentId);
        }

        /// <summary>
        /// 获取区域列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public IEnumerable<ShoppingMall.Entity.Region> GetListByIds(IEnumerable<int> ids)
        {
            return this.GetList(x => ids.Contains(x.ID));
        }




        /// <summary>
        /// 获取知道depth之上的数据 不包括海外
        /// </summary>
        /// <param name="depth"></param>
        /// <returns></returns>
        public List<ShoppingMall.Entity.Region> GetRegions(int depth, int[] SepcCity = null)
        {
            var filter = Filter.Where(x => x.Depth <= depth && x.ID != 990000);
            if (SepcCity != null && SepcCity.Length > 0)
            {
                filter = Filter.Or(filter, Filter.Where(x => x.Depth == 3 && SepcCity.Contains(x.ParentID)));
            }
            var project = Projection.Exclude(x => x.JDRegionID).Exclude(x => x.ZipCode).Exclude(x => x.CreateTime).Exclude(x => x.ProvinceLevel);
            return base.GetList(filter: filter, projection: project);

        }

        /// <summary>
        /// 搜索
        /// </summary>
        /// <param name="depth"></param>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public List<ShoppingMall.Entity.Region> Search(int depth, string keyword)
        {
            var filter = Filter.Where(x => x.Depth <= depth && x.ID != 990000);
            filter = Filter.And(filter, Filter.Where(x => x.Name.Contains(keyword)));
            var project = Projection.Exclude(x => x.JDRegionID).Exclude(x => x.ZipCode).Exclude(x => x.CreateTime).Exclude(x => x.ProvinceLevel);
            var sort = Sort.Descending(x => x.Depth);
            return base.GetList(filter: filter, projection: project, sort: sort, limit: 20);
        }

        /// <summary>
        /// 获取指定depth 
        /// </summary>
        /// <param name="depth"></param>
        /// <returns></returns>
        public List<ShoppingMall.Entity.Region> GetListByDepth(int depth)
        {

            var filter = Filter.Where(x => x.Depth <= depth && x.ID != 990000);
            var project = Projection.Exclude(x => x.JDRegionID).Exclude(x => x.ZipCode).Exclude(x => x.CreateTime).Exclude(x => x.ProvinceLevel);
            return base.GetList(filter: filter, projection: project);
        }

    }
}
