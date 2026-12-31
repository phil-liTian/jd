using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Incentive.Entity;
using Mc.Incentive.MP.Repository;
using MongoDB.Repository;

namespace Mc.Incentive.MP.Service
{
    public class MallService
    {
        #region GetInstance
        private static Lazy<MallService> _lazy = new Lazy<MallService>(() => { return new MallService(); });
        public static MallService GetInstance => _lazy.Value;
        private MallService() { }
        #endregion

        private static MallRepository _mallRepository => RepositoryContainer.Resolve<MallRepository>();

        public async Task<List<MallLookupEntry>> GetLookupAsync(long groupID) => await _mallRepository.GetLookupAsync(groupID);

        public async Task<MallLookupEntry> GetLookupByIDAsync(long mallID)
        {
            var mallInfo = await _mallRepository.GetAsync(x => x.ID == mallID);
            return MallLookupEntry.Of(mallID, mallInfo?.Name, mallInfo?.Logo);
        }
    }
}