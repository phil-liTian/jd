using Mc.Incentive.Repository.Mongo;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Incentive.Service.Repository.SP_Mall
{
    public class ShopRepositoryAsync
    {
        private _ShopRepositoryAsync _repository;
        public ShopRepositoryAsync()
        {
            _repository = new _ShopRepositoryAsync();
        }

        /// <summary>
        /// 根据ShopID获取其对应的ShopCode
        /// </summary>
        /// <param name="shopID"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<string> GetShopCodeByID(long mallID, long shopID)
        {
            var filter = _ShopRepositoryAsync.Filter.Where(x => x.MallID == mallID && x.ID == shopID);
            var projection = _ShopRepositoryAsync.Projection.Include(x => x.ShopCode);
            var shop = await _repository.GetAsync(filter: filter, projection: projection);
            if (shop == null)
            {
                return string.Empty;
            }
            return shop.ShopCode;
        }

        /// <summary>
        /// 根据ShopCode获取其对应的ShopID
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopCode"></param>
        /// <returns></returns>
        public async Task<long> GetIDByShopCode(long mallID, string shopCode)
        {
            var filter = _ShopRepositoryAsync.Filter.Where(x => x.MallID == mallID && x.ShopCode == shopCode);
            var projection = _ShopRepositoryAsync.Projection.Include(x => x.ID);
            var shop = await _repository.GetAsync(filter: filter, projection: projection);
            if (shop == null)
            {
                return default(long);
            }
            return shop.ID;
        }

        #region { 根据商户ID集合获取对应的商户业态类别集合 }

        /// <summary>
        /// 根据商户ID集合获取对应的商户业态类别集合
        /// </summary>
        /// <param name="shopIDs">商户ID集合</param>
        /// <returns></returns>
        public async Task<List<Shop>> GetCTypeListByIDs(IEnumerable<long> shopIDs)
        {
            var filter = _ShopRepositoryAsync.Filter.Where(x => shopIDs.Contains(x.ID) && x.Status != Mall.Enum.Status.Deleted);
            return await _repository.GetListAsync(filter: filter, projection: GetCTypeProjection());
        }

        /// <summary>
        /// 根据商户ID集合获取对应的商户业态类别集合【只获取正常商户（不包含删除和冻结的商户）】
        /// </summary>
        /// <param name="shopIDs">商户ID集合</param>
        /// <returns></returns>
        public async Task<List<Shop>> GetCTypeListByIDsAndNormal(IEnumerable<long> shopIDs)
        {
            var filter = _ShopRepositoryAsync.Filter.Where(x => shopIDs.Contains(x.ID) && x.Status == Mall.Enum.Status.Normal);
            return await _repository.GetListAsync(filter: filter, projection: GetCTypeProjection());
        }

        #endregion

        /// <summary>
        /// 获取查询列
        /// </summary>
        /// <returns></returns>
        public ProjectionDefinition<Shop> GetCTypeProjection()
        {
            return _ShopRepositoryAsync.Projection
                .Include(x => x.ID)
                .Include(x => x.Name)
                .Include(x => x.MallID)
                .Include(x => x.CommercialTypeID)
                .Include(x => x.CommercialTypeName)
                .Include(x => x.BlockID)
                .Include(x => x.BlockName);
        }
    }

    public class _ShopRepositoryAsync : MallSPBaseRepository_Mongo<Shop, long>
    {
        int newCount = 0;
        public _ShopRepositoryAsync()
        {
            if (newCount > 1)
            {
                throw new Exception("不能多次实例化");
            }
            newCount++;
        }
    }
}
