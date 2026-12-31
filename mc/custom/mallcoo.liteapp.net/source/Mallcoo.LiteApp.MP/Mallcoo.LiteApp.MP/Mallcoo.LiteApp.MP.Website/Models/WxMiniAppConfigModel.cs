using Mallcoo.LiteApp.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class WxMiniAppConfigModel
    {
        public long ID { get; set; }

        public long MallID { get; set; }

        public string AppID { get; set; }

        public string AppSecrect { get; set; }

        public bool? IsOpenGetToken { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        public string AppScrectIsValidate { get; set; }
    }

    #region 认证文件修改
    public class UpdateWxMiniAppConfigRequest : RequestModel
    {
        public long ID { get; set; }

        public long MallID { get; set; }

        public string AppID { get; set; }

        public string AppSecrect { get; set; }

        public bool IsOpenGetToken { get; set; }
        
    }

    public class UpdateWxMiniAppConfigResponse : ResponseModel
    {

    }
    #endregion

    #region 认证文件获取
    public class GetWxMiniAppConfigRequest : RequestModel
    {
        public long ID { get; set; }
    }

    public class GetWxMiniAppConfigResponse : ResponseModel<WxMiniAppConfigModel>
    {

    }
    #endregion

    #region 认证文件列表获取
    public class GetWxMiniAppConfigListRequest : RequestModel
    {
        public long MallID { get; set; }

        public string KeyWord { get; set; }

        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }

    public class GetWxMiniAppConfigListResponse : ResponseModel<List<WxMiniAppConfigModel>>
    {
        [DataMember(Name = "totalCount")]
        public long Count { get; set; }
    }
    #endregion

    #region 认证文件删除

    public class RemoveWxMiniConfigRequest : RequestModel
    {
        public long ID { get; set; }
    }

    #endregion
}