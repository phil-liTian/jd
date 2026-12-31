using System.Configuration;
using NEST.Repository;
using Repository.IEntity;

namespace Mc.CardVoucher.Repository.ElasticSearch
{
    #region 卡券基础仓储ES 异步
    /// <summary>
    /// 卡券基础仓储-异步
    /// </summary>
    /// <typeparam name="TEntity">实体</typeparam>
    /// <typeparam name="TKey">实体主键</typeparam>
    public class CardVoucherBaseRepositoryAsync_ES<TEntity, TKey> : NESTReaderRepositoryAsync<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 支持的时间转字符串格式
        /// </summary>
        protected const string _dateTimeFormat = "yyyy-MM-ddTHH:mm:ss.000Z";

        /// <summary>
        /// string类型的查询Name
        /// </summary>
        protected const string _keyword = ".keyword";


        public CardVoucherBaseRepositoryAsync_ES()
            : base(ConfigurationManager.AppSettings["ESDB_MP"])
        {
            
        }
    }
    #endregion
}
