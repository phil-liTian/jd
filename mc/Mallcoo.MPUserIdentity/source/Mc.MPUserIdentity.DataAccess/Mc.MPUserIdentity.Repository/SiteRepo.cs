using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MPUserIdentity.Repository
{
    /// <summary>
    /// 站点仓储
    /// </summary>
    public class SiteRepo : BaseRepository_Mongo<Site, long>
    {
        #region 查询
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
            var filter = Filter.Empty;

            //条件拼接
            if (!string.IsNullOrEmpty(name))
            {
                filter = filter & Filter.Where(x => x.Name.ToLower().Contains(name.ToLower()));
            }
            if (status.HasValue)
            {
                filter = filter & Filter.Where(x => x.Status == status.Value);
            }
            var sort = Sort.Descending(x => x.ID);
            //检索分页数据
            if (isPagging)
            {
                var list = GetPageList(out count, filter, true, pageIndex, PageSize, sort);
                return list;
            }
            else
            {
                var list = GetPageList(out count, filter, false, sort: sort);
                return list;
            }
        }

        #endregion  

        /// <summary>
        /// 根据IDList查询
        /// </summary>
        /// <param name="siteidList"></param>
        /// <returns></returns>
        public List<Site> GetListByIDList(List<int> siteidList)
        {
            long count = 0;
            var filter = Filter.In(nameof(Site.ID), siteidList);
            return GetPageList(out count, filter, false);
        }

        /// <summary>
        /// 判断名称是否重复 
        /// </summary>
        /// <param name="siteId">排除ID</param>
        /// <param name="siteName">站点名称</param>
        /// <returns>ture:重复 False:不重复</returns>
        public bool SiteDeclare(long? siteId, string siteName)
        {
            if (siteId.HasValue && siteId.Value > 0)
            {
                return base.Get(x => x.Name == siteName && x.ID != siteId && x.Status == Status.Normal) != null;
            }
            else
            {
                return base.Get(x => x.Name == siteName && x.Status == Status.Normal) != null;
            }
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
        public void SiteModify(long siteid, string siteName,string domainName, Status status, string updator, long updatorID)
        {
            base.FindOneAndUpdate((x => x.ID == siteid), u => u.Set(x => x.Status, status).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, updator)
                .Set(x => x.UpdatorID, updatorID).Set(x => x.Name, siteName).Set(x => x.DomainName, domainName));
        }

        /// <summary>
        /// 判断站点名称是否存在
        /// </summary>
        /// <param name="name">名称</param>
        /// <param name="status">状态</param>
        /// <returns></returns>
        public bool IsExist(string name, Status status)
        {
            var model = base.Get(x => x.Name.Contains(name.Trim()) && x.Status == status);
            if (model != null)
                return true;
            else
                return false;
        }


    }
}
