using System;
using System.Collections.Generic;
using System.Text;
using Mallcoo.AppStore.ClientAPI.Code;

namespace Mallcoo.AppStore.ClientAPI.ContractModel.DTO.API.V1.Model
{
    /// <summary>
    /// 插件
    /// </summary>
    public class PluginModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 插件名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 插件序列号
        /// </summary>
        public string SerialNo { get; set; }

        /// <summary>
        /// 插件URL
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 应用体验URL
        /// </summary>
        public string CUrl { get; set; }

        /// <summary>
        /// 是否体验二维码(废弃)
        /// </summary>
        public bool IsExperienceQRCode { get; set; }

        /// <summary>
        /// 体验类型 
        /// </summary>
        public ExperienceType ExperienceType { get; set; }

        /// <summary>
        /// 小程序类型 1|猫酷 2|第三方 
        /// </summary>
        public AppletType AppletType { get; set; }

        /// <summary>
        /// 小程序AppID
        /// </summary>
        public string AppletsAppID { get; set; }

        /// <summary>
        /// 小程序原始账号ID
        /// </summary>
        public string AppletsAccountID { get; set; }

        /// <summary>
        /// 小程序页面路径
        /// </summary>
        public string AppletsUrl { get; set; }

        /// <summary>
        /// 插件配图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 插件简介
        /// </summary>
        public string Introduction { get; set; }

        /// <summary>
        /// 插件详细描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
    }
}
