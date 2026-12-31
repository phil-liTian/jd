using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    /// 保时捷 服务单
    /// </summary>
    public class PorscheOrderRepo : BaseRepository<PorscheOrder, string>
    {
        public PorscheOrderRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        public async Task<PorscheOrder> GetPorscheOrder(string uid, string plateNumber, DateTime? CreateTime = null, long? MallID = null, PorscheOrderState? porscheOrderState = null, long? ParkID = null, string MCOrderTradeNos = null)
        {
            var filter = GetFilter(uid, plateNumber, CreateTime, MallID, porscheOrderState, ParkID, MCOrderTradeNos);
            var model = await GetAsync(filter: filter, sort: Sort.Descending(x => x.ID));
            return model;
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<PorscheOrder> GetFilter(string uid, string plateNumber, DateTime? CreateTime, long? MallID, PorscheOrderState? porscheOrderState, long? ParkID, string MCOrderTradeNos)
        {
            List<FilterDefinition<PorscheOrder>> filterList = new List<FilterDefinition<PorscheOrder>>();

            filterList.Add(Filter.Where(x => x.PlateNumber == plateNumber));
            if (MallID.HasValue)
            {
                filterList.Add(Filter.Where(x => x.MallID == MallID.Value));
            }
            if (CreateTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime > CreateTime.Value));
            }
            if (!string.IsNullOrWhiteSpace(uid))
            {
                filterList.Add(Filter.Where(x => x.UserId == uid));
            }
            if (ParkID.HasValue)
            {
                filterList.Add(Filter.Where(x => x.MCPID == ParkID.Value));
            }
            if (porscheOrderState.HasValue)
            {
                filterList.Add(Filter.Where(x => x.OrderState == porscheOrderState.Value));
            }
            if (!string.IsNullOrWhiteSpace(MCOrderTradeNos))
            {
                filterList.Add(Filter.Where(x => x.MCOrderTradeNos.Contains(MCOrderTradeNos)));
            }
            var filter = Filter.And(filterList);
            return filter;
        }

    }
}
