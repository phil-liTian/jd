using Mallcoo.LiteApp.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class TemplateModel
    {
        /// <summary>
        /// 模板ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 模板描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 配置ID
        /// </summary>
        public long ConfigID { get; set; }

        /// <summary>
        /// 开放平台模板ID
        /// </summary>
        public long OP_TemplateID { get; set; }
        /// <summary>
        /// 是否稳定版本
        /// </summary>
        public bool? IsStabiity { get; set; }
        /// <summary>
        /// 版本介绍
        /// </summary>
        public string Introduce { get; set; }
        /// <summary>
        /// 是否标准版
        /// </summary>
        public bool IsStanded { get; set; }

        /// <summary>
        /// 显示是否是稳定版本
        /// </summary>
        public string IsStabilityText { get; set; }

        public DateTime? LastUpdateTime { get; set; }

        /// <summary>
        ///  更新人
        /// </summary>
        public string Updator { get; set; }

        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 小程序类型
        /// </summary>
        public MiniAppType MiniAppType { get; set; }
        /// <summary>
        /// 版本类型，定制版，标准版
        /// </summary>
        public VersionType VersionType { get; set; }
        /// <summary>
        /// 是否体验版
        /// </summary>
        public bool IsTrial { get; set; } = false;
    }

    public class UpdateTemplateRequest : RequestModel
    {
        /// <summary>
        /// 模板ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 小程序Appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 模板描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 配置ID
        /// </summary>
        public long ConfigID { get; set; }

        /// <summary>
        /// 开放平台模板ID
        /// </summary>
        public long OP_TemplateID { get; set; }
        /// <summary>
        /// 版本介绍
        /// </summary>
        public string Introduce { get; set; }

        /// <summary>
        /// 小程序类型
        /// </summary>
        public MiniAppType MiniAppType { get; set; }
        /// <summary>
        /// 版本类型，定制版，标准版
        /// </summary>
        public VersionType VersionType { get; set; }

        /// <summary>
        /// 是否体验版
        /// </summary>
        public bool IsTrial { get; set; } = false;

    }

    public class UpdateTemplateResponse : ResponseModel
    {

    }

    public class DeleteTemplateRequest : RequestModel
    {
        /// <summary>
        /// 模板ID
        /// </summary>
        public long ID { get; set; }
    }

    public class DeleteTemplateResponse : ResponseModel
    {

    }

    public class GetTemplateRequest : RequestModel
    {
        /// <summary>
        /// 模板ID
        /// </summary>
        public long ID { get; set; }
    }

    public class GetTemplateResponse : ResponseModel<TemplateModel>
    {

    }

    public class GetTemplateListRequest : RequestModel
    {
        public string Desc { get; set; }

        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        /// <summary>
        /// 是否标准版
        /// </summary>
        public bool IsStanded { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 是否稳定版本
        /// </summary>
        public bool IsStabiity { get; set; }

        public MiniAppType MiniAppType { get; set; }

    }

    public class GetTemplateListResponse : ResponseModel<List<TemplateModel>>
    {
        [DataMember(Name = "totalCount")]
        public long Count { get; set; }
    }

    /// <summary>
    /// 支付宝模板小程序列表
    /// </summary>
    public class AliDraftModel 
    {
        public string app_version { get; set; }
        public string version_description { get; set; }
        public string version_status { get; set; }
        public string create_time { get; set; }
    }

    public class DraftModel
    {
        /// <summary>
        /// 被添加为模版的时间
        /// </summary>
        public long create_time { get; set; }

        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 模版版本号，开发者自定义字段
        /// </summary>
        public string user_version { get; set; }

        /// <summary>
        /// 模版描述 开发者自定义字段
        /// </summary>
        public string user_desc { get; set; }

        /// <summary>
        /// 模版id
        /// </summary>
        public string draft_id { get; set; }

        /// <summary>
        /// 原小程序的appid
        /// </summary>
        public string source_miniprogram_appid { get; set; }

        /// <summary>
        /// 小程序名称
        /// </summary>
        public string source_miniprogram { get; set; }

        /// <summary>
        /// 开发者
        /// </summary>
        public string developer { get; set; }
    }

    public class GetDraftRequest : RequestModel
    {
        /// <summary>
        /// 草稿ID
        /// </summary>
        public string draft_id { get; set; }
    }

    public class GetDraftResponse : ResponseModel<DraftModel>
    {

    }

    public class GetDraftListRequest : RequestModel
    {
        //public string user_desc { get; set; }

        //public int PageIndex { get; set; };

        //public int PageSize { get; set; } = 10;
    }

    public class GetDraftListResponse : ResponseModel<List<DraftModel>>
    {

    }


    /// <summary>
    /// 修改模板稳定性
    /// </summary>
    public class UpdateTemplateStabilizeRequest : RequestModel
    {
        /// <summary>
        /// 模板ID
        /// </summary>
        public long ID { get; set; }
    }
    /// <summary>
    /// 修改模板稳定性返回值
    /// </summary>
    public class UpdateTemplateStabilizeResponse : ResponseModel
    {

    }
}