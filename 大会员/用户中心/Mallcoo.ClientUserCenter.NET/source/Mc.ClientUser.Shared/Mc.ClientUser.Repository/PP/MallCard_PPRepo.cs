using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 商场会员卡
    /// </summary>
    public class MallCard_PPRepo : MongoBaseRepository<Mc.Mall.PPEntity.MallCard_PP, long>
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.AppSettings["MongoDB_Mall"];
        private static readonly string dbName = "Mallcoo";
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };


        public MallCard_PPRepo() : base(connString, dbName, "MallCard", null, null, sequence)
        {

        }

    }
}
