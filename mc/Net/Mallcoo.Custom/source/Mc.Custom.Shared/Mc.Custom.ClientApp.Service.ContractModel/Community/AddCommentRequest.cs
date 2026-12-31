using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// 获取评论请求体
    /// </summary>
    public class CommentRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 内容
        /// </summary>
        public long  ContentID { get; set; }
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
    ///获取评论返回体
    /// </summary>
    public class CommentResponse : ResponseModel<List<CommentModel>>
    {
        [DataMember(Name = "c")]
        public long Count { get; set; }
    }
    /// <summary>
    /// 添加评论的请求体
    /// </summary>
    public class AddCommentRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 非必填，回复的评论ID
        /// </summary>
        public long CommentID { get; set; } = 0;
        /// <summary>
        /// 被评论的内容ID
        /// </summary>
        public long ContentID { get; set; }
        /// <summary>
        /// 评论内容
        /// </summary>
        public string Comment { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long  UID { get; set; }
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
    /// 点赞评论
    /// </summary>
    public class LaudCommentRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 评论ID
        /// </summary>
        public long CommentID { get; set; }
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
            return $"mid:{MallID},CircleID:{CommentID},UID:{UID}";
        }
    }
}


