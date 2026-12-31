using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 微信素材模板
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WeixinArticleTemplate : BaseCommonEntity
    {
        /// <summary>
        /// 多图文列表
        /// </summary>
        public List<WeixinArticle> ArticleList { get; set; }
        /// <summary>
        /// 是否手动新增（posbox业务在项目版中使用）
        /// </summary>
        public bool IsMT { get; set; }

        #region 同步到微信公众号的图文
        /// <summary>
        /// 本图文对应的微信图文mediaID，上传图文到微信时返回mediaID，可有于群发图文消息
        /// 对于新版接口，此字段是发布成功后的article_id （2022/4/15）
        /// </summary>
        public string WxMediaID { get; set; }
        #endregion

        #region 微信图文草稿及发布相关字段

        /// <summary>
        /// 微信新增草稿接口返回的media_id（发布后就没有用了）
        /// </summary>
        public string DraftMediaID { get; set; }

        /// <summary>
        /// 微信图文素材发布任务的id（微信发布接口返回参数publish_id）
        /// </summary>
        public string PublishID { get; set; }

        /// <summary>
        /// 微信图文素材发布状态，0:成功, 1:发布中，2:原创失败, 3: 常规失败, 
        /// 4:平台审核不通过, 5:成功后用户删除所有文章, 6: 成功后系统封禁所有文章。
        /// -1 提交失败，这是自定义的初始状态，保存后如果还是-1，则视为发布失败的一种情况。
        /// </summary>
        public int PublishStatus { get; set; }

        /// <summary>
        /// 设置发布结果时间，一般为收到微信发布结果推送事件后进行处理
        /// </summary>
        public DateTime PublishResultTime { get; set; }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public WeixinArticleTemplate()
        {
            PublishStatus = -1;
        }
    }
}
