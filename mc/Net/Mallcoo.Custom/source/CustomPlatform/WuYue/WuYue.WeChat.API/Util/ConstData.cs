using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WuYue.WeChat.API.Util
{
    public class ConstData
    {
        /// <summary>
        /// Redis键前缀，OSS下载用
        /// </summary>
        public const string RedisKey_OssFile = "wuyuewechat_oss_";
        /// <summary>
        /// 导出文件的临时文件夹
        /// </summary>
        public const string ExportTempFolder = "~/Temp/Export/";
        /// <summary>
        /// 下载文件的临时文件夹
        /// </summary>
        public const string DownloadTempFloder = "~/Temp/Download/";
    }
}