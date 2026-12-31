using Mallcoo.LiteApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models.Model
{
    public class QRCodeConfigPageModel
    {
        public Pager<QRCodeConfigPageEntity> QRCodeConfigs { get; set; }
    }

    public class QRCodeConfigPageEntity
    {
        /// <summary>
        /// 业务名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 二维码规则
        /// </summary>
        public string UrlParam { get; set; }

        public bool IsSeted { get; set; }

        /// <summary>
        /// 是否APP级别
        /// </summary>
        public bool IsAppLevel { get; set; }

        /// <summary>
        /// ID
        /// </summary>
        public string BusinessId { get; set; }
    }
}