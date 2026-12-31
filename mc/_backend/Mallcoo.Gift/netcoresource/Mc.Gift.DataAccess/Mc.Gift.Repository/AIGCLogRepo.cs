using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Repository
{
    public  class AIGCLogRepo : GiftBaseRepository_Mongo<AIGCLog, long>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public AIGCLogRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }

    }
}
