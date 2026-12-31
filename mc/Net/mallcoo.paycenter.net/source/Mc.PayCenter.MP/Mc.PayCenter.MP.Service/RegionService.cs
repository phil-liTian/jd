using Mc.Mall.GeneralEntity;
using Mc.PayCenter.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.PayCenter.Service
{
    public class RegionService
    {
        /// <summary>
        /// 联系人仓储
        /// </summary>
        private RegionRepository contactRep = new RegionRepository();

        /// <summary>
        /// 微信支付地区仓储
        /// </summary>
        private RegionWxPayRepository regionWxPayRep = new RegionWxPayRepository();

        /// <summary>
        /// 查看区相关地理位置信息
        /// </summary>
        /// <returns></returns>
        public async Task<List<Region>> GetRegions(int regionId)
        {
            if (regionId > 0)
            {
                return await contactRep.GetRegions(regionId);
            }
            else
            {
                return await contactRep.GetChildRegion(0);
            }
        }

        /// <summary>
        /// 查询子区域列表
        /// </summary>
        /// <param name="regionId"></param>
        /// <returns></returns>
        public async Task<List<Region>> GetChildRegion(int regionId)
        {
            return await contactRep.GetChildRegion(regionId);
        }


        /// <summary>
        /// 查看区相关地理位置信息
        /// </summary>
        /// <returns></returns>
        public async Task<List<RegionWxPay>> GetWxPayRegions(int regionId)
        {
            if (regionId > 0)
            {
                return await regionWxPayRep.GetRegions(regionId);
            }
            else
            {
                return await regionWxPayRep.GetChildRegion(0);
            }
        }

        /// <summary>
        /// 查询子区域列表
        /// </summary>
        /// <param name="regionId"></param>
        /// <returns></returns>
        public async Task<List<RegionWxPay>> GetWxPayChildRegion(int regionId)
        {
            var childRegion = await regionWxPayRep.GetChildRegion(regionId);
            if (regionId > 0 && (childRegion == null || childRegion.Count <= 0))
            {
                var region= await regionWxPayRep.GetRegionById(regionId);
                return new List<RegionWxPay>() { region };
            }
            return childRegion;
        }
    }
}
