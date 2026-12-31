using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    public class GetPageJsonRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 页面ID【可为空】
        /// </summary>
        public long? PageID { get; set; }

        public long MallID { get; set; }
        /// <summary>
        /// 平台，页面用于哪个平台，默认为微信
        /// </summary>
        public PlatForm Platform { get; set; }
        /// <summary>
        /// 页面类型，首页/个人中心等，默认为首页
        /// </summary>
        public PageType PageType { get; set; }
        /// <summary>
        /// 可不填 根据appid 查询商场的页面配置
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 是否返回默认数据【电商使用】
        /// </summary>
        public bool IsReturnDefault { get; set; } = false;

        /// <summary>
        /// 用于查询
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
        /// <summary>
        /// 构造
        /// </summary>
        public GetPageJsonRequest()
        {
            Platform = PlatForm.WeiXin;
            PageType = PageType.IndexPage;
        }
    }
}
