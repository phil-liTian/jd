using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.XTD;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.XTD
{
    public class WeixinMiniUserRepo : CustomBaseRepository_Mongo<WeixinMiniUser, long>
    {
        /// <summary>
        /// appId,openId
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<WeixinMiniUser> GetUser(string appId, string openId)
        {
            return await base.GetAsync(Filter.Where(x => x.AppId == appId && x.OpenId == openId));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task Insert(WeixinMiniUser user)
        {
            await base.InsertAsync(user);
        }
        /// <summary>
        /// 更新UID
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task UpdateUID(WeixinMiniUser user)
        {
            await base.FindOneAndUpdateAsync(Filter.Where(x => x.AppId == user.AppId && x.OpenId == user.OpenId), Builders<WeixinMiniUser>.Update.Set(x=>x.UID,user.UID));
        }
    }
}
