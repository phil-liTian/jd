using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.CityMembership;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.CityMemberRight
{
    /// <summary>
    ///  七宝城市会员
    /// </summary>
    public class CityMedalRepo : CustomBaseRepository_Mongo<CityMedal, long>
    {
        public async Task<List<CityMedal>> GetListAsync(long mallId)
        {
            var list = await base.GetListAsync(o => o.MallID == mallId && o.Status == Mc.Mall.Enum.Status.Normal && !o.IsDel,
                null,
                x => x.Rank, MongoDB.Repository.SortType.Descending);

            return list;
        }

        public async Task<CityMedal> GetCityMedalByID(long cid)
        {
            var info = await base.GetAsync(o => o.ID == cid && o.Status == Mc.Mall.Enum.Status.Normal && !o.IsDel);
            return info;
        }
    }
}
