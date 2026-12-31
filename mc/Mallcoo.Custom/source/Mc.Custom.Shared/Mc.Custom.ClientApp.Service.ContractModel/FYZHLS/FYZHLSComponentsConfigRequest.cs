using Mc.Custom.Enum.Common;
using Raven.Rpc.IContractModel;
using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.FYZHLS
{
    /// <summary>
    /// 复豫智慧零售 获取组件内容
    /// </summary>
    public class FYZHLSComponentsConfigRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 1:banner  2:双图 
        /// </summary>
        public int Type { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},type:{Type}";
        }

    }

    /// <summary>
    /// 首页 Tab 组件 内容
    /// </summary>
    public class FYZHLSComponentsConfigModel
    {
        /// <summary>
        /// 首页配置组件模块类型
        /// </summary>
        public ComponentsModelType ModelType { get; set; }

        /// <summary>
        /// 图片链接
        /// </summary>
        public string ImageUrl { get; set; }

        /// <summary>
        /// 跳转链接
        /// </summary>
        public string JumpUrl { get; set; }
        /// <summary>
        /// 系统功能组件-功能名
        /// </summary>
        public string JumpUrlTitle { get; set; }
        /// <summary>
        /// 系统功能组件-res
        /// </summary>
        public string JumpUrlRes { get; set; }




    }


}
