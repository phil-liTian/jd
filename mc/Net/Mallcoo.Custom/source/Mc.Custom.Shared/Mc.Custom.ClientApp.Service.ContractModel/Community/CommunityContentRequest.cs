using Mc.Custom.Enum.Community;
using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// 获取动态详情
    /// </summary>
    public class CommunityContentRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// id
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// uid
        /// </summary>
        public long UID { get; set; } = 0;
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
    ///获取动态列表请求体
    /// </summary>
    public class CommunityContentListRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 圈子ID
        /// </summary>
        public long CircleID { get; set; } = 0;
        /// <summary>
        /// 话题ID
        /// </summary>
        public long TopicID { get; set; } = 0;

        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// uid
        /// </summary>
        public long UID { get; set; } = 0;
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 一页返回的数量
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// 当前页面展示数量
        /// </summary>
        public int CurrentSize { get; set; } = 0;
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
        /// <summary>
        /// 是否推荐
        /// </summary>
        public bool IsRecommend { get; set; } = false;

        /// <summary>
        /// 发布类型
        /// </summary>
        public CommunityContentType? Type { get; set; }
        /// <summary>
        /// 商户id
        /// </summary>
        public long ShopID { get; set; } = 0;
        /// <summary>
        ///关键字
        /// </summary>
        public string Keyword { get; set; } = "";
    }
    /// <summary>
    /// 获取动态列表返回体
    /// </summary>
    public class CommunityContentListResponse : ResponseModel<List<CommunityContentListModel>>
    {

    }
    /// <summary>
    /// 获取动态详情返回体
    /// </summary>
    public class CommunityContentResponse : ResponseModel<CommunityContentModel>
    {


    }
    /// <summary>
    /// 动态详情
    /// </summary>
    public class CommunityContentModel
    {
        /// <summary>
        /// id
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 发布ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string UserAvatar { get; set; }
        /// <summary>
        /// 圈子ID
        /// </summary>
        public long CircleID { get; set; }
        /// <summary>
        /// 圈子名称
        /// </summary>
        public string CircleName { get; set; }
        /// <summary>
        /// 话题ID
        /// </summary>
        public long TopicID { get; set; }
        /// <summary>
        /// 话题名称
        /// </summary>
        public string TopicName { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商户地址
        /// </summary>
        public string ShopPhone { get; set; }
        /// <summary>
        /// 商户地址
        /// </summary>
        public string ShopAddress { get; set; }
        /// <summary>
        /// 商户图片
        /// </summary>
        public string ShopPhoto { get; set; }
        /// <summary>
        /// 原图
        /// </summary>
        public string OriginalPhoto { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 点赞数
        /// </summary>
        public long LikeCount { get; set; }
        /// <summary>
        /// logo颜色
        /// </summary>
        public LogoColor logoColor { get; set; }
        /// <summary>
        /// 加入圈子的三个头像
        /// </summary>
        public List<string> JoinCircleUserAvatars { get; set; }
        /// <summary>
        /// 是否加入圈子
        /// </summary>
        public bool IsJoinCircle { get; set; }
        /// <summary>
        /// 是否点赞
        /// </summary>
        public bool IsLike { get; set; }
        /// <summary>
        /// 是否自己发布
        /// </summary>
        public bool IsPublish { get; set; }
        /// <summary>
        /// 发布时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 评论
        /// </summary>
        public List<CommentModel> Comments { get; set; }
        /// <summary>
        /// 评论数量
        /// </summary>
        public long CommentCount { get; set; }
        /// <summary>
        /// 带水印的图
        /// </summary>
        public string WatermarkPhoto { get; set; }

        #region  需求变更需要做的兼容，后台判断是变更需求之前的需求，还是变更需求之后的数据
        /// <summary>
        /// 是否是老数据
        /// </summary>
        public bool IsOld { get; set; }
        #endregion
        #region 增加主理人
        /// <summary>
        /// 是否是主理人发布
        /// </summary>
        public bool IsOwnerPublish { get; set; }
        /// <summary>
        /// 当前登录人是否是
        /// </summary>
        public bool IsOwner { get; set; }
        #endregion
        #region  2021-03-22  多图
        /// <summary>
        /// 图片list
        /// </summary>
        public List<string> Pictures { get; set; }
        #endregion
        #region 天环定制
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        #endregion
        /// <summary>
        /// 审核内容
        /// </summary>
        [JsonIgnore]
        public OperatorLogModel AuditInfo { get; set; }
        /// <summary>
        /// 审核备注
        /// </summary>
        public string AuditRemarks { get { return AuditInfo == null ? "" : AuditInfo.Remarks; } }

        /// <summary>
        /// 审核状态
        /// </summary>
        public AuditStatus AuditStatus { get; set; }
        /// <summary>
        /// 发布类型
        /// </summary>
        public CommunityContentType Type { get; set; }
    }
    /// <summary>
    /// 动态实体
    /// </summary>
    public class CommunityContentListModel
    {
        /// <summary>
        /// id
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string UserAvatar { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>

        public string NickName { get; set; }
        /// <summary>
        /// 点赞数
        /// </summary>
        public long LikeCount { get; set; }

        /// <summary>
        /// 圈子名称
        /// </summary>
        public string CircleName { get; set; }
        /// <summary>
        /// 话题名称
        /// </summary>
        public string TopicName { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 原图
        /// </summary>
        public string OriginalPhoto { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 是否是主理人发布
        /// </summary>
        public bool IsOwnerPublish { get; set; }
        /// <summary>
        /// 是否点赞
        /// </summary>
        public bool IsLike { get; set; }
        #region
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        #endregion

        /// <summary>
        /// 发布类型
        /// </summary>
        public CommunityContentType Type { get; set; }
    }
    /// <summary>
    /// 发布内容的请求体
    /// </summary>
    public class PublishContentRequest : RequestModel, ISearchKey
    {

        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; } = 0;
        /// <summary>
        /// uid
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; } = 0;
        /// <summary>
        /// 圈子ID
        /// </summary>
        public long CircleID { get; set; }
        /// <summary>
        /// 话题ID
        /// </summary>
        public long TopicID { get; set; } = 0;
        /// <summary>
        /// 原图
        /// </summary>
        public string OriginalPhoto { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// logo颜色
        /// </summary>
        public LogoColor logoColor { get; set; } = LogoColor.Discard;
        /// <summary>
        /// 带水印的图
        /// </summary>
        public string WatermarkPhoto { get; set; }
        #region 多张图
        /// <summary>
        /// 图片list
        /// </summary>
        public List<string> Pictures { get; set; }
        #endregion

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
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
    /// 编辑
    /// </summary>
    public class EditContentRequest : PublishContentRequest
    {
        /// <summary>
        /// 文章ID
        /// </summary>
        public long ID { get; set; }
    }
    /// <summary>
    /// 点赞的请求体
    /// </summary>
    public class LaudContentRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 内容ID
        /// </summary>
        public long  ContentID { get; set; }
        /// <summary>
        /// uid
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// true：点赞，false:去除点赞
        /// </summary>
        public bool IsLike { get; set; }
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
    /// 删除内容
    /// </summary>
    public class DelCommunityContentResquest : RequestModel, ISearchKey
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// uid
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 内容ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
}
