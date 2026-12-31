using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class ConfigModel
    {
        /// <summary>
        /// 配置ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 配置文件内容
        /// </summary>
        public string ExtJson { get; set; }

        /// <summary>
        /// 从配置文件中抓取的自定义参数
        /// </summary>
        public string Params { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime LastUpdateTime { get; set; }
    }

    #region 配置文件新增
    public class AddConfigRequest : RequestModel
    {
        // <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 配置文件内容
        /// </summary>
        public string ExtJson { get; set; }

        /// <summary>
        /// 从配置文件中抓取的自定义参数
        /// </summary>
        public string Params { get; set; }
    }

    public class AddConfigResponse : ResponseModel
    {

    }
    #endregion

    #region 配置文件修改
    public class UpdateConfigRequest : RequestModel
    {
        /// <summary>
        /// 配置ID
        /// </summary>
        public long ID { get; set; }

        // <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 配置文件内容
        /// </summary>
        public string ExtJson { get; set; }

        /// <summary>
        /// 从配置文件中抓取的自定义参数
        /// </summary>
        public string Params { get; set; }
    }

    public class UpdateConfigResponse : ResponseModel
    {

    }
    #endregion

    #region 配置文件获取
    public class GetConfigRequest : RequestModel
    {
        public long ID { get; set; }
    }

    public class GetConfigResponse : ResponseModel<ConfigModel>
    {

    }
    #endregion

    #region 配置文件列表获取
    public class GetConfigListRequest : RequestModel
    {
        public string Desc { get; set; }

        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }

    public class GetConfigListResponse : ResponseModel<List<ConfigModel>>
    {
        [DataMember(Name = "totalCount")]
        public long Count { get; set; }
    }
    #endregion

    #region 配置文件删除
    public class DeleteConfigRequest : RequestModel
    {
        public long ID { get; set; }
    }

    public class DeleteConfigResponse : ResponseModel
    {

    }
    #endregion

}