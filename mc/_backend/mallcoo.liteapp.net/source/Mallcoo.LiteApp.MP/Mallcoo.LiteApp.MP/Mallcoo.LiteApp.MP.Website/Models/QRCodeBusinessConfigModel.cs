using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class QRCodeBusinessConfigModel
    {
        /// <summary>
        /// 
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 业务名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 二维码规则
        /// </summary>
        public string UrlParam { get; set; }

        /// <summary>
        /// 是否APP级别
        /// </summary>
        public bool IsAppLevel { get; set; }
    }



    #region 移除二维码域名配置规则

    /// <summary>
    /// 移除认证文件
    /// </summary>
    public class DeleteQRCodeConfigReqest : RequestModel
    {
        public string ID { get; set; }
    }


    public class DeleteQRCodeConfigResponse : ResponseModel
    {

    }
    #endregion


    #region 编辑二维码域名配置

    public class UpdateQRCodeConfigRequest : RequestModel
    {
        public string ID { get; set; }

        /// <summary>
        /// 业务名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 二维码规则
        /// </summary>
        public string UrlParam { get; set; }

        /// <summary>
        /// 是否APP级别
        /// </summary>
        public bool IsAppLevel { get; set; }
    }

    #endregion
    #region 获取二维码域名配置

    public class GetQRCodeConfigRequest : RequestModel
    {
        public string ID { get; set; }
    }


    public class GetQRCodeConfigResponse : ResponseModel<QRCodeBusinessConfigModel>
    {

    }

    public class GetQRCodeConfigListResponse : ResponseModel<List<QRCodeBusinessConfigModel>>
    {
        [DataMember(Name = "totalCount")]
        public long Count { get; set; }
    }
    #endregion
}