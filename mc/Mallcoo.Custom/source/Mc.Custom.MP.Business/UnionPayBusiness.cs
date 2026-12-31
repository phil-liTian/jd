using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.MP.Repository;
using Mc.Custom.Entity.UnionPay;

namespace Mc.Custom.MP.Business
{
    public class UnionPayBusiness
    {
        private static UnionPayRepository unionPayRepository = MongoDB.Repository.RepositoryContainer.Resolve<UnionPayRepository>();

        public async static Task<UnionPayPayMemberConfig> GetPayMemberConfig(long mallid)
        {
            return await unionPayRepository.GetAsync(o => o.MallID == mallid);
        }
        public async static Task SavePayMemberConfig(UnionPayPayMemberConfig config)
        {
            await unionPayRepository.UpdateOneAsync(o => o.MallID == config.MallID, config, isUpsert: true);
        }
    }
}
