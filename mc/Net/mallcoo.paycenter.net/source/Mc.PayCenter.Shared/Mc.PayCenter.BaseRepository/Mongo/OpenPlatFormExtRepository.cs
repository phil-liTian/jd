using Mc.PayCenter.Util;
using Repository.IEntity;

namespace Mc.PayCenter.BaseRepository.Mongo
{
    public class OpenPlatFormExtRepository<TEntity, TKey> : BaseRepositoryAsync<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        //SpMall_Mongodb_ConnectString
        public OpenPlatFormExtRepository() : base(GlobalConfigContainerUtil.Instance().MongoDB_SP_Mall.ConnString, "OpenPlatform_Ext")
        {
        }
    }
}
