using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace Mc.AppStore.ClientApp.Service.ContractModel
{
	public class BasicConfigModel
	{
        /// <summary>
        /// ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 购买提示语
        /// </summary>
        public string BuyToolTip { get; set; }

        /// <summary>
        /// 插件类型
        /// </summary>
        public List<PluginTypeResponseModel> PluginTypeList { get; set; }
    }


    /// <summary>
    /// 插件类型
    /// </summary>
    public class PluginTypeResponseModel
    {
        /// <summary>
        /// 编号ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 父
        /// </summary>
        public string ParentID { get; set; }


    }

    public class BasicConfigRequest : RequestModel 
    { 
    }

    /// <summary>
    /// 列表
    /// </summary>
    public class BasicConfigResponse : ResponseModel<BasicConfigModel>
    {

    }
}
