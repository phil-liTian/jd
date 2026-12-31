using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// 获取社群广场首页配置
    /// </summary>
    public class CommunityConfigRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
    /// <summary>
    /// 返回社群广场首页配置
    /// </summary>
    public class CommunityConfigResponse : ResponseModel<CommunityConfigModel>
    {


    }
    /// <summary>
    /// 社群广场首页配置
    /// </summary>
    public class CommunityConfigModel
    {
        /// <summary>
        /// banner
        /// </summary>
        public List<BannerModel> BannerList { get; set; }
        /// <summary>
        ///话题
        /// </summary>
        public List<TopicItem> TopicList { get; set; }
        /// <summary>
        /// 发布按钮名称
        /// </summary>
        public string PublishBtnPhoto { get; set; }
        /// <summary>
        /// 是否展示发布按钮
        /// </summary>
        public bool IsShowPublishBtn { get; set; } = false;
        /// <summary>
        /// 分享内容  暂时只是首页分享
        /// </summary>
        public ShareContentModel ShareContent { get; set; }
        /// <summary>
        /// 是否展示热门话题
        /// </summary>
        public bool IsShowHotTopic { get; set; } = false;
        /// <summary>
        /// 热门话题内容
        /// </summary>
        public HotTopicModel HotTopic { get; set; }

        /// <summary>
        /// 文章是否需要人工审核
        /// </summary>
        public bool IsNeedAuditContent { get; set; } = false;
        /// <summary>
        /// 评论是否需要人工审核
        /// </summary>
        public bool IsNeedAuditComment { get; set; } = false;
        /// <summary>
        /// 社群介绍
        /// </summary>
        public string Introduction { get; set; }
        /// <summary>
        /// 是否展示我的赞
        /// </summary>
        public bool IsShowUserLike { get; set; } = false;
    }
    /// <summary>
    /// 热门话题
    /// </summary>
    public class HotTopicModel
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        public List<BannerModel> Content { get; set; }
    }
    /// <summary>
    /// 话题
    /// </summary>
    public class TopicItem
    {
        /// <summary>
        /// 话题ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 话题名称
        /// </summary>
        public string Name { get; set; }

    }
    /// <summary>
    ///获取Aha!一下的图标
    /// </summary>
    public class BtnIconRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
    /// <summary>
    /// 首页分享
    /// </summary>
    public class ShareContentModel
    {
        /// <summary>
        /// 转发图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 转发标题
        /// </summary>
        public string Title { get; set; }
    }
    /// <summary>
    /// 社群发布按钮配置
    /// </summary>
    public class BtnConfigModel
    {
        /// <summary>
        /// 发布按钮图标
        /// </summary>
        public string PublishBtnPhoto { get; set; }
        /// <summary>
        /// 是否展示发布按钮
        /// </summary>
        public bool IsShowPublishBtn { get; set; } = true;

    }
}
