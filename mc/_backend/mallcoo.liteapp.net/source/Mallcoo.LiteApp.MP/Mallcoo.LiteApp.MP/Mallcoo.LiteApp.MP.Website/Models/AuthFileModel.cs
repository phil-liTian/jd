using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class AuthFileModel
    {
        /// <summary>
        /// 认证ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 小程序名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 小程序Appid
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 认证内容
        /// </summary>
        public string AuthContent { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    #region 认证文件修改
    public class UpdateAuthFileRequest : RequestModel
    {
        /// <summary>
        /// 认证ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 小程序名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 小程序Appid
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 认证内容
        /// </summary>
        public string AuthContent { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class UpdateAuthFileResponse : ResponseModel
    {

    }
    #endregion

    #region 认证文件获取
    public class GetAuthFileRequest : RequestModel
    {
        public long ID { get; set; }
    }

    public class GetAuthFileResponse : ResponseModel<AuthFileModel>
    {

    }
    #endregion

    #region 认证文件列表获取
    public class GetAuthFileListRequest : RequestModel
    {
        public long MallID { get; set; }

        public string KeyWord { get; set; }

        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }

    public class GetAuthFileListResponse : ResponseModel<List<AuthFileModel>>
    {
        [DataMember(Name = "totalCount")]
        public long Count { get; set; }
    }
    #endregion

    #region 移除认证文件

    /// <summary>
    /// 移除认证文件
    /// </summary>
    public class RemoveAuthFileRequest : RequestModel
    {
        public long ID { get; set; }
    }

    #endregion
}