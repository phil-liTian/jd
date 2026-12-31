using MallCoo.Framework.MongoDB;

namespace Mc.Settlement.Repository.Common
{
    public class MallDataAccess : MongoDataAccess
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="options"></param>
        public MallDataAccess(MallMongoClientOptions options) : base(options)
        {
            
        }
    }
}