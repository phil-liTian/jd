using MongoDB.Repository;
using Repository.IEntity;

namespace CustomConsole.HeYue.DB
{

    public class UserCenterUtilRepository<TEntity> : MongoRepositoryAsync<TEntity, long> where TEntity : class, IEntity<long>, new()
    {
        private static readonly MongoSequence sequence = new MongoSequence();
        private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_HeYue_Mall"].ConnectionString;
        private static readonly string dbName = "SP_UserCenter";

        public UserCenterUtilRepository() : base(connString, dbName, null, null, null, sequence)
        {


        }
    }
}
