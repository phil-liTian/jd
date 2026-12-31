using MallCoo.Framework.MongoDB;
using Mc.PayCenter.Config;
using MongoDB.Driver;
using Repository.IEntity;

namespace Mc.PayCenter.Repository
{
    public class BaseRepositoryAsync<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
       where TEntity : class, IEntity<TKey>, new()
    {
        public const string dbName = "PayCenter";
        public static string connString = ConfigContainer.Pay_Mongodb_ConnectString;

        private static BaseRepositoryAsync<TEntity, TKey> _instance = new BaseRepositoryAsync<TEntity, TKey>();

        public static BaseRepositoryAsync<TEntity, TKey> Instance
        {
            get { return _instance; }
        }

        public BaseRepositoryAsync()
            : base(connString, dbName)
        {
        }

        public bool InsertWithConfirm(TEntity entity)
        {
            try
            {
                base.InsertAsync(entity, WriteConcern.Acknowledged);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}