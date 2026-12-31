using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class SetQrCodeRequest
    {
        public List<SetQrCodeEntity> AppArray { get; set; }
        public List<QrCodeUrlModel> CodeArray { get; set; }
    }

    public class QrCodeUrlModel
    {
        /// <summary>
        /// 二维码规则
        /// </summary>
        public string UrlParam { get; set; }

        public long MallId { get; set; }

        /// <summary>
        /// 业务Id
        /// </summary>
        public string BusinessId { get; set; }
    }



    public class SetQrCodeEntity
    {
        /// <summary>
        /// 小程序的appid
        /// </summary>
        public long MiniAppId { get; set; }

        /// <summary>
        /// 小程序AppId
        /// </summary>
        public string AppId { get; set; }
    }
}