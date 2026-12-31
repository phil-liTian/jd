using MongoDB.Driver;
using ShoppingMall.Entity.Custom.WeChat;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 加企业微信活动规则
    /// </summary>
    public class WeChatActRuleRepository : ShoppingMallCustomBaseRep_Mongo<WeChatActRule, string>
    {

        /// <summary>
        /// 判断用户是否存在
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public WeChatActRule GetByUId(long mallId, long uid) {
            return this.Get(x => x.MallID == mallId && x.UID == uid && x.Status == Mallcoo.Lib.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
