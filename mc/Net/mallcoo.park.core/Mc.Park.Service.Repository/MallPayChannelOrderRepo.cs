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
    /// 支付渠道
    /// </summary>
    public class MallPayChannelRepo : BaseRepository<MallPayChannel, string>
    {
        public MallPayChannelRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        public async Task<Tuple<List<MallPayChannel>, long>> GetList(List<AuthChannel> authList,int pageIndex = 1, int pageSize = 200)
        {
            var filter = GetFilter(authList);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<MallPayChannel>, long>(list, count);
        }

        public FilterDefinition<MallPayChannel> GetFilter(List<AuthChannel> authList)
        {
            List<FilterDefinition<MallPayChannel>> filterList = new List<FilterDefinition<MallPayChannel>>();
            filterList.Add(Filter.Where(x => authList.Contains(x.Auth)));
            filterList.Add(Filter.Where(x => !x.IsDel));
            var filter = Filter.And(filterList);
            return filter;
        }
    }

    /// <summary>
    /// 支付渠道订单
    /// </summary>
    public class MallPayChannelOrderRepo : BaseRepository<MallPayChannelOrder, string>
    {
        public MallPayChannelOrderRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        public async Task<MallPayChannelOrder> GetModel(long MallID, int type = 1)
        {
            var filter = GetFilter(new List<long>() { MallID }, type);
            var item = await GetAsync(filter, null, Sort.Descending(x => x.CreateTime));
            return item;
        }

        public async Task<Tuple<List<MallPayChannelOrder>, long>> GetList(List<long> mallIdList, int type = 0, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallIdList, type);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<MallPayChannelOrder>, long>(list, count);
        }

        public FilterDefinition<MallPayChannelOrder> GetFilter(List<long> mallIdList, int type = 0)
        {
            List<FilterDefinition<MallPayChannelOrder>> filterList = new List<FilterDefinition<MallPayChannelOrder>>();
            if (mallIdList.Count > 0 && type != 1)
            {
                filterList.Add(Filter.Where(x => mallIdList.Contains(x.MallID)));
            }
            filterList.Add(Filter.Where(x => !x.IsDel && x.type == type));

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
