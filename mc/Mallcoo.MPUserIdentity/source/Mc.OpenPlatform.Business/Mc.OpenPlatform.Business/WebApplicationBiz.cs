using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository;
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
    /// Web应用表
    /// </summary>
    public class WebApplicationBiz
    {
        /// <summary>
        /// Web应用表仓储
        /// </summary>
        private WebApplicationRepo entityRep { get { return RepositoryContainer.Resolve<WebApplicationRepo>(); } }

        /// <summary>
        /// 通过Web应用ID查询Web应用信息
        /// </summary>
        /// <param name="ID">应用ID</param>
        /// <returns></returns>
        public WebApplication GetById(long ID)
        {
            return entityRep.Get(ID);
        }

        /// <summary>
        /// 通过AppId查询Web应用信息
        /// </summary>
        /// <param name="AppId">AppId</param>
        /// <param name="SiteID">站点ID(1:CMS后台，2:Lapp前端)</param>
        /// <returns></returns>
        public WebApplication GetByAppId(string AppId, int SiteID = 1)
        {
            List<IMongoQuery> queryList = new List<IMongoQuery>();
            //queryList.Add(Query.EQ(nameof(WebApplication.AppId), AppId));
            //queryList.Add(Query.EQ(nameof(WebApplication.SiteID), SiteID));
            queryList.Add(Query.EQ("AppId", AppId));
            queryList.Add(Query.EQ("SiteID", SiteID));
            return entityRep.Get(Query.And(queryList.ToArray()));
        }

        /// <summary>
        /// 新增Web应用
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public WebApplication Add(WebApplication entity)
        {
            return entityRep.Insert(entity);
        }
    }
}
