using System;
using System.Collections.Generic;
using System.Text;
using Mallcoo.AppStore.ClientAPI.ContractModel.DTO.Base;

namespace Mallcoo.AppStore.ClientAPI.ContractModel.DTO.API.V1.Param
{
	/// <summary>
	/// 
	/// </summary>
	public class PluginListModelParam : BaseParam
    {
		/// <summary>
		/// 一级分类ID
		/// </summary>	
		public string pluginTypeID { get; set; }

		/// <summary>
		/// 二级级分类ID
		/// </summary>	
		public string SubPluginTypeID { get; set; }

		/// <summary>
		/// 是否是热门推荐
		/// </summary>
		public bool IsHotPlugin { get; set; } = false;

		/// <summary>
		/// 页数
		/// </summary>	
		public int pageIndex { get; set; } = 1;

		/// <summary>
		/// 每页条数
		/// </summary>	
		public int pageSize { get; set; } = 10;
	}
}
