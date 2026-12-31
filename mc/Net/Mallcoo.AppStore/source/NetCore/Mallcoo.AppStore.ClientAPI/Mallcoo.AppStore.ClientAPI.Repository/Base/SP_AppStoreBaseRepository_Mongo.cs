using MallCoo.Framework.MongoDB;
using Repository.IEntity;

namespace Mallcoo.AppStore.ClientAPI.Repository
{

    public class SP_AppStoreBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {

        public SP_AppStoreBaseRepository_Mongo(IRepositoryModel model) : base(model.ConnString, model.DbName, model.CollectionName, model.WriteConcern,
            model.ReadPreference, model.Sequence)
        {

        }
    }
}
