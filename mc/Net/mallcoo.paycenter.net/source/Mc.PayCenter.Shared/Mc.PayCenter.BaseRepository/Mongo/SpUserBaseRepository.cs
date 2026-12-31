using Mc.PayCenter.Util;
using Repository.IEntity;

namespace Mc.PayCenter.BaseRepository.Mongo
{
    public class SpUserBaseRepository<TEntity, TKey> : BaseRepositoryAsync<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        public SpUserBaseRepository() : base(GlobalConfigContainerUtil.Instance().MongoDB_SP_Mall.ConnString, "SP_UserCenter")
        {
        }
    }
}
