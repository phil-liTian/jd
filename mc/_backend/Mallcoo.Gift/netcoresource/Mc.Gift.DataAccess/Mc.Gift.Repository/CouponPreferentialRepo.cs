using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Repository
{
    public class CouponPreferentialRepo : GiftBaseRepository_Mongo<CouponPreferential, long>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public CouponPreferentialRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }
        /// <summary>
        /// 根据MallID获取券优惠配置信息
        /// </summary>
        /// <param name="MallID"></param>
        /// <returns></returns>
        public async Task<CouponPreferential> GetModelByMallID(long MallID)
		{
			var filter = Filter.Where(t => t.MallID == MallID && t.Status == Status.Normal);
			CouponPreferential result = new CouponPreferential();
			try
			{
				result = await GetAsync(filter);
			}
			catch (Exception e)
			{

			}
			return result;
		}

		/// <summary>
		/// 新增
		/// </summary>
		/// <param name="entity"></param>
		/// <returns></returns>
		public async Task<bool> InsertModel(CouponPreferential entity)
		{
			await InsertAsync(entity);
			return entity.ID > 0;
		}

		/// <summary>
		/// 修改
		/// </summary>
		/// <param name="entity"></param>
		/// <returns></returns>
		public async Task<bool> ModifyModel(CouponPreferential entity)
		{
			var filter = Filter.Eq(nameof(CouponPreferential.MallID), entity.MallID);
			var update = Update.Set(nameof(CouponPreferential.CouponLimitType), entity.CouponLimitType)
							   .Set(nameof(CouponPreferential.CouponUseNumber), entity.CouponUseNumber)
							   .Set(nameof(CouponPreferential.CouponUseNumberEverytime), entity.CouponUseNumberEverytime)
							   .Set(nameof(CouponPreferential.IsIntellegent), entity.IsIntellegent)
							   .Set(nameof(CouponPreferential.UpdateTime), entity.UpdateTime)
							   .Set(nameof(CouponPreferential.UpdatorID), entity.UpdatorID)
							   .Set(nameof(CouponPreferential.Updator), entity.Updator)
			  .Set(nameof(CouponPreferential.DiscountName), entity.DiscountName);

			var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
			return updateEn != null;
		}
	}
}
