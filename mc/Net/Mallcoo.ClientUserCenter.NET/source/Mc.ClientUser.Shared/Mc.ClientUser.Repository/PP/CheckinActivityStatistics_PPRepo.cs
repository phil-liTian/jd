using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.Repository
{
    public class CheckinActivityStatistics_PPRepo : MongoBaseRepository<Mc.Mall.PPEntity.CheckinActivityStatistics_PP, long>
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.AppSettings["MongoDB_Mall"];
        private static readonly string dbName = "MallcooCheckin";
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };

        public CheckinActivityStatistics_PPRepo() : base(connString, dbName, "CheckinActivityStatistics", null, null, sequence)
        {

        }
    }
}
