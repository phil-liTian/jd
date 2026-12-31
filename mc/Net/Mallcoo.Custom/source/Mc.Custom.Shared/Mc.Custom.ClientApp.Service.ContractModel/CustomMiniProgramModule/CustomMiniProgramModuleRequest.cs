using Mc.Custom.Enum.CustomMiniProgramModule;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Mc.Custom.ClientApp.Service.ContractModel.CustomMiniProgramModule
{
    public class CustomMiniProgramModuleRequest : RequestModel
    {
        public long MallID { get; set; }
        /// <summary>
        /// 模块名称
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public CustomMiniProgramModuleNameEnum Name { get; set; }
        /// <summary>
        /// 页面
        /// </summary>
        public string Page { get; set; }
        /// <summary>
        /// 项目ID
        /// </summary>
        public long ItemID { get; set; }
    }
}
