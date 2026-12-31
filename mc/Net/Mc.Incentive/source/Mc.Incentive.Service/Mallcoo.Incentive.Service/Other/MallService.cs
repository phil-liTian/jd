using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Incentive.Entity;
using Mc.Incentive.Service.Repository.SP_Mall;
using MongoDB.Repository;

namespace Mc.Incentive.Service
{
    public class MallService
    {
        #region GetInstance

        private static Lazy<MallService> _lazy = new Lazy<MallService>(() => { return new MallService(); });
        public static MallService GetInstance => _lazy.Value;

        private MallService()
        {
        }

        #endregion

        private static MallRepository _mallRepository => RepositoryContainer.Resolve<MallRepository>();

        public async Task<long> GetGroupID(long mallID)
        {
            if (mallID <= 0)
            {
                return 0;
            }

            var mallInfo = await _mallRepository.GetAsync(x => x.ID == mallID);
            return mallInfo.GroupID ?? 0;
        }
    }
}