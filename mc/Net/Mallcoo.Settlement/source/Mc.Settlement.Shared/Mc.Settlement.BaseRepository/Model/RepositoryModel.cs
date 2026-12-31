using MallCoo.Framework.MongoDB;
using MongoDB.Driver;

namespace Mc.Settlement.Repository.Model
{
    public class RepositoryModel : IRepositoryModel
    {
        public string ConnString { get; set; }
        public string DbName { get; set; } = null;
        public string CollectionName { get; set; } = null;
        public WriteConcern WriteConcern { get; set; } = null;
        public ReadPreference ReadPreference { get; set; } = null;
        public MongoSequence Sequence { get; set; } = null;
    }
}