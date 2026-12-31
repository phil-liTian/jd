using System;
using System.Collections.Generic;
using System.Text;
using Mallcoo.AppStore.ClientAPI.ContractModel.DTO.Base;

namespace Mallcoo.AppStore.ClientAPI.ContractModel.DTO.API.V1.Param
{
	/// <summary>
	/// 
	/// </summary>
	public class PluginDetailParam : BaseParam
    {
        /// <summary>
        /// 插件ID
        /// </summary>
        public long? ID { get; set; }

        /// <summary>
        /// 插件编码
        /// </summary>
        public string SerialNo { get; set; }

    }
}
