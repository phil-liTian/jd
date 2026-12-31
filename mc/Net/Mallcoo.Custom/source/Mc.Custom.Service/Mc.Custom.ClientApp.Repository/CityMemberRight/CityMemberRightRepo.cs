using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.CityMembership;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.CityMemberRight
{
    /// <summary>
    ///  七宝城市会员
    /// </summary>
    public class CityMemberRightRepo : CustomBaseRepository_Mongo<CityMembershipRights, long>
    {
        public async Task<List<CityMembershipRights>> GetListAsync(long mallId, long cId)
        {
            var list = await base.GetListAsync(o => o.MallID == mallId && o.CityMedalID == cId && o.Status == Mc.Mall.Enum.Status.Normal && !o.IsDel,
                null,
                x => x.Rank, MongoDB.Repository.SortType.Descending);

            return list;
            //return await base.GetListAsync(o => o.MallID == mallId && shopIDs.Contains(o.ShopID) && !o.IsDel);
        }

        public async Task<List<CityMembershipRights>> GetListByIsScanQRCode(long mallId, long cId, bool isScanQRCode)
        {
            if (isScanQRCode)
            {//线下点亮，领取所有
                var list = await base.GetListAsync(o => o.MallID == mallId && o.CityMedalID == cId && o.Status == Mc.Mall.Enum.Status.Normal && !o.IsDel,
    null,
    x => x.Rank, MongoDB.Repository.SortType.Descending);

                return list;
            }
            else
            {
                var list = await base.GetListAsync(o => o.MallID == mallId && o.CityMedalID == cId && o.Status == Mc.Mall.Enum.Status.Normal && !o.IsScanQRCode && !o.IsDel,
    null,
    x => x.Rank, MongoDB.Repository.SortType.Descending);

                return list;
            }

        }
    }
}
