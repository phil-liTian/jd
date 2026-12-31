using Mallcoo.LiteApp.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class GetTemplateListResponse
    {
        public long Count { get; set; }
        public List<TemplateModel> Templates { get; set; }
    }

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

        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 小程序类型
        /// </summary>
        public MiniAppType MiniAppType { get; set; }

    }
}
