using System.Configuration;
using MongoDB.Driver;

namespace Mc.CardVoucher.Repository.Mongo
{
    /// <summary>
    /// 卡券基础仓储-异步[数据量大的表专用]
    /// </summary>
    public class CardVoucherBsonContext_Mongo
    {
        //private static readonly string connString = DBConfigHelp.MongoDB_MP_Coupon_Ext;
        public static  string dbName = "Coupon_Ext";
        public static  string collectionName = "OperatingLog";
        public static IMongoDatabase _db;

        /// <summary>
        /// 构造函数
        /// </summary>
        public CardVoucherBsonContext_Mongo()
        {
            var mongo = new MongoClient(ConfigurationManager.AppSettings["MongoDB_MP_Coupon_Ext"]);
            _db = mongo.GetDatabase(dbName);
        }
    }
}
