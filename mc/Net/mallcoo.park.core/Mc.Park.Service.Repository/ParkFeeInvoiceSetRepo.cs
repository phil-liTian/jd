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
    /// 停车费发票配置
    /// </summary>
    public class ParkFeeInvoiceSetRepo : BaseRepository<Mc.Park.Entity.ParkFeeInvoiceSet, string>
    {
        public ParkFeeInvoiceSetRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        public async Task<Entity.ParkFeeInvoiceSet> GetModel(long mallId)
        {
            var filter = GetFilter(mallId);
            var Model = await GetAsync(filter, null, Sort.Descending(x => x.ID));
            return Model;
        }

        public FilterDefinition<Mc.Park.Entity.ParkFeeInvoiceSet> GetFilter(long mallId)
        {
            List<FilterDefinition<Entity.ParkFeeInvoiceSet>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkFeeInvoiceSet>>();
            if (mallId > 0)
            {
                filterList.Add(Filter.Where(x => x.MallID == mallId));
            }

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
