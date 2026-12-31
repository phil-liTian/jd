
using MallCoo.Framework.MongoDB;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository.Content
{
    public class MallSPContentRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MongoDB_SP_Mall"];
        private static readonly string dbName = "SP_Content";
        private static readonly MongoSequence sequence = new MongoSequence();
        public MallSPContentRepository_Mongo()
              : base(connString, dbName, null, null, null, sequence)
        {
             
        }
    }
}
