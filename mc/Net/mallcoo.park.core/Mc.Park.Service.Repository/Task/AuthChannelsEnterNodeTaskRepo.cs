using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using Mc.Park.Enum.EventUnit;
using Mc.Park.Enum.Task;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    /// 第三方免密入场通知任务
    /// </summary>
    public class AuthChannelsEnterNodeTaskRepo : BaseRepository<AuthChannelsEnterNodeTask, string>
    {
        public AuthChannelsEnterNodeTaskRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        public async Task<List<AuthChannelsEnterNodeTask>> GetOrderList(DateTime date, List<ProcessState> list, bool isProduct = true, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetOrderListFilter(date, list);
            if (isProduct)
            {
                var listT = await GetListAsync(filter, null, Sort.Ascending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize, readPreference: ReadPreference.PrimaryPreferred);
                return listT;
            }
            else
            {
                var listT = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize, readPreference: ReadPreference.PrimaryPreferred);
                return listT;
            }
        }


        public FilterDefinition<AuthChannelsEnterNodeTask> GetOrderListFilter(DateTime date, List<ProcessState> list)
        {
            List<long> mallIDlist = new List<long>();
            #region
            // 12029,10226,10431,11311,11517,10952,11842,11850,11361,12017,12019,11984,11726,12023,11732,12096,10015,11150
            mallIDlist.Add(12029);
            mallIDlist.Add(10226);
            mallIDlist.Add(10431);
            mallIDlist.Add(11311);
            mallIDlist.Add(11517);
            mallIDlist.Add(10952);
            mallIDlist.Add(11842);
            mallIDlist.Add(11850);
            mallIDlist.Add(11361);
            mallIDlist.Add(12017); 
            mallIDlist.Add(12019);
            mallIDlist.Add(11984);
            mallIDlist.Add(11726);
            mallIDlist.Add(12023);
            mallIDlist.Add(11732);
            mallIDlist.Add(12096);
            mallIDlist.Add(10015);
            mallIDlist.Add(11150);

            mallIDlist.Add(11152);
            mallIDlist.Add(11125);
            mallIDlist.Add(10131);
            mallIDlist.Add(10260);
            mallIDlist.Add(10059);
            mallIDlist.Add(10745);  
            mallIDlist.Add(10005);
            mallIDlist.Add(11131);
            mallIDlist.Add(10560);
            mallIDlist.Add(10649);
            mallIDlist.Add(10652);
            mallIDlist.Add(10201);
            mallIDlist.Add(10534);
            mallIDlist.Add(10016);
            mallIDlist.Add(11482);
            mallIDlist.Add(12059);
            mallIDlist.Add(10003);

            // 20211224
            mallIDlist.Add(12053);
            mallIDlist.Add(11744);
            mallIDlist.Add(11702);
            mallIDlist.Add(11454);
            mallIDlist.Add(11407);
            mallIDlist.Add(11259);
            mallIDlist.Add(11027);
            mallIDlist.Add(10975);
            mallIDlist.Add(10733);
            mallIDlist.Add(10239);
            mallIDlist.Add(10238);

            mallIDlist.Add(12010);
            mallIDlist.Add(11254);
            mallIDlist.Add(11253);
            mallIDlist.Add(10565);
            mallIDlist.Add(10346);
            mallIDlist.Add(10345);
            mallIDlist.Add(10169);
            mallIDlist.Add(10061);
            mallIDlist.Add(10057);

            #endregion

            #region 微信2.0

            mallIDlist.Add(10011);
            mallIDlist.Add(10026);
            mallIDlist.Add(10060);
            mallIDlist.Add(10089);
            mallIDlist.Add(10133);
            mallIDlist.Add(10169);
            mallIDlist.Add(10223);
            mallIDlist.Add(10229);
            mallIDlist.Add(10245);  
            mallIDlist.Add(10271);
            mallIDlist.Add(10276);
            mallIDlist.Add(10277);
            mallIDlist.Add(10317);
            mallIDlist.Add(10367);
            mallIDlist.Add(10402);
            mallIDlist.Add(10435);
            mallIDlist.Add(10440);
            mallIDlist.Add(10469);
            mallIDlist.Add(10471);
            mallIDlist.Add(10523);
            mallIDlist.Add(10533);
            mallIDlist.Add(10568);
            mallIDlist.Add(10624);
            mallIDlist.Add(10639);
            mallIDlist.Add(10653);
            mallIDlist.Add(10654);
            mallIDlist.Add(10656);

            #endregion
            #region 微信2.0


            mallIDlist.Add(10658);
            mallIDlist.Add(10669);
            mallIDlist.Add(10673);
            mallIDlist.Add(10681);
            mallIDlist.Add(10683);
            mallIDlist.Add(10690);
            mallIDlist.Add(10692);
            mallIDlist.Add(10694);
            mallIDlist.Add(10698);
            mallIDlist.Add(10700);
            mallIDlist.Add(10702);
            mallIDlist.Add(10704);
            mallIDlist.Add(10706);
            mallIDlist.Add(10724);
            mallIDlist.Add(10735);
            mallIDlist.Add(10737);
            mallIDlist.Add(10743);
            mallIDlist.Add(10752);
            mallIDlist.Add(10754);
            mallIDlist.Add(10760);
            mallIDlist.Add(10764);

            mallIDlist.Add(10776);
            mallIDlist.Add(10782);
            mallIDlist.Add(10797);
            mallIDlist.Add(10801);
            mallIDlist.Add(10813);
            mallIDlist.Add(10839);
            mallIDlist.Add(10849);
            mallIDlist.Add(10859);
            mallIDlist.Add(10933);
            mallIDlist.Add(10954);
            mallIDlist.Add(10965);
            mallIDlist.Add(10981);
            mallIDlist.Add(10985);
            mallIDlist.Add(11037);
            mallIDlist.Add(11064);
            mallIDlist.Add(11066);
            mallIDlist.Add(11067);
            mallIDlist.Add(11070);
            mallIDlist.Add(11080);

            #endregion

            #region 微信2.0

            mallIDlist.Add(11108);
            mallIDlist.Add(11127);
            mallIDlist.Add(11151);
            mallIDlist.Add(11165);
            mallIDlist.Add(11166);
            mallIDlist.Add(11170);
            mallIDlist.Add(11190);
            mallIDlist.Add(11192);
            mallIDlist.Add(11206);
            mallIDlist.Add(11217);
            mallIDlist.Add(11219);
            mallIDlist.Add(11220);
            mallIDlist.Add(11241);
            mallIDlist.Add(11262);
            mallIDlist.Add(11273);
            mallIDlist.Add(11278);
            mallIDlist.Add(11309);
            mallIDlist.Add(11319);

            #endregion

            #region 微信2.0

            mallIDlist.Add(11384);
            mallIDlist.Add(11410);
            mallIDlist.Add(11451);
            mallIDlist.Add(11471);
            mallIDlist.Add(11472);
            mallIDlist.Add(11487);
            mallIDlist.Add(11522);
            mallIDlist.Add(11529);
            mallIDlist.Add(11548);
            mallIDlist.Add(11563);
            mallIDlist.Add(11591);
            mallIDlist.Add(11613);
            mallIDlist.Add(11666);
            mallIDlist.Add(11668);
            mallIDlist.Add(11744);
            mallIDlist.Add(11772);

            #endregion

            List<FilterDefinition<AuthChannelsEnterNodeTask>> filterList = new List<FilterDefinition<AuthChannelsEnterNodeTask>>();

            filterList.Add(Filter.Where(x => list.Contains(x.ProcessState) && x.CreateTime >= date && !mallIDlist.Contains(x.MallID)));

            var filter = Filter.And(filterList);
            return filter;
        }


        public async Task<List<AuthChannelsEnterNodeTask>> GetOrderListByMallIDs(DateTime date, List<ProcessState> list, List<long> mallIDlist, bool isProduct = true, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetOrderListByMallIDsFilter(date, list, mallIDlist);
            if (isProduct)
            {
                var listT = await GetListAsync(filter, null, Sort.Ascending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize, readPreference: ReadPreference.PrimaryPreferred);
                return listT;
            }
            else
            {
                // 预发布 按降序来做，数量过多的时候进行处理
                var listT = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize, readPreference: ReadPreference.PrimaryPreferred);
                return listT;
            }
        }

        public FilterDefinition<AuthChannelsEnterNodeTask> GetOrderListByMallIDsFilter(DateTime date, List<ProcessState> list, List<long> mallIDlist)
        {
            List<FilterDefinition<AuthChannelsEnterNodeTask>> filterList = new List<FilterDefinition<AuthChannelsEnterNodeTask>>();

            filterList.Add(Filter.Where(x => list.Contains(x.ProcessState) && x.CreateTime >= date && mallIDlist.Contains(x.MallID)));

            var filter = Filter.And(filterList);
            return filter;
        }


        public async Task<List<AuthChannelsEnterNodeTask>> GetClearOrderList(DateTime dateMIn, DateTime dateMax, List<ProcessState> listT, int pageIndex = 1, int pageSize = 1000)
        {
            var project = Projection.Include(x => x.ID).Include(x => x.CreateTime);
            var filter = GetClearOrderListFilter(dateMIn, dateMax, listT);
            var list = await GetListAsync(filter, project, Sort.Ascending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public FilterDefinition<AuthChannelsEnterNodeTask> GetClearOrderListFilter(DateTime dateMIn, DateTime dateMax, List<ProcessState> list)
        {
            List<FilterDefinition<AuthChannelsEnterNodeTask>> filterList = new List<FilterDefinition<AuthChannelsEnterNodeTask>>();

            filterList.Add(Filter.Where(x => list.Contains(x.ProcessState) && x.CreateTime <= dateMax && x.CreateTime >= dateMIn));

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
