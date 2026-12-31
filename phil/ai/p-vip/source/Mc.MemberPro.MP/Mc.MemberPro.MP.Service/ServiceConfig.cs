using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.MP.Service
{
    /// <summary>
    /// service层配置信息
    /// </summary>
    public class ServiceConfig
    {
        /// <summary>
        /// 文件上传基础路径
        /// </summary>
        public static string Site_Upload { get; set; }

        /// <summary>
        /// 文件服务器的目录Key
        /// </summary>
        public static string UploadBaseKey { get; set; }

        /// <summary>
        /// 每次导出数据到Excel的数量限制
        /// </summary>
        public static int Export_MaxCount { get; set; }

        /// <summary>
        /// 总共导出数据到Excel的数量限制
        /// </summary>
        public static int Export_AllMaxCount { get; set; }
    }
}
