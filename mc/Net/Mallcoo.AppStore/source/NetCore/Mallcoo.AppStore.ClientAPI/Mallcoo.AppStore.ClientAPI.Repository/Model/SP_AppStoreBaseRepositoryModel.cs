using MallCoo.Framework.MongoDB;
using MongoDB.Driver;

namespace Mallcoo.AppStore.ClientAPI.Repository
{
    public class SP_AppStoreBaseRepositoryModel : IRepositoryModel
    {
        public string ConnString { get; set; }
        public string DbName { get; set; } = null;
        public string CollectionName { get; set; } = null;
        public WriteConcern WriteConcern { get; set; } = null;
        public ReadPreference ReadPreference { get; set; } = null;
        public MongoSequence Sequence { get; set; } = null;
    }
}