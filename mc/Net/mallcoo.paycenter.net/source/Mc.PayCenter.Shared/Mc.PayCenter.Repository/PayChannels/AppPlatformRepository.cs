using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.PayChannels
{

    [DependencyIoc(typeof(AppPlatformRepository))]
    public class AppPlatformRepository : BaseRepositoryAsync<AppPlatform, int>
    {
        public Task<AppPlatform> GetById(int id)
        {
            return base.GetAsync(id);
        }

        public System.Threading.Tasks.Task InsertOrUpdate(AppPlatform entity)
        {
            if (entity.ID == 0)
                return base.InsertAsync(entity);
            return base.UpdateOneAsync(a => a.ID == entity.ID, entity);
        }
    }
}
