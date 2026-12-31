using Mc.Mall.GeneralEntity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 
    /// </summary>
    [DependencyIoc(typeof(RegionRepository))]
    public class RegionRepository : SPMallBaseRepository_MongoAsync<Region, int>
    {
        /// <summary>
        /// 查看区相关地理位置信息
        /// </summary>
        /// <returns></returns>
        public async Task<List<Region>> GetRegions(int regionId)
        {
            var region1 = await this.GetAsync(x=>x.ID== regionId&&x.Status==1);
            var region2 = new Region() { ID = 1 };
            var region3 = new Region() { ID = 1 };
            if (region1 != null)
            {
                region2 = await this.GetAsync(x=>x.ID== region1.ParentID&&x.Status==1);
                if (region2 != null)
                {
                    region3 = await this.GetAsync(x=>x.ID== region2.ParentID&&x.Status==1);
                }
            }
            else
            {
                region1 = new Region() { ID = 1 };
            }
            return new List<Region>() { region3, region2, region1, };
        }

        /// <summary>
        /// 查询子区域列表
        /// </summary>
        /// <param name="regionId"></param>
        /// <returns></returns>
        public async Task<List<Region>> GetChildRegion(int regionId)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(Region.ParentID), regionId),
                Filter.Eq(nameof(Region.Status), 1));
            return await this.GetListAsync(filter);
        }
    }
}
