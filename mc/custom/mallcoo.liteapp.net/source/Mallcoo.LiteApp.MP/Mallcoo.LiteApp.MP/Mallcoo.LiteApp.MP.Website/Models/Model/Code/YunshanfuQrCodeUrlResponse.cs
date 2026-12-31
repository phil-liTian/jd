using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models.Model.Code
{
    /// <summary>
    /// 云闪付普通二维码设置列表
    /// </summary>
    public class YunshanfuQrCodeUrlResponse
    {
        /// <summary>
        /// 普通二维码
        /// </summary>
        public List<string> OriginUrlList { get; set; }

        /// <summary>
        /// 第一代通用码
        /// </summary>
        public List<CommonCodeEntity> CommonCodeEntityList { get; set; }

        /// <summary>
        /// 第二代通用码
        /// </summary>
        public List<CommonCode2Entity> CommonCode2EntityList { get; set; }
    }

    public class CommonCodeEntity
    {
        public SelectWxMiniApp SelectWxMiniApp { get; set; }
        public string Url { get; set; }
    }

    public class CommonCode2Entity
    {
        public SelectWxMiniApp SelectWxMiniApp { get; set; }
        public List<string> UrlList { get; set; }
    }

    public class SelectWxMiniApp
    {
        public string MiniAppName { get; set; }
        public string AppId { get; set; }
        public long WxMiniId { get; set; }
    }
}