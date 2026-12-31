using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using System.Collections.Generic;

namespace Mc.MPUserIdentity.Business.OAuth
{
    /// <summary>
    /// 开放平台关联用户信息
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
            //return entityRep.Get(Query.EQ(nameof(OpenUser.OpenId), OpenId));
            return entityRep.Get(Query.EQ("OpenId", OpenId));
        }

        /// <summary>
        /// 通过用户ID和应用ID查询
        /// </summary>
        /// <param name="UserID">用户ID</param>
        /// <param name="WAID">应用ID</param>
        /// <param name="SiteID">站点ID(1:CMS后台，2:Lapp前端)</param>
        /// <returns></returns>
        public OpenUser Get(long UserID, long WAID, int SiteID = 1)
        {
            List<IMongoQuery> queryList = new List<IMongoQuery>();
            //queryList.Add(Query.EQ(nameof(OpenUser.UserID), UserID));
            //queryList.Add(Query.EQ(nameof(OpenUser.WAID), WAID));
            queryList.Add(Query.EQ("UserID", UserID));
            queryList.Add(Query.EQ("WAID", WAID));
            queryList.Add(Query.EQ("SiteID", SiteID));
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
