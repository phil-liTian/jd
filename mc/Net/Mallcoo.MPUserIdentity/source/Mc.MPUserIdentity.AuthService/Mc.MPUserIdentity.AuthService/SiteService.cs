using Mc.MPUserIdentity.ContractModel.Backstage;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.AuthService
{
    /// <summary>
    /// 站点信息【后台调用】
    /// </summary>
    public class SiteService
    {
        #region 仓储
        /// <summary>
        /// 站点
        /// </summary>
        SiteRepo siteRep
        {
            get { return RepositoryContainer.Resolve<SiteRepo>(); }
        }
        #endregion

        #region 查询站点列表
        /// <summary>
        /// 查询站点列表
        /// </summary>
        /// <param name="param">查询参数</param>
        /// <returns></returns>
        public GetSiteListModel GetSiteList(GetSiteListParam param)
        {
            GetSiteListModel model = new GetSiteListModel();
            var tupleItem = siteRep.SearchSiteList(name: param.Name, status: param.Status, isSearchAll: param.IsSearchAll, pageIndex: param.PageIndex, pageSize: param.PageSize);
            model.SiteCount = tupleItem.Item2;
            var siteList = new List<GetSiteModel>();
            if (tupleItem.Item2 > 0)
            {
                GetSiteModel siteModel;
                foreach (var item in tupleItem.Item1)
                {
                    siteModel = new GetSiteModel();
                    siteModel.DomainName = item.DomainName;
                    siteModel.ID = item.ID;
                    siteModel.Name = item.Name;
                    siteModel.UpdateTime = item.UpdateTime;
                    siteModel.Updator = item.Updator;
                    siteList.Add(siteModel);
                }
            }

            model.SiteList = siteList;

            return model;
        }

        #endregion

        #region 删除

        //public bool DelSite(DelSiteParam param)
        //{

        //}

        #endregion

    }
}
