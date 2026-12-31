using MallCoo.Framework.MongoDB;
using MongoDB.Driver;

namespace Mallcoo.AppStore.ClientAPI.Repository
{
    public interface IRepositoryModel
    {
        string ConnString { get; set; }
        string DbName { get; set; }
        string CollectionName { get; set; }
        WriteConcern WriteConcern { get; set; }
        ReadPreference ReadPreference { get; set; }
        MongoSequence Sequence { get; set; }
    }
}