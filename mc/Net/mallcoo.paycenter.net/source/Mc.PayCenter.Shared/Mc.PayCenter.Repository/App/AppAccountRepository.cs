using Mc.PayCenter.Config;
using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(AppAccountRepositoryAsync))]
    public class AppAccountRepositoryAsync : BaseRepositoryAsync<AppAccount, int>
    {
        //private FilterDefinition<AppAccount> filter;

        public async System.Threading.Tasks.Task Add(AppAccount entity)
        {
            await this.InsertAsync(entity, writeConcern: WriteConcern.Acknowledged);
        }

        public Task<List<AppAccount>> GetAll()
        {
            var filter = Filter.Empty;
            if (ConfigContainer.Instance.Enviroment == "2")
                filter = Filter.Not(Filter.Eq(nameof(AppAccount.IsPrePublish), true));
            var sort = Sort.Ascending(nameof(AppAccount.ID));
            return GetListAsync(filter, null, sort);
        }

        public async System.Threading.Tasks.Task Edit(AppAccount entity)
        {
            UpdateDefinition<AppAccount> update = Update
                .Set(nameof(AppAccount.AppSecret), entity.AppSecret)
                .Set(nameof(AppAccount.OrderDetailUrl), entity.OrderDetailUrl)
                .Set(nameof(AppAccount.PayNotifyHost), entity.PayNotifyHost)
                .Set(nameof(AppAccount.PayNotifyUri), entity.PayNotifyUri)
                .Set(nameof(AppAccount.RefundNotifyHost), entity.RefundNotifyHost)
                .Set(nameof(AppAccount.RefundNotifyUri), entity.RefundNotifyUri)
                .Set(nameof(AppAccount.UpdateUserId), entity.UpdateUserId)
                .Set(nameof(AppAccount.UpdateUserName), entity.UpdateUserName)
                .Set(nameof(AppAccount.IdPre), entity.IdPre)
                //.Set(nameof(AppAccount.ExceptionNotifyUri), entity.ExceptionNotifyUri)
                .Set(nameof(AppAccount.UpdateTime), entity.UpdateTime)
                .Set(nameof(AppAccount.Name), entity.Name)
                .Set(nameof(AppAccount.NotifyExceptionPay), entity.NotifyExceptionPay)
                .Set(nameof(AppAccount.PayCenterRoolbackFund), entity.PayCenterRoolbackFund)
                .Set(nameof(AppAccount.IsPrePublish), entity.IsPrePublish)
                .Set(nameof(AppAccount.Type), entity.Type)
                .Set(nameof(AppAccount.MallIds), entity.MallIds);
            //.Set(nameof(AppAccount.NotifyExceptionPay),entity.NotifyExceptionPay);
            var filter = Filter.And(Filter.Eq(nameof(AppAccount.ID), entity.ID));
            await this.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        public async Task<bool> IsAppAccountExists(int id)
        {
            var filter = Filter.Eq(nameof(AppAccount.ID), id);

            return await base.GetAsync(filter) != null;
        }

        public async Task<Tuple<List<AppAccount>, long>> GetList(int id, string name, int skip = 0, int limit = 10)
        {
            var filter = Filter.Empty;
            if (ConfigContainer.Instance.Enviroment == "2")
                filter = Filter.Not(Filter.Eq(nameof(AppAccount.IsPrePublish), true));
            if (id > 0)
            {
                filter = filter & Filter.And(filter, Filter.Eq(nameof(AppAccount.ID), id));
            }

            if (!string.IsNullOrEmpty(name))
            {
                filter = filter & Filter.And(Filter.Where(t => t.Name.Contains(name)));
            }
            long count = await CountAsync(filter: filter);
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(nameof(AppAccount.ID)), limit: limit, skip: skip);
            return new Tuple<List<AppAccount>, long>(list, count);
        }



        #region 根据IDList查询数据
        /// <summary>
        /// 根据IDList查询数据
        /// </summary>
        /// <param name="idlist">IDList</param>
        /// <returns></returns>
        public async Task<List<AppAccount>> GetListByIDList_Async(List<int> idlist)
        {
            var filter = Filter.In(nameof(AppAccount.ID), idlist);
            var projection = Projection.Include(x => x.ID).Include(x => x.Name);
            return await base.GetListAsync(filter: filter, projection: projection);
        }

        /// <summary>
        /// 获取商场所属应用列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>

        public Task<List<AppAccount>> GetMallAppAccountList(long mallId)
        {
            var filter = Filter.Eq(nameof(AppAccount.Type), AppAccountType.Standard);
            if (mallId > 0)
            {
                filter = Filter.Or(filter, Filter.And(
                         Filter.Eq(nameof(AppAccount.Type), AppAccountType.Custom),
                         Filter.In(nameof(AppAccount.MallIds), new List<long> { mallId })
                 ));
            }
            var sort = Sort.Ascending(nameof(AppAccount.ID));
            return GetListAsync(filter, null, sort);
        }

        #endregion

        /// <summary>
        /// 修改应用账号类型
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task  UpdateAppAccountType(AppAccount entity)
        {
            UpdateDefinition<AppAccount> update = Update
                .Set(nameof(AppAccount.Type), entity.Type);
            //.Set(nameof(AppAccount.NotifyExceptionPay),entity.NotifyExceptionPay);
            var filter = Filter.And(Filter.Eq(nameof(AppAccount.ID), entity.ID));
            await this.FindOneAndUpdateAsync(filter: filter, update: update);
        }
    }
}