using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    /// <summary>
    /// 省市区 仓储
    /// </summary>
    public class RegionRepo : MallSPBaseRepository_Mongo<Mc.Mall.Entity.Region, long>
    {

        #region 倒查【子集ID查询自己组以及所有父类组】


        /// <summary>
        /// 倒查【子集ID查询自己组以及所有父类组】
        /// </summary>
        /// <param name="id">id值</param>
        /// <returns></returns>
        public async Task<List<Region>> GetRegionBySubsetID(long id)
        {
            var regionList = new List<Region>();

            await getByID(id, regionList);

            return regionList;
        }

        private async Task getByID(long id,List<Region> list)
        {
            var entity = await base.GetAsync(id: id);
            if(entity!=null)
            {
                list.Add(entity);
            }
            if(entity!=null && entity.ParentID != 0)
            {
              await getByID(entity.ParentID,list);
            }
        }

        #endregion

        #region 通过父类ID查询数据
        /// <summary>
        /// 通过父类ID查询数据
        /// </summary>
        /// <param name="parentID">父类ID</param>
        /// <returns></returns>
        public async Task<List<Region>> GetRegionListByParentID(long parentID)
        {
            var filter = Filter.Eq(nameof(Region.ParentID), parentID) & Filter.Eq(nameof(Region.Status),1) ;
            return await base.GetListAsync(filter: filter);
        }

        #endregion

        public async Task<List<Region>> SearchRegion(string key, int depth, List<long> parentIds = null)
        {
            var filter = Filter.Where(x => x.Depth == depth && x.Name.Contains(key));
            if (parentIds != null && parentIds.Count > 0)
            {
                filter &= Filter.Where(x => parentIds.Contains(x.ParentID));
            }
            return await base.GetListAsync(filter);

        }

        #region 倒查【子集名称查询自己组以及所有父类组】


        /// <summary>
        /// 倒查【子集名称查询自己组以及所有父类组】
        /// </summary>
        /// <param name="id">id值</param>
        /// <returns></returns>
        public async Task<List<Region>> GetRegionByName(string name,int depth)
        {
            var regionList = new List<Region>();

            var entityList = await base.GetListAsync(t => t.Name == name && t.Depth == depth && t.Status == 1);
            if (entityList==null||entityList.Count==0)
            {
                return regionList;
            }

            regionList.AddRange(entityList);
            foreach (var item in entityList)
            {
                if (item.ParentID == 0)
                {
                    continue;
                }

                await getByID(item.ParentID, regionList);
            }
            
            return regionList;
        }

        #endregion
    }
}
