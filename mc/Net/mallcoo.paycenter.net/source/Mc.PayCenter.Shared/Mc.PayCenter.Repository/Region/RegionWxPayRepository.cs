using Mc.Mall.GeneralEntity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 微信支付地区仓储
    /// </summary>
    [DependencyIoc(typeof(RegionWxPayRepository))]
    public class RegionWxPayRepository : SPMallBaseRepository_MongoAsync<RegionWxPay, long>
    {
        /// <summary>
        /// 查看区相关地理位置信息
        /// </summary>
        /// <returns></returns>
        public async Task<List<RegionWxPay>> GetRegions(int regionId)
        {
            var region1 = await this.GetAsync(x => x.ID == regionId && x.Status == 1);//市
            var regionProvince = new RegionWxPay() { ID = 1 };
            var regionCity = new RegionWxPay() { ID = 1 };
            var regionCountry = new RegionWxPay() { ID = 1 };

            if (region1 != null)
            {
                var region2 = await this.GetAsync(x => x.ID == region1.ParentID && x.Status == 1);  //省
                if (region2 != null)
                {
                    if (region2.ParentID == 0)
                    {
                        regionProvince = region2;
                        regionCity = region1;
                        regionCountry = new RegionWxPay()
                        {
                            ParentID = regionCity.ID,
                            ID = regionCity.ID,
                            Name = regionCity.Name,
                            Depth = 3,
                            Status = regionCity.Status
                        };
                    }
                    else
                    {
                        var region3 = await this.GetAsync(x => x.ID == region2.ParentID && x.Status == 1);

                        if (region3 != null && region3.ParentID == 0)
                        {
                            regionProvince = region3;
                            regionCity = region2;
                            regionCountry = region1;
                        }
                    }
                }
            }
            else
            {
                region1 = new RegionWxPay() { ID = 1 };
            }
            return new List<RegionWxPay>() { regionProvince, regionCity, regionCountry, };
        }

        /// <summary>
        /// 查询子区域列表
        /// </summary>
        /// <param name="regionId"></param>
        /// <returns></returns>
        public async Task<List<RegionWxPay>> GetChildRegion(int regionId)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(RegionWxPay.ParentID), regionId),
                Filter.Eq(nameof(RegionWxPay.Status), 1));
            return await this.GetListAsync(filter);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="regionId"></param>
        /// <returns></returns>
        public async Task<RegionWxPay> GetRegionById(int regionId)
        {
            var region1 = await this.GetAsync(x => x.ID == regionId && x.Status == 1);
            return region1;
        }
    }
}
