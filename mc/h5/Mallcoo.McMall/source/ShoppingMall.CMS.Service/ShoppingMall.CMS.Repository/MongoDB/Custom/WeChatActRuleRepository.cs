using MongoDB.Driver;
using ShoppingMall.Entity.Custom.WeChat;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 加企业微信活动规则
    /// </summary>
    public class WeChatActRuleRepository : ShoppingMallCustomBaseRep_Mongo<WeChatActRule, string>
    {
        /// <summary>
        /// 添加规则
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="mobile"></param>
        /// <param name="nickName"></param>
        /// <param name="operatorID"></param>
        /// <param name="operatorName"></param>
        public void Add(long mallId, long uid, string mobile, string nickName, long operatorID, string operatorName)
        {
            WeChatActRule entity = this.Get(x => x.MallID == mallId && x.UID == uid && x.Status == Mallcoo.Lib.Enum.Status.Normal,readPreference: ReadPreference.PrimaryPreferred);
            if (entity != null) { return; }
            entity = new WeChatActRule(mallId, uid, nickName, mobile, operatorID, operatorName);
            Insert(entity);
        }
    }
}
