using Mc.Mall.Enum;
using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using MongoDB.Driver;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(IEnterpriseConfigRepository))]
    public class EnterpriseConfigRepository : BaseRepository_Mongo<EnterpriseConfig, long>, IEnterpriseConfigRepository
    {

        public async Task<EnterpriseConfig> GetConfig(long mallId, long configId = 0, GoodsJoinType type = GoodsJoinType.None)
        {
            var f = Filter.Where(x => x.MallId == mallId
                    && x.Status == Status.Normal);
            if (configId > 0)
            {
                f = Filter.And(f, Filter.Where(x => x.ID == configId));
            }
            if (type != GoodsJoinType.None)
            {
                f = Filter.And(f, Filter.Where(x => x.Type == type));
            }

            return await GetAsync(f);
        }

        /// <summary>
        /// 获取有效的全部团购企微配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="pageLocationType"></param>
        /// <returns></returns>
        public async Task<EnterpriseConfig> GetAllTuanConfig(long mallId,PageLocationType pageLocationType)
        {
            var now = DateTime.Now;
            var f = Filter.Where(x => x.MallId == mallId
                    && x.Status == Status.Normal && x.Type == GoodsJoinType.AllJoined
                    && x.AllowShowPages.Contains((int)pageLocationType)
                    && (x.ShowBeginTime <= now && x.ShowEndTime >= now || x.PeriodType == PeriodType.LongTerm));
            return await GetAsync(f);
        }



        /// <summary>
        /// 查询导出数据
        /// </summary>
        /// <param name="model"></param>
        /// <param name="pageIndex"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<EnterpriseConfig>> GetConfigListByQueryModel(EnterpriseConfigQueryModel model, int pageIndex, int limit)
        {
            List<FilterDefinition<EnterpriseConfig>> filterList = new List<FilterDefinition<EnterpriseConfig>>();
            filterList.Add(Filter.Where(x => x.MallId == model.MallID));

            if (!string.IsNullOrEmpty(model.Name))
            {
                filterList.Add(Filter.Where(x => x.Name.Contains(model.Name)));
            }
            if (!string.IsNullOrEmpty(model.Status))
            {
                filterList.Add(Filter.Where(x => x.Status == (Status)int.Parse(model.Status)));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.Status != Status.Deleted));
            }
            var filter = Filter.And(filterList);

            var list = await base.GetListAsync(filter, null, Sort.Descending(x => x.ID), limit, pageIndex * limit);
            return list;
        }
    }
}
