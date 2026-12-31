using Mc.Custom.Entity;
using Mc.Custom.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 积分兑换
    /// </summary>
    public class PointExchangeBusiness
    {
        private static PointExchangeRulesRepository PointExchangeRulesRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<PointExchangeRulesRepository>(); }
        }

        private static ExchangeRecordRepository ExchangeRecordRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ExchangeRecordRepository>(); }
        }

        #region 积分规则
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async static Task InsertOrUpdate(PointExchangeRules entity)
        {
            var model = await PointExchangeRulesRepo.UpdateDesc(entity.MallID, entity.Description, entity.Updator, entity.UpdatorID);
            if (!model)
                await PointExchangeRulesRepo.InsertAsync(entity);
        }

        public async static Task<PointExchangeRules> Get(long mallID)
        {
            var entity = await PointExchangeRulesRepo.Get(mallID);
            return entity;
        }
        #endregion

        #region 兑换记录
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async static Task Add(ExchangeRecord entity)
        {
            await ExchangeRecordRepo.InsertAsync(entity);
        }

        /// <summary>
        /// 列表 分页
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async static Task<Tuple<List<ExchangeRecord>, long>> GetList(long mallID, DateTime? startTime, DateTime? endTime, int pageSize = 10, int pageIndex = 1)
        {
            var tuple = await ExchangeRecordRepo.GetList(mallID, startTime, endTime, pageSize, pageIndex);
            return tuple;
        }
        #endregion
    }
}
