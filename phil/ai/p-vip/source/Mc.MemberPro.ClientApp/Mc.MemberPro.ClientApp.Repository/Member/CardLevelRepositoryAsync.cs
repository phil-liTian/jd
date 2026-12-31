using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.MemberPro.ClientApp.Repository
{
    /// <summary>
    /// 付费会员卡等级
    /// </summary>
    public class CardLevelRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<CardLevel, long>
    {

        /// <summary>
        /// 付费会员价格规格 - 异步仓储
        /// </summary>
        private readonly PriceSpecRepositoryAsync priceSpecRepositoryAsync;

        public CardLevelRepositoryAsync(PriceSpecRepositoryAsync priceSpecRepositoryAsync)
        {
            this.priceSpecRepositoryAsync = priceSpecRepositoryAsync;
        }

        /// <summary>
        /// 根据ID获取对应卡级实体
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<CardLevel> GetByID(long id)
        {
            var filter = Filter.Where(x => x.ID == id);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 根据ID集合获取对应的实体集合
        /// </summary>
        /// <param name="ids">ID集合</param>
        /// <returns></returns>
        public async Task<List<CardLevel>> GetListByIDs(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 根据ID获取对应可用的卡级实体
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<CardLevel> GetByIDAndUsable(long id)
        {
            var filter = Filter.Where(A => A.ID == id && A.Status == 1 && !A.Del);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 获取指定商场所有正常可用的卡级信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<List<CardLevel>> GetUsableByMall(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status == (int)Status.Normal && !x.Del);
            return await GetListAsync(filter, sort: GetDefaultSort());
        }

        /// <summary>
        ///  获取卡等级信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="isRedeeming"></param>
        /// <param name="skuID"></param>
        /// <returns></returns>
        public async Task<List<CardLevel>> GetCardLevelList(long mallID, bool isRedeeming = false, long skuID = 0)
        {
            List<CardLevel> CardLevelList = new List<CardLevel>();

            //兑换码兑换时，仅返回对应卡级和价格规格信息
            if (isRedeeming && skuID > 0)
            {
                var priceSpec = await priceSpecRepositoryAsync.GetAsync(A => A.ID == skuID);
                CardLevelList = await base.GetListAsync(A => A.ID == priceSpec.CardLevelID);
            }
            else
            {
                CardLevelList = await base.GetListAsync(Filter.Where(A => (A.Status == 1 && A.Del == false && A.MallID == mallID)), sort: GetDefaultSort());
            }

            return CardLevelList;
        }

        /// <summary>
        /// 获取默认排序
        /// </summary>
        /// <returns></returns>
        private SortDefinition<CardLevel> GetDefaultSort()
        {
            return Sort.Descending(x => x.Weight).Descending(x => x.ID);
        }


        /// <summary>
        ///  获取默认卡等级信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<CardLevel> GetOneDefault(long mallID)
        {
            List<CardLevel> CardLevelList = new List<CardLevel>();

            CardLevelList = await base.GetListAsync(Filter.Where(A => (A.Status == 1 && A.Del == false && A.MallID == mallID)), sort: GetDefaultSort());

            return CardLevelList.FirstOrDefault();
        }
    }
}
