using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 
    /// </summary>
    public class Mall_PPRepo : MongoBaseRepository<Mc.Mall.PPEntity.Mall_PP, long>
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.AppSettings["MongoDB_Mall"];
        private static readonly string dbName = "Mallcoo";
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };


        public Mall_PPRepo() : base(connString, dbName, "Mall", null, null, sequence)
        {

        }

    }
}
