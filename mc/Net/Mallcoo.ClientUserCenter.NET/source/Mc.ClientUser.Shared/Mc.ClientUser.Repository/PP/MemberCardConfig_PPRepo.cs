using MallCoo.Framework.MongoDB;
using Mc.Mall.Enum;
using Mc.Mall.PPEntity;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class MemberCardConfig_PPRepo : MongoBaseRepository<Mc.Mall.PPEntity.MemberCardConfig_PP, long>
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.AppSettings["MongoDB_Mall"];
        private static readonly string dbName = "Mallcoo";
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };


        public MemberCardConfig_PPRepo() : base(connString, dbName, "MemberCardConfig", null, null, sequence)
        {

        }
        /// <summary>
        /// 获取
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<MemberCardConfig_PP>> GetList(long? mallID)
        {
            List<FilterDefinition<MemberCardConfig_PP>> filterList = new List<FilterDefinition<MemberCardConfig_PP>>();

            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            var filter = Filter.And(filterList);

            var list = await GetListAsync(filter, null, Sort.Ascending(x => x.Level));

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 获取
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<MemberCardConfig_PP>> GetListByGroupID(long? groupID)
        {
            List<FilterDefinition<MemberCardConfig_PP>> filterList = new List<FilterDefinition<MemberCardConfig_PP>>();

            if (groupID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallGroupID, groupID.Value));
            }
            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            var filter = Filter.And(filterList);

            var list = await GetListAsync(filter, null, Sort.Ascending(x => x.Level));

            var rlis = list.ToList();
            return rlis;
        }
    }
}
