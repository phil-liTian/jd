using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    public class DZFRXTDBounsRepo : BaseRepository<DZFRXTDBouns, string>
    {
        public DZFRXTDBounsRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }

        public async Task<List<DZFRXTDBouns>> GetBounusList(long mallID, long parkID, string MemberLevel)
        {
            var filter = GetFilter(mallID, parkID, MemberLevel);
            return await GetListAsync(filter: filter);
        }

        public async Task<DZFRXTDBouns> GetDycData(long mallId, long ParkID, int type = 0)
        {
            var filter = GetFilter(mallId, ParkID, "", type);
            var entity = await GetAsync(filter, null, Sort.Descending(x => x.MallID));
            return entity;
        }

        public FilterDefinition<Mc.Park.Entity.DZFRXTDBouns> GetFilter(long mallID, long parkID, string MemberLevel, int type = 0)
        {
            List<FilterDefinition<DZFRXTDBouns>> filterList = new List<FilterDefinition<DZFRXTDBouns>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID));
            filterList.Add(Filter.Where(x => x.ParkID == parkID));
            if (!string.IsNullOrWhiteSpace(MemberLevel))
            {
                filterList.Add(Filter.Where(x => x.MemberLevel == MemberLevel));
            }
            filterList.Add(Filter.Where(x => x.Type == type));
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
