using MongoDB.Driver;
using ShoppingMall.Entity.Custom.JDAct;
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
    /// 京东外呼 奖励推送任务
    /// </summary>
    public class JDActAddedInformTaskRepository : ShoppingMallCustomBaseRep_Mongo<JDActAddedInformTask, string>
    {
        /// <summary>
        /// 判断是否存在
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public bool IsExist(long mallId, long uid)
        {
            return this.Count(x => x.MallID == mallId && x.UID == uid, readPreference: ReadPreference.PrimaryPreferred) > 0;
        }

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        public void Add(long mallId, long uid, string nickName, string mobile)
        {
            this.Insert(new JDActAddedInformTask(mallId, uid, nickName, mobile));
        }
    }
}
