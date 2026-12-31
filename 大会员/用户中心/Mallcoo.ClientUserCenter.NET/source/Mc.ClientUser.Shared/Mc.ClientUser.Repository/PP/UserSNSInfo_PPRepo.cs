using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 
    /// </summary>
    public class UserSNSInfo_PPRepo : MongoBaseRepository<Mc.Mall.PPEntity.UserSNSInfo_PP, long>
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.AppSettings["MongoDB_MallcooExt"];
        private static readonly string dbName = "MallcooExt";
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };


        public UserSNSInfo_PPRepo() : base(connString, dbName, "UserSNSInfo", null, null, sequence)
        {

        }

    }
}
