using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Entity.Custom.JDAct;
using ShoppingMall.Entity.Custom.WeChat;
using MongoDB.Driver;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 京东外呼名单
    /// </summary>
    public class JDActRuleRepository : ShoppingMallCustomBaseRep_Mongo<JDActRule, string>
    {
        /// <summary>
        /// 判断用户是否存在
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public JDActRule GetByUId(long mallId, string mobile)
        {
            return this.Get(x => x.MallID == mallId && x.Mobile == mobile && x.Status == Mallcoo.Lib.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
