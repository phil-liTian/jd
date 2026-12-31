using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.GeneralRepository
{
    public class PlatformBrokerageGeneralRepository : ShoppingMallBaseRepository_Mongo<PlatformBrokerageConfig, long>
    {
        /// <summary>
        /// 判断商场是否同步渠道商品
        /// </summary>
        /// <param name="groupID"></param>
        /// <param name="mallID"></param>
        /// <param name="channelID"></param>
        /// <returns></returns>
        public bool IsMallSyncByChannelID(long groupID, long mallID, long channelID)
        {

            return this.Exists(x => x.GroupID == groupID && x.MallID == mallID && x.ProductChannelID == channelID);
        }
    }
}
