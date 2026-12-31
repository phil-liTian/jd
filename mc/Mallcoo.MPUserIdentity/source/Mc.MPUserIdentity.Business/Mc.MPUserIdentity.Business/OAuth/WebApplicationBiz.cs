using Mc.MPUserIdentity.OAuthEntity;
using Mc.MPUserIdentity.Repository;
using Mc.MPUserIdentity.Repository.OAuth;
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
        /// <param name="ID"></param>
        /// <returns></returns>
        public WebApplication GetById(long ID)
        {
            return entityRep.Get(ID);
        }

        /// <summary>
        /// 通过AppId查询Web应用信息
        /// </summary>
        /// <param name="AppId">AppId</param>
        /// <returns></returns>
        public WebApplication GetByAppId(string AppId) 
        {
            return entityRep.Get(Query.EQ("AppId", AppId));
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
