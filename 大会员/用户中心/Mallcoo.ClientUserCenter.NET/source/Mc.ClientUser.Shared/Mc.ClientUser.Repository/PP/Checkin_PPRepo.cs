using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.Repository
{
    public class Checkin_PPRepo : MongoBaseRepository<Mc.Mall.PPEntity.Checkin_PP, long>
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.AppSettings["MongoDB_Mall"];
        private static readonly string dbName = "MallcooCheckin";
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };

        public Checkin_PPRepo() : base(connString, dbName, "Checkin", null, null, sequence)
        {

        }
    }
}
