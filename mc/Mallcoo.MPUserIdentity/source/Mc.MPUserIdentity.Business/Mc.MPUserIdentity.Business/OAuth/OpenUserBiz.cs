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
    /// 存储第三方平台用户ID
    /// </summary>
    public class OpenUserBiz
    {
        /// <summary>
        /// 存储第三方平台用户ID表仓储
        /// </summary>
        private OpenUserRepo entityRep { get { return RepositoryContainer.Resolve<OpenUserRepo>(); } }

        /// <summary>
        /// 通过OpenID查询
        /// </summary>
        /// <param name="OpenId">OpenId</param>
        /// <returns></returns>
        public OpenUser Get(string OpenId)
        {
            return entityRep.Get(Query.EQ("OpenId", OpenId));
        }

        /// <summary>
        /// 通过用户ID和应用ID查询
        /// </summary>
        /// <param name="UserId">用户ID</param>
        /// <param name="WebApplicationID">应用ID</param>
        /// <returns></returns>
        public OpenUser Get(long UserId, long WebApplicationID)
        {
            List<IMongoQuery> queryList = new List<IMongoQuery>();
            queryList.Add(Query.EQ("UserID", UserId));
            queryList.Add(Query.EQ("WAID", WebApplicationID));
            return entityRep.Get(Query.And(queryList.ToArray()));
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public OpenUser Add(OpenUser entity)
        {
            return entityRep.Insert(entity);
        }
    }
}
