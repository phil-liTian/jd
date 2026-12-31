
using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using MongoDB.Driver;
using Mc.ClientUser.Enum;
using Mc.Mall.PPEntity;
using MongoDB.Repository;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 项目版用户
    /// </summary>
    public class SwapUser_PPRepo : MongoRepositoryAsync<Mc.ClientUser.Entity.SwapUser, long> 
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.AppSettings["MongoDB_Mall"];
        private static readonly string dbName = "Mallcoo";
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };


        public SwapUser_PPRepo() : base(connString, dbName, "User", null, null, sequence)
        {

        }
    }
}
