using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(OPLogRepoAsync))]
    public class OPLogRepoAsync: BaseRepositoryAsync<OPLog, string>
    {

        private FilterDefinition<OPLog> filter;

        public async System.Threading.Tasks.Task Add(OPLog ol)
        {
            await this.InsertAsync(ol);
        }


        public async Task<Tuple<List<OPLog>, long>> GetList(LogType type, TableName tablename, int skip = 0, int limit = 10)
        {
            long count = await GetSelectWhere(type, tablename);
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(nameof(OPLog.ID)), limit: limit, skip: skip);
            return new Tuple<List<OPLog>, long>(list, count);
        }

        private async Task<long> GetSelectWhere(LogType type, TableName tablename)
        {
            filter = Filter.Empty;

            if ((int)type > 0)
            {
                filter = filter & Filter.And(filter, Filter.Eq(nameof(OPLog.Type), type));
            }

            if ((int)tablename > 0)
            {
                //filter = filter & Filter.And(Filter.Where(t => t.Name.Contains(name)));
                filter = filter & Filter.And(filter, Filter.Eq(nameof(OPLog.TableName), tablename.Description()));
            }

            return await base.CountAsync(filter: filter);
        }
    }
}
