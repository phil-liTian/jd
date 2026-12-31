using Mallcoo.LiteApp.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class GetTemplateListRequest : RequestModel
    {
        public string Desc { get; set; }

        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        /// <summary>
        /// 是否标准版
        /// </summary>
        public bool IsStanded { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 是否稳定版本
        /// </summary>
        public bool IsStabiity { get; set; }

        public MiniAppType MiniAppType { get; set; }
    }
}
