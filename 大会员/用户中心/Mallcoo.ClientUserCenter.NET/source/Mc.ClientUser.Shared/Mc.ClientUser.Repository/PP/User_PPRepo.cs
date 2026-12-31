using MallCoo.Framework.MongoDB;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 商场会员卡
    /// </summary>
    public class User_PPRepo : MongoBaseRepository<Mc.Mall.PPEntity.User_PP, long>
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.AppSettings["MongoDB_Mall"];
        private static readonly string dbName = "Mallcoo";
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };


        public User_PPRepo() : base(connString, dbName, "User", null, null, sequence)
        {

        }
        public async Task<Mall.PPEntity.User_PP> GetUserByMobile(long projecttype, string mobile)
        {
            List<FilterDefinition<Mall.PPEntity.User_PP>> fieldlist = new List<FilterDefinition<Mall.PPEntity.User_PP>>();
            fieldlist.Add(Filter.Eq(x => x.Status, Mall.Enum.Status.Normal));
            fieldlist.Add(Filter.ElemMatch("UserPwd", (new FilterDefinitionBuilder<Mall.PPEntity.UserPwd>()).Eq("Type", projecttype)));
            fieldlist.Add(Filter.ElemMatch("UserPwd", (new FilterDefinitionBuilder<Mall.PPEntity.UserPwd>()).Eq("Mobile", mobile)));
            var filter = Filter.And(fieldlist);

            var user = await GetAsync(filter);
            return user;

         
        }
    }
}
