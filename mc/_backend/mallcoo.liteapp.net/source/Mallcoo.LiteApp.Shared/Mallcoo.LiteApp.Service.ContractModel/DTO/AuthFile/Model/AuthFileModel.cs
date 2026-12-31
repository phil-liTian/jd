using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    /// <summary>
    /// 认证文件实体
    /// </summary>
    public class AuthFileModel
    {
        /// <summary>
        /// 认证ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 小程序名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 小程序Appid
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 认证内容
        /// </summary>
        public string AuthContent { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}
