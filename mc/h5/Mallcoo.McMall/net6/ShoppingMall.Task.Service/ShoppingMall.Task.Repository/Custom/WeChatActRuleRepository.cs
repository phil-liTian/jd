using Mc.Mall.Enum;
using ShoppingMall.Entity.Custom.WeChat;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.Task.Repository.Custom
{
    /// <summary>
    /// 加企业微信活动规则
    /// </summary>
    public class WeChatActRuleRepository : ShoppingMallCustomBaseRep_Mongo<WeChatActRule, string>
    {
        /// <summary>
        /// 获取活动信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public WeChatActRule GetByUID(long mallId, long uid) {
            return this.Get(x => x.MallID == mallId && x.UID == uid && x.Status == Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
    }
}
