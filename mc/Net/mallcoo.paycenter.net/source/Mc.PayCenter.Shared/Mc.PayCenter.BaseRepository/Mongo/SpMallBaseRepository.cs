using Mc.PayCenter.Util;
using Repository.IEntity;

namespace Mc.PayCenter.BaseRepository.Mongo
{
    public class SpMallBaseRepository<TEntity, TKey> : BaseRepositoryAsync<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        public SpMallBaseRepository() : base(GlobalConfigContainerUtil.Instance().MongoDB_SP_Mall.ConnString, GlobalConfigContainerUtil.SpMall_Mongodb)
        {
        }
    }
}
