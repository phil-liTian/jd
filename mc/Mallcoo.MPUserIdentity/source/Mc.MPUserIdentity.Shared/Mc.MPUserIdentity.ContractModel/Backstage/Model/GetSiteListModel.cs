using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel.Backstage
{
    /// <summary>
    /// 查询站点列表返回实体
    /// </summary>
    public class GetSiteListModel
    {
        /// <summary>
        /// 站点总记录数量
        /// </summary>
        public long SiteCount { get; set; }

        /// <summary>
        /// 站点列表
        /// </summary>
        public List<GetSiteModel> SiteList { get; set; }
    }

    /// <summary>
    /// 站点查询
    /// </summary>
    public class GetSiteModel
    {
        /// <summary>
        /// 站点ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 站点名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 域名
        /// </summary>
        public string DomainName { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }

}
