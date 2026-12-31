using Mallcoo.LiteApp.MP.Models;
using Raven.Rpc.IContractModel;
using System.Runtime.Serialization;

namespace Mallcoo.LiteApp.MP.Website.Models
{
    public class JdMiniAppConfigModel
    {
        public long ID { get; set; }

        public long MallID { get; set; }

        public string AppID { get; set; }

        public string AppSecrect { get; set; }
        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }

    #region 认证文件修改
    public class UpdateJdMiniAppConfigRequest : RequestModel
    {
        public long ID { get; set; }

        public long MallID { get; set; }

        public string AppID { get; set; }

        public string AppSecrect { get; set; }
    }

    public class UpdateJdMiniAppConfigResponse : ResponseModel
    {

    }
    #endregion

    #region 认证文件获取
    public class GetJdMiniAppConfigRequest : RequestModel
    {
        public long ID { get; set; }
    }

    public class GetJdMiniAppConfigResponse : MP.Models.ResponseModel<JdMiniAppConfigModel>
    {

    }
    #endregion

    #region 认证文件列表获取
    public class GetJdMiniAppConfigListRequest : RequestModel
    {
        public long MallID { get; set; }

        public string KeyWord { get; set; }

        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }

    public class GetJdMiniAppConfigListResponse : MP.Models.ResponseModel<List<JdMiniAppConfigModel>>
    {
        [DataMember(Name = "totalCount")]
        public long Count { get; set; }
    }
    #endregion

    #region 认证文件删除

    public class RemoveJdMiniAppConfigRequest : RequestModel
    {
        public long ID { get; set; }
    }

    #endregion
}
