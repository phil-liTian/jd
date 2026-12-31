using ShoppingMall.Entity.Custom.LaXin;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 员工拉新活动 明细
    /// </summary>
    public class StaffLaXinActItemRepository : ShoppingMallCustomBaseRep_Mongo<StaffLaXinActItem, long>
    {
        public StaffLaXinActItem GetItem(long mallId,  long uid) {
            return Get(x => x.MallID == mallId && x.UID == uid, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
        /// <summary>
        /// 根据用userid 获取绑定记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public StaffLaXinActItem GetOneByUID(long mallId, long userID) {
            return Get(x => x.MallID == mallId && x.UID == userID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
    }
}
