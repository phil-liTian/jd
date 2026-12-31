using System.Threading.Tasks;
using Mc.CardVoucher.ClientApp.Repository.Shared;
using MongoDB.Repository;

namespace Mc.CardVoucher.ClientApp.Service.Shared
{
    /// <summary>
    /// 商场配置表-异步服务
    /// </summary>
    public class MallConfigService
    {
        private MallConfigRepo mcRep
        {
            get { return RepositoryContainer.Resolve<MallConfigRepo>(); }
        }

        /// <summary>
        /// 获取商场配置信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Task<Mc.Mall.Entity.MallConfig> Get(long mallID)
        {
            return mcRep.GetAsync(x => x.MallID == mallID);
        }
    }
}

