using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 用户token
    /// </summary>
    public class UserTokenRepo : ClientUserBaseRepository_Mongo<UserToken, string>
    {
        public async Task<UserToken> AddOrUpdateToken(UserToken token)
        {
            var update = Update.Set(x => x.UpdateTime, token.UpdateTime)
                .SetOnInsert(x => x.Token, token.Token)
                .SetOnInsert(x => x.Timeout, token.Timeout);
            var usertoken= await FindOneAndUpdateAsync(x => x.UID == token.UID && x.ProjectType == token.ProjectType, update, true);
            return usertoken;

            //if (res == null)
            //{
            //    await AddOrUpdateToken(token);
            //}
        }
    }
}
