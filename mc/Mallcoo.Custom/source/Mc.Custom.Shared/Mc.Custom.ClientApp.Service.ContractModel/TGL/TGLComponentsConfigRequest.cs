using Raven.Rpc.IContractModel;
using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    /// <summary>
    /// 前滩太古里 获取组件内容
    /// </summary>
    public class TGLComponentsConfigRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 1:Tab组件  2:探索组件  3:任务组件
        /// </summary>
        public int Type { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},type:{Type}";
        }

    }


    /// <summary>
    /// 
    /// </summary>
    public class TGLComponentsConfigModel
    {
        /// <summary>
        /// 首页 Tab 组件 内容
        /// </summary>
        public List<TabListModel> TabList { get; set; }

        /// <summary>
        /// 探索内容
        /// </summary>
        public List<ContentModel> ExploreList { get; set; }

        /// <summary>
        /// 任务内容
        /// </summary>
        public List<ContentModel> TaskList { get; set; }

    }


    /// <summary>
    /// 首页 Tab 组件 内容
    /// </summary>
    public class TabListModel
    {

        /// <summary>
        /// Tab 组件类型,tab对应名称
        /// </summary>
        public string TabName { get; set; }

        /// <summary>
        /// 组件列表内容
        /// </summary>
        public List<ContentModel> ContentList { get; set; }

    }

    /// <summary>
    /// 组件列表内容
    /// </summary>
    public class ContentModel
    {

        /// <summary>
        /// 名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 名称
        /// </summary>

        public string SubTitle { get; set; }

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
