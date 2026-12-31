using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class ProjectAppModel
    {
        /// <summary>
        /// ProjectConfig id 集团商场
        /// </summary>
        public long ProjectConfigID { get; set; }
        /// <summary>
        /// 商场ID列表
        /// </summary>
        public List<long> MallIDList { get; set; }
        /// <summary>
        /// App 分享标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// App 分享描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// App 分享图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// App 分享URL
        /// </summary>
        public string ShareUrl { get; set; }
    }

    public class GetProjectAppRequest : RequestModel
    {
        /// <summary>
        /// ProjectApp ID 
        /// </summary>
        public long ProjectAppID { get; set; }

        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
    }

    public class GetProjectAppResponse : ResponseModel<ProjectAppModel> { }

    #region APP 分享
    public class AppShareModel
    {
        /// <summary>
        /// App 分享标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// App 分享描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// App 分享图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// App 分享URL
        /// </summary>
        public string ShareUrl { get; set; }
    }

    public class GetAppShareRequest : RequestModel
    {
        /// <summary>
        /// ProjectApp ID 
        /// </summary>
        public long appId { get; set; }
    }

    public class GetAppShareResponse : ResponseModel<AppShareModel> { }
    #endregion
}
