using Mallcoo.LiteApp.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models.Params.Component
{
    /// <summary>
    /// 批量设置业务小程序配置
    /// </summary>
    public class SaveBusinessMiniAppDataListParams
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public List<long> MallIdList { get; set; }

        /// <summary>
        /// 使用环境
        /// </summary>
        public UseEnvironmentType UseEnvironmentType { get; set; }

        /// <summary>
        /// 业务
        /// </summary>
        public CommonCodeBussiness CommonCodeBussiness { get; set; }

        /// <summary>
        /// 小程序appid
        /// </summary>
        public long MiniId { get; set; }
    }
}