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
    /// <summary>
    /// 快递单位
    /// </summary>
    public class ExpressCompanyRepo : GiftBaseRepository_Mongo<ExpressCompany, string>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public ExpressCompanyRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }
    }
}
