using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.AppStore.Code;
using Raven.Rpc.IContractModel;

namespace Mc.AppStore.ClientApp.Service.ContractModel
{
	/// <summary>
	/// 
	/// </summary>
	public class PluginListModelRequest: RequestModel
	{

        /// <summary>
		/// 插件名称
		/// </summary>	
		public string pluginName { get; set; }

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
    /// <summary>
    /// 
    /// </summary>
    public class PluginListModelResponse : ResponseModel<GetPluginModel>
    {

    }
    /// <summary>
    /// 
    /// </summary>
    public class GetPluginModel 
    {
        /// <summary>
        /// 总数量
        /// </summary>
        public long Count { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public List<PluginResponseModel> PluginList { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
	public class PluginResponseModel
	{
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 插件名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 插件序列号
        /// </summary>
        public string SerialNo { get; set; }

        /// <summary>
        /// 插件URL
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 应用体验URL
        /// </summary>
        public string CUrl { get; set; }

        /// <summary>
        /// 是否体验二维码(废弃)
        /// </summary>
        public bool IsExperienceQRCode { get; set; }

        /// <summary>
        /// 体验类型 0|无 1|H5 2|小程序
        /// </summary>
        public ExperienceType ExperienceType { get; set; }

        /// <summary>
        /// 小程序类型 1|猫酷 2|第三方 
        /// </summary>
        public AppletType AppletType { get; set; }

        /// <summary>
        /// 小程序AppID
        /// </summary>
        public string AppletsAppID { get; set; }

        /// <summary>
        /// 小程序原始账号ID
        /// </summary>
        public string AppletsAccountID { get; set; }

        /// <summary>
        /// 小程序页面路径
        /// </summary>
        public string AppletsUrl { get; set; }

        /// <summary>
        /// 插件配图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 插件简介
        /// </summary>
        public string Introduction { get; set; }

        /// <summary>
        /// 插件详细描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }

    }
}
