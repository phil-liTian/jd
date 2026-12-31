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
    /// 会员权益Pro
    /// </summary>
    public class MemberProSettingRepo : BaseRepository<MemberProSetting, long>
    {
        public MemberProSettingRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }

        public async Task<MemberProSetting> GetModel(long mallID, long parkID)
        {
            var filter = GetFilter(mallID, parkID);
            var model = await GetAsync(filter, null);
            return model;
        }

        public FilterDefinition<MemberProSetting> GetFilter(long mallID, long parkID)
        {
            List<FilterDefinition<MemberProSetting>> filterList = new List<FilterDefinition<MemberProSetting>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID && x.ParkID == parkID));
            
            var filter = Filter.And(filterList);
            return filter;
        }

    }
}
