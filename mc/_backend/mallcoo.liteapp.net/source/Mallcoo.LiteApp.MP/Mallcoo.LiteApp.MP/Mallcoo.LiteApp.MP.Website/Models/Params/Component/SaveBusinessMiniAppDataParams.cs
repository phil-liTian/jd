using Mallcoo.LiteApp.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models.Params.Component
{
    public class SaveBusinessMiniAppDataParams
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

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