using Mallcoo.LiteApp.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel
{
    /// <summary>
    /// 获取默认小程序
    /// </summary>
    public class GetBusinessDefaultAppModel
    {
        /// <summary>
        /// 小程序ID
        /// </summary>
        public long MiniId { get; set; }

        /// <summary>
        /// 使用环境
        /// </summary>
        public UseEnvironmentType UseEnvironmentType { get; set; }

        /// <summary>
        /// 小程序的appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 小程序的名称
        /// </summary>
        public string Name { get; set; }
    }
}
