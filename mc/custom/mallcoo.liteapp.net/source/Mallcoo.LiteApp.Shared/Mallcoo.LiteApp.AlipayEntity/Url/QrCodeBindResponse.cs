using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.Url
{
    public class QrCodeBindResponse
    {
        public List<QrCodeBindEntity> QrCodeBinds { get; set; }
    }

    public class QrCodeBindEntity
    {
        /// <summary>
        /// 页面跳转地址
        /// </summary>
        public string RedirectPage { get; set; }

        /// <summary>
        /// 路由地址
        /// </summary>
        public string RouteUrl { get; set; }

        /// <summary>
        /// 路由规则ID
        /// </summary>
        public string RouteGroup { get; set; }

        /// <summary>
        /// 小程序APPID
        /// </summary>
        public string AppId { get; set; }
    }
}
