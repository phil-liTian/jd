using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Business
{
    /// <summary>
    /// 站点
    /// </summary>
    public class SiteBiz
    {
        /// <summary>
        /// 站点仓储
        /// </summary>
        SiteRepo siteRep
        {
            get { return RepositoryContainer.Resolve<SiteRepo>(); }
        }

        /// <summary>
        /// 查询所有记录
        /// </summary>
        /// <returns></returns>
        public List<Site> GetSiteListAll()
        {
            return siteRep.GetList();
        }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="count">影响行数</param>
        /// <param name="name">站点名称</param>
        /// <param name="status">状态</param>
        /// <param name="isPagging">是否分页</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="PageSize">每页多少条数据</param>
        /// <returns></returns>
        public List<Site> GetSiteList(out long count, string name, Status? status, bool isPagging = true, int pageIndex = 1, int PageSize = 10)
        {
            return siteRep.GetSiteList(out count, name, status, isPagging, pageIndex, PageSize);
        }

        /// <summary>
        /// 根据IDList查询
        /// </summary>
        /// <param name="siteidList"></param>
        /// <returns></returns>
        public List<Site> GetListByIDList(List<int> siteidList)
        {
            return siteRep.GetListByIDList(siteidList:siteidList);
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="siteID">站点ID</param>
        /// <returns></returns>
        public Site GetByID(long siteID)
        {
            return siteRep.Get(siteID);
        }

         /// <summary>
        /// 判断名称是否重复 
        /// </summary>
        /// <param name="siteId">排除ID</param>
        /// <param name="siteName">站点名称</param>
        /// <returns>ture:重复 False:不重复</returns>
        public bool SiteDeclare(long? siteId, string siteName)
        {
            return siteRep.SiteDeclare(siteId, siteName);
        }

        /// <summary>
        /// 修改站点信息
        /// </summary>
        /// <param name="siteid">站点ID</param>
        /// <param name="siteName">站点名称</param>
        /// <param name="domainName">站点域名</param>
        /// <param name="status">状态</param>
        /// <param name="updator">修改人</param>
        /// <param name="updatorID">修改人ID</param>
        public void SiteModify(long siteid, string siteName, string domainName, Status status, string updator, long updatorID)
        {
            siteRep.SiteModify(siteid:siteid,siteName:siteName,domainName:domainName, status:status, updator:updator, updatorID:updatorID);
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="siteModel"></param>
        public void SiteAdd(Site siteModel)
        {
            siteRep.Insert(siteModel);
        }

        /// <summary>
        /// 判断站点名称是否存在
        /// </summary>
        /// <param name="name">名称</param>
        /// <param name="status">状态</param>
        /// <returns></returns>
        public bool IsExist(string name, Status status)
        {
            return IsExist(name, status);
        }

    }
}
