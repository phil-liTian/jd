using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository.GoodsTag
{
    [DependencyIoc(typeof(GoodsTagConfigRepository))]
    public class GoodsTagConfigRepository : BaseRepositoryAsync<GoodsTagConfig, long>
    {
        public async Task<Tuple<List<GoodsTagConfig>, long>> GetPage(string goodstag, string name, string status,DateTime? beginTime,DateTime?endTime, int pageIndex, int pageSize)
        {
            var filter = Filter.Empty;
            if (!string.IsNullOrEmpty(goodstag))
                filter = Filter.And(filter,
                    Filter.Where(x => x.GoodsTag == goodstag));
            if (!string.IsNullOrEmpty(name))
                filter = Filter.And(filter,
                     Filter.Where(x => x.Name.Contains(name)));
            if (!string.IsNullOrEmpty(status))
            {
                filter = Filter.And(filter,
                   Filter.Where(x => x.Status == (BaseConfigStatus)int.Parse(status)));
            }
            else
            {
                filter = Filter.And(filter,
                  Filter.Where(x => x.Status != BaseConfigStatus.Delete));
            }


            if (beginTime != null)
            {
                filter = Filter.And(filter,
                  Filter.Where(x => x.BeginTime >= beginTime));
            }

            if (endTime != null)
            {
                filter = Filter.And(filter,
                        Filter.Where(x => x.EndTime <= endTime));
            }
            var sort = Sort.Descending(nameof(GoodsTagConfig.ID));
            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<GoodsTagConfig>, long>(list, count);
        }

        /// <summary>
        /// 变更状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<bool> ChangeStatus(long id, BaseConfigStatus status, long uid, string userName)
        {
            var filter = Filter.Eq(nameof(GoodsTagConfig.ID), id);
            var update = Update.Set(nameof(GoodsTagConfig.Status), status)
                .Set(nameof(GoodsTagConfig.UpdateID), uid)
                .Set(nameof(GoodsTagConfig.Updator), userName)
                
                .Set(nameof(GoodsTagConfig.UpdateTime), DateTime.Now)
                .Inc(nameof(GoodsTagConfig.Version), 1);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userNumber"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<bool>  UpdateUserNumber(long id, int userNumber, long uid, string userName)
        {
            var filter = Filter.Eq(nameof(GoodsTagConfig.ID), id);
            var update = Update.Set(nameof(GoodsTagConfig.UserNumber), userNumber)
                .Set(nameof(GoodsTagConfig.UpdateID), uid)
                .Set(nameof(GoodsTagConfig.Updator), userName)

                .Set(nameof(GoodsTagConfig.UpdateTime), DateTime.Now)
                .Inc(nameof(GoodsTagConfig.Version), 1);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }
    }
}
