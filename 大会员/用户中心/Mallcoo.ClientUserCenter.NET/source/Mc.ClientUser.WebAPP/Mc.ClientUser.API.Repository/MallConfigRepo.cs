using System.Threading.Tasks;
using Mc.ClientUser.API.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;

namespace Mc.ClientUser.API.Repository
{
    public class MallConfigRepo : MallSPBaseRepository_Mongo<MallConfig, long>, IMallConfigRepo
    {
        public async Task<bool> IsSupportedSnsTypeAsync(long mallID, SNSType snsType)
        {
            var model = await GetAsync(x => x.MallID == mallID);
            return model?.CRMSNSTypeList?.Contains(snsType) ?? false;
        }
    }
}
