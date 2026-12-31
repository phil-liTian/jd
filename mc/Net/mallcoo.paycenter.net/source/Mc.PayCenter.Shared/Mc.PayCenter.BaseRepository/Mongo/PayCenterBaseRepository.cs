using Mc.PayCenter.Util;
using Repository.IEntity;

namespace Mc.PayCenter.BaseRepository.Mongo
{
    /// <summary>
    /// 支付中心库仓储基类
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class PayCenterBaseRepository<TEntity,TKey>:BaseRepositoryAsync<TEntity,TKey> where TEntity : class, IEntity<TKey>, new()
    {
        public PayCenterBaseRepository() : base(GlobalConfigContainerUtil.Instance().MongoDB_PayCenter.ConnString, GlobalConfigContainerUtil.Instance().MongoDB_PayCenter.DbName)
        {
        }
    }
}
