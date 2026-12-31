using Mc.Custom.Enum.TGL;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.TGL
{
    /// <summary>
    /// 太古里小程序定制组件配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TGLComponentsConfig:LBaseMPEntity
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
        /// 首页配置组件模块类型
        /// </summary>
        public ComponentsModelType ModelType { get; set; }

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
