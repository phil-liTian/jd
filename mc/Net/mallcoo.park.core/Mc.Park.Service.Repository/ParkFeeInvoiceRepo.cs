using MallCoo.Framework.MongoDB;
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
    /// 停车费发票
    /// </summary>
    public class ParkFeeInvoiceRepo : BaseRepository<Entity.ParkFeeInvoice, string>
    {
        public ParkFeeInvoiceRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }

        public async Task<ParkFeeInvoice> GetModelByCode(string code)
        {
           return await GetAsync(x => x.VCode == code, sortExp: x => x.ID, sortType: SortType.Descending);
        }
    }
}
