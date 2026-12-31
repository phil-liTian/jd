using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 评论
    /// </summary>
    public class CommentModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 评论人猫酷号
        /// </summary>
        public long UID;

        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName;

        /// <summary>
        /// 头像
        /// </summary>
        public string UserAvatar;

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID;

        /// <summary>
        /// 评论类别
        /// </summary>
        public int CommentType;

        /// <summary>
        /// 关联ID
        /// </summary>
        public long? RID;

        /// <summary>
        ///评论内容
        /// </summary>
        public string Content;

        /// <summary>
        ///相关照片
        /// </summary>
        public string Photo;

        /// <summary>
        ///评论时间
        /// </summary>
        public DateTime CommentTime;

        /// <summary>
        ///状态
        /// </summary>
        public int Status;

        /// <summary>
        ///是否已回复
        /// </summary>
        public bool IsReply;

        /// <summary>
        ///回复内容
        /// </summary>
        public string ReplyContent;

        /// <summary>
        ///回复人ID
        /// </summary>
        public long ReplyUserID;

        /// <summary>
        ///回复时间
        /// </summary>
        public DateTime? ReplyTime;

    }

    #region 获取详情
    /// <summary>
    /// 获取详情参数
    /// </summary>
    public class GetCommentRequest : RequestModel
    {
        public long ID { get; set; }
    }

    /// <summary>
    /// 获取详情结果
    /// </summary>
    public class GetCommentResponse : ResponseModel<CommentModel>
    {

    }
    #endregion

    #region 获取列表
    /// <summary>
    /// 获取列表参数
    /// </summary>
    public class GetCommentListRequest : RequestModel
    {
        ///// <summary>
        ///// 评论人猫酷号
        ///// </summary>
        //public long UID;
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID;
        /// <summary>
        /// 评论类别
        /// </summary>
        public int CommentType;
        /// <summary>
        /// 关联ID
        /// </summary>
        public long RID;

        public int pageIndex = 1;

        public int pageSize = 3;
    }

    public class GetCommentListModel {
        public List<CommentModel> List { get; set; }
        /// <summary>
        /// 评论总数
        /// </summary>
        public long Count { get; set; }
        /// <summary>
        /// 是否开启评论
        /// </summary>
        public bool IsComment { get; set; }
    }

    /// <summary>
    /// 获取列表详情结果
    /// </summary>
    public class GetCommentListResponse : ResponseModel<GetCommentListModel>
    {
    }
    #endregion

    #region 发布评论
    /// <summary>
    /// 发布评论
    /// </summary>
    public class PostCommentRequest : RequestModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 评论人猫酷号
        /// </summary>
        public long UID;

        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName;

        /// <summary>
        /// 头像
        /// </summary>
        public string UserAvatar;
        /// <summary>
        /// 用户手机
        /// </summary>
        public string UserMobile;

        /// <summary>
        /// 用户会员卡号
        /// </summary>
        public string UserCardNo;

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID;

        /// <summary>
        /// 评论类别
        /// </summary>
        public int CommentType;

        /// <summary>
        /// 关联ID
        /// </summary>
        public long? RID;

        /// <summary>
        /// 评论内容
        /// </summary>
        public string Content;

        /// <summary>
        /// 相关照片
        /// </summary>
        public string Photo;

        /// <summary>
        /// 评论时间
        /// </summary>
        public DateTime CommentTime;

        /// <summary>
        /// 状态
        /// </summary>
        public int Status;
    }
    #endregion
}
