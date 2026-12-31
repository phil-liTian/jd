using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.Entity;
using WuYue.WeChat.Repository.Mongo;

namespace WuYue.WeChat.Repository.Custom
{
    public class WeChatAccessTokenRepo : CustomBaseRepository_Mongo<WeChatAccessToken, long>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="type">1，订阅号</param>
        /// <returns></returns>
        public async Task<WeChatAccessToken> GetAsync(long mallId, int type = 1)
        {
            return await GetAsync(o => o.MallID == mallId && o.WeChatType == type);
        }
        public async Task<string> GetAccessToken(long mallId, int type)
        {
            var entity = await GetAsync(o => o.MallID == mallId && o.WeChatType == type);
            if (entity == null || entity.ExpireTime <= DateTime.Now)
            {
                return "";
            }
            return entity.Access_Token;
        }
        public async Task Save(WeChatAccessToken entity)
        {
            if (entity.ID == 0)
            {
                entity.CreateTime = DateTime.Now;
                await InsertAsync(entity);
            }
            else
            {
                entity.LastUpdateTime = DateTime.Now;
                await UpdateOneAsync(o => o.ID == entity.ID, entity);
            }
        }

        public async Task UpdateAccessToken(WeChatAccessToken entity)
        {
            if (entity.ID == 0)
            {
                throw new ArgumentException("参数异常，ID不正确", "ID");
            }
            await UpdateOneAsync(Filter.Where(o => o.ID == entity.ID), Update.Set(o => o.Access_Token, entity.Access_Token).Set(o => o.LastUpdateTime, DateTime.Now).Set(o => o.ExpireTime, DateTime.Now.AddSeconds(7200)));
        }

        public async Task UpdateAccessToken(long mallId, string accessToken, int type = 1)
        {
            await UpdateOneAsync(Filter.Where(o => o.MallID == mallId && o.WeChatType == 1), Update.Set(o => o.Access_Token, accessToken).Set(o => o.LastUpdateTime, DateTime.Now).Set(o => o.ExpireTime, DateTime.Now.AddSeconds(7200)));
        }
    }
}
