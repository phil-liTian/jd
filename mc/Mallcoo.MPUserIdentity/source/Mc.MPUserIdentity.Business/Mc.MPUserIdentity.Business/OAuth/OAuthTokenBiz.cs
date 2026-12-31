using Mc.MPUserIdentity.OAuthEntity;
using Mc.MPUserIdentity.Repository;
using Mc.MPUserIdentity.Repository.OAuth;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Business.OAuth
{
    /// <summary>
    /// 令牌表
    /// </summary>
    public class OAuthTokenBiz
    {
        /// <summary>
        /// 令牌表仓储
        /// </summary>
        private OAuthTokenRepo entityRep { get { return RepositoryContainer.Resolve<OAuthTokenRepo>(); } }

        /// <summary>
        /// 通过Token查询
        /// </summary>
        /// <param name="Token">Token</param>
        /// <returns></returns>
        public OAuthToken Get(string Token)
        {
            return entityRep.Get(Query.EQ("Token", Token));
        }

        /// <summary>
        /// 通过用户ID和应用ID查询
        /// </summary>
        /// <param name="UserId">用户ID</param>
        /// <param name="WebApplicationID">应用ID</param>
        /// <returns></returns>
        public OAuthToken Get(long UserId, long WebApplicationID)
        {
            List<IMongoQuery> queryList = new List<IMongoQuery>();
            queryList.Add(Query.EQ("UserID", UserId));
            queryList.Add(Query.EQ("WAID", WebApplicationID));
            return entityRep.Get(Query.And(queryList.ToArray()));
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity">令牌表实体</param>
        /// <returns></returns>
        public OAuthToken Add(OAuthToken entity)
        {
            return entityRep.Insert(entity);
        }

        /// <summary>
        /// 重建Token
        /// </summary>
        /// <param name="Token">Token</param>
        /// <returns></returns>
        public string Rebuilding(string Token)
        {
            DateTime time = DateTime.Now;
            string _token = Guid.NewGuid().ToString("N");
            var Update = Update<OAuthToken>.Set(p => p.UpdateTime, time).Set(p => p.CreateTime, time).Set(p => p.Token, _token);
            entityRep.Update(Query<OAuthToken>.Where(p => p.Token == Token), Update);
            return _token;
        }
    }
}
