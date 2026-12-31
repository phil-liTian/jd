using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 标准版
    /// </summary>
    public class SPRegionRepo: MallSPBaseRepository_Mongo<Region, long>
    {
        /// <summary>
        /// 获取所有数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<Region>> GetAll()
        {
            return await base.GetListAsync(x => x.Status == 1);
        }


        /// <summary>
        /// 获取城市
        /// </summary>
        /// <returns></returns>
        public async Task<List<Region>> GetRegionList()
        {
            return await base.GetListAsync(x => x.Depth == 2 && x.Status==1, sortExp: x => x.Name, sortType: MongoDB.Repository.SortType.Ascending);
        }

        /// <summary>
        /// 获得省市区
        /// </summary>
        /// <param name="depTh">级|省=1，市=2，区=3</param>
        /// <returns></returns>
        public async Task<List<Region>> GetProvincialCity(int depTh)
        {
            return await base.GetListAsync(x => x.Depth == depTh && x.Status==1, sortExp: x => x.Name, sortType: MongoDB.Repository.SortType.Ascending);
        }

        /// <summary>
        /// 根据父类ID查询
        /// </summary>
        /// <param name="parentID">父类ID</param>
        /// <param name="status">状态</param>
        /// <returns></returns>
        public async Task<List<Region>> GetRegionByParentID(long parentID,int status=1)
        {
            var filter = Filter.Eq(nameof(Region.ParentID), parentID) & Filter.Eq(nameof(Region.Status), status);
            return await base.GetListAsync(filter: filter);
        }



        #region 根据ID查询
        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Region> GetByID(long id)
        {
            var filter = Filter.Eq(nameof(Region.ID), id);
            return await base.GetAsync(filter: filter);
        }

        #endregion

        #region 兼容老数据 直接存名称数据
        /// <summary>
        /// 兼容老数据  通过名称查询
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<Region> GetByName(string name)
        {
            var filter = Filter.Eq(nameof(Region.Name), name);
            return await base.GetAsync(filter: filter);
        }

        #endregion


        #region 查询列表数据
        /// <summary>
        /// 查询列表数据
        /// </summary>
        /// <param name="province">省份</param>
        /// <param name="city">城市</param>
        /// <param name="keyword">模糊数据</param>
        /// <param name="status">状态</param>
        /// <param name="depth">层级</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<Region>,long>> GetList(long? province, long? city, string keyword,int status, int? depth, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Eq(nameof(Region.Status), status);
            if(province.HasValue && province.Value>0)
            {
                if(city.HasValue && city.Value>0)
                {
                    filter = filter & Filter.Or(Filter.Eq(nameof(Region.ID), city.Value), Filter.Eq(nameof(Region.ParentID), city.Value));
                }
                else
                {
                    var regionList = await GetRegionByParentID(parentID: province.Value, status: status);
                    if(regionList!=null && regionList.Count>0)
                    {
                        var idList = regionList.Select(o => o.ID).ToList();
                        filter = filter & Filter.Where(x => idList.Contains(x.ParentID) || idList.Contains(x.ID));
                    }
                    else
                    {
                        // 找不到则说明此条件下 没有数据 
                        filter = filter & Filter.Where(x=>x.ID<0);
                    }
                }
            }

            if(depth.HasValue && depth.Value>0)
            {
                filter = filter & Filter.Eq(nameof(Region.Depth),depth.Value);
            }

            if(!string.IsNullOrEmpty(keyword))
            {
                long tryId = 0;
                if (long.TryParse(keyword, out tryId))
                {
                    filter = filter & Filter.Or(Filter.Where(x => x.Name.Contains(keyword)), Filter.Eq(nameof(Region.ID), tryId));
                }
                else
                {
                    filter = filter & Filter.Where(x => x.Name.Contains(keyword));
                }
            }

            var sort = Sort.Ascending(nameof(Region.Depth)).Ascending(nameof(Region.ID));

            var skip = (pageIndex - 1) * pageSize;           

            var count = await base.CountAsync(filter: filter);

            var list = await base.GetListAsync(filter: filter, sort: sort, limit: pageSize, skip: skip);

            return new Tuple<List<Region>, long>(list, count);
        }

        #endregion


        #region 修改
        /// <summary>
        /// 修改是否已开发状态【仅限Depth=2】
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="hasDeeloped">开发状态</param>
        /// <returns></returns>
        public async Task<Region> Modify_Region_Develop(long id,bool hasDeeloped)
        {
            var filter = Filter.Eq(nameof(Region.ID),id);
            var update = Update.Set(nameof(Region.HasDeveloped), hasDeeloped);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 修改城市等级
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cityLevel"></param>
        /// <returns></returns>
        public async Task<Region> Modify_Region_CityLevel(long id, int cityLevel)
        {
            var filter = Filter.Eq(nameof(Region.ID), id);
            var update = Update.Set(nameof(Region.CityLevel), cityLevel);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 更改状态
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="status">状态【-1:删除、0:冻结；1:正常;】</param>
        /// <returns></returns>
        public async Task<Region> Modify_Region_Status(long id,int status)
        {
            var filter = Filter.Eq(nameof(Region.ID), id);
            var update = Update.Set(nameof(Region.Status),status);

            return await base.FindOneAndUpdateAsync(filter: filter, update: update);

        }

        /// <summary>
        /// 修改数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<Region> Modify_Region(Region entity)
        {
            var filter = Filter.Eq(nameof(Region.ID),entity.ID);
            var update = Update.Set(nameof(Region.IsHot), entity.IsHot)
                               .Set(nameof(Region.Name), entity.Name)
                               .Set(nameof(Region.ParentID), entity.ParentID)
                               .Set(nameof(Region.ZipCode), entity.ZipCode);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 刷数据使用

        public async Task Modify_All_Status_Verson()
        {
            var filter = Filter.Gt(nameof(Region.ID), 0);
            var update = Update.Set(nameof(Region.Status), 1).Set(nameof(Region.Verson), 1);
            await base.UpdateManyAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 删除数据【状态更新】
        /// </summary>
        /// <param name="idList"></param>
        /// <param name="verson"></param>
        /// <returns></returns>
        public async Task Modify_Status_ByIDList(List<long> idList,int verson)
        {
            var filter = Filter.In(nameof(Region.ID), idList);
            var update = Update.Set(nameof(Region.Status), -1).Set(nameof(Region.Verson), verson);
            await base.UpdateManyAsync(filter: filter, update: update);
        }

        public async Task Modify_RegionVersion_ByID(long id,string name,int status,int verson)
        {
            var filter = Filter.Eq(nameof(Region.ID), id);
            var update = Update.Set(nameof(Region.Name), name)
                               .Set(nameof(Region.Status), status)
                               .Set(nameof(Region.Verson), verson);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

    }
}
