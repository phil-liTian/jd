using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Diagnostics;
using Mc.ClientUser.Service.Test;

namespace sqltomongo
{
    public class MongoHelp
    {
        private static IMongoClient client
        {
            get
            {
                if (null == _client)
                {
                    _client = new MongoClient("mongodb://root:v3qEW0WN6Hx0@master.usercenter.mongo:28001,slave01.usercenter.mongo:28001,slave02.usercenter.mongo:28001/?slaveOk=true");
                }
                return _client;
            }
        }
        public static IMongoDatabase database
        {
            get
            {
                if (null == _database)
                    _database = client.GetDatabase("SP_UserCenter");
                return _database;
            }
            set
            {
                _database = value;
            }
        }

        public static IMongoCollection<BsonDocument> collection
        {
            get
            {
                if (null == _collection)
                    _collection = database.GetCollection<BsonDocument>("XinChengUser");
                return _collection;
            }
            set
            {
                _collection = value;
            }
        }

        protected static IMongoClient _client;
        protected static IMongoDatabase _database;
        protected static IMongoCollection<BsonDocument> _collection;

        public async static Task Insert10000Documents(List<BsonDocument> docus)
        {
            try
            {
                var collection2 = database.GetCollection<BsonDocument>("XinChengUser");
                await collection2.InsertManyAsync(docus);
            }
            catch (Exception ex)
            {
                _client = null;
            }

        }
        public async static Task Insert10000DocumentsNoMobile(List<BsonDocument> docus)
        {
            try
            {
                var collection2 = database.GetCollection<BsonDocument>("XinChengUser1");
                await collection2.InsertManyAsync(docus);
            }
            catch (Exception ex)
            {
                _client = null;
            }
        }

        public static List<Mall_CRM> GetMallIDList(long groupid)
        {
            //MongoCollectionSettings setting = new MongoCollectionSettings() {  };
            var malldb = database.GetCollection<Mall_CRM>("Mall");
            var malllist = malldb.Find(t => t.SubGroupID == groupid).ToList();
            return malllist;
        }

        public static MallCard_CRM GetMallCard(long uid)
        {
            try
            {
                var mallcarddb = database.GetCollection<MallCard_CRM>("MallCard");
                var mallcard = mallcarddb.Find(t => t.SubGroupID == 4 && t.UserID == uid && t.IsBindUser == true).ToList().FirstOrDefault();//(await mallcarddb.FindAsync(t => t.SubGroupID == 4)).ToList();
                return mallcard;
            }
            catch (Exception ex)
            {
                //Console.WriteLine(id);
                Console.WriteLine(ex.Message);
                return null;
            }
        }
        public static List<MallCard_CRM> GetMallCardList(long mallid, long id = 0)
        {
            try
            {
                var mallcarddb = database.GetCollection<MallCard_CRM>("MallCard");
                var mallcardlist = mallcarddb.Find(t => t.SubGroupID == 4 && t._id > id && t.MallID == mallid).SortBy(t => t._id).Limit(1000).ToList();//(await mallcarddb.FindAsync(t => t.SubGroupID == 4)).ToList();
                return mallcardlist;
            }
            catch (Exception ex)
            {
                Console.WriteLine(id);
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public static List<MallCard_CRM> GetMobileRepeatMallCard(long mallid = 37)
        {
            var mallcarddb = database.GetCollection<MallCard_CRM>("MallCard");
            //var projection = Builders<MallCard_CRM>.Projection.Exclude("_id").Exclude("Mobile").Exclude("CardNo").Exclude("MallID");
            //var findoptions = new FindOptions<MallCard_CRM>() { Projection = projection };
            var mallcardlist = mallcarddb.FindAsync(t => t.SubGroupID == 4 && t.MallID == mallid).Result.ToList();//(await mallcarddb.FindAsync(t => t.SubGroupID == 4)).ToList();
            if (mallcardlist != null && mallcardlist.Count > 0)
            {
                var mclgroupby = mallcardlist.GroupBy(t => new { t.Mobile, t.MallID }).Select(t => new { t.Key.Mobile, t.Key.MallID, count = t.Count() }).ToList();
                if (mclgroupby != null && mclgroupby.Count > 0)
                {
                    var mcl = mclgroupby.Where(t => t.count > 1).ToList();
                    if (mcl != null && mcl.Count > 0)
                    {
                        var mobilelist = mcl.Select(t => t.Mobile).ToList();
                        return mallcardlist.Where(t => mobilelist.Contains(t.Mobile)).ToList();
                    }
                }
            }
            return null;
        }
        public static bool UpdateCRMMallCard(long mallid, string mobile, string cardno)
        {
            var mallcarddb = database.GetCollection<MallCard_CRM>("MallCard");
            var updated = Builders<MallCard_CRM>.Update.Set("Status", -1);
            Console.WriteLine("mallid:" + mallid + "mobile" + mobile + "cardno" + cardno);
            var s = mallcarddb.UpdateManyAsync(t => t.MallID == mallid && t.Mobile == mobile && t.CardNo != cardno, updated).Result;
            return true;
        }
        public static void UpdateCRMUserAndMallCardMobile(long underlineUID, string mobile)
        {
            var mallcarddb = database.GetCollection<MallCard_CRM>("MallCard");
            var updated = Builders<MallCard_CRM>.Update.Set("Mobile", mobile);
            var s = mallcarddb.UpdateOneAsync(t => t.UserID == underlineUID, updated).Result;

            var userdb = database.GetCollection<User_CRM>("User");

            var userupdated = Builders<User_CRM>.Update.Set("Mobile", mobile);
            var s1 = userdb.UpdateOneAsync(t => t._id == underlineUID, userupdated).Result;
        }
        public static MallCard_CRM GetCRMMallCardByRefID(long mallid, long uid)
        {
            var mallcarddb = database.GetCollection<MallCard_CRM>("MallCard");
            var mc = mallcarddb.Find(t => t.MallID == mallid && t.UserID == uid).ToList();
            return mc.FirstOrDefault();
        }
        public static User_CRM GetUser(long id)
        {
            var userdb = database.GetCollection<User_CRM>("User");
            var usercrm = userdb.Find(t => t._id == id).FirstOrDefault();
            return usercrm;
        }

        public static List<MobileBI> GetMobileBIList()
        {
            var userdb = database.GetCollection<MobileBI>("MobileBI");
            var usercrm = userdb.Find(t => t.mallid > 0).ToList();
            return usercrm;
        }
    }
}
