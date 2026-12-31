using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 意见反馈
    /// </summary>
    public class FeedbackModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 意见反馈人
        /// </summary>
        public long UID;

        /// <summary>
        /// 意见反馈人昵称
        /// </summary>
        public string UserNickName;

        /// <summary>
        /// 头像
        /// </summary>
        public string UserAvatar;

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID;

        /// <summary>
        /// 商场Logo
        /// </summary>
        public string MallLogo;

        /// <summary>
        /// 反馈内容
        /// </summary>
        public string Content;

        /// <summary>
        /// 反馈时间
        /// </summary>
        public DateTime FbTime;

        /// <summary>
        /// 状态
        /// </summary>
        public int Status;

        /// <summary>
        /// 是否已回复
        /// </summary>
        public bool IsReply;

        /// <summary>
        /// 回复内容
        /// </summary>
        public string ReplyContent;

        /// <summary>
        /// 回复人ID
        /// </summary>
        public long ReplyUserID;

        /// <summary>
        /// 回复时间
        /// </summary>
        public DateTime? ReplyTime;
    }

    public class FeedbackListModel
    {
        public string Content;

        public string Time;

        public DateTime ActualTime;

        public string Avatar;

        public List<Mall.Entity.MallQA.Photo> PhotoList;

        public bool IsReply;

        public List<Mall.Entity.MallQA.Photo> RePhotoList;
    }

    public class GetFeedbackRequest : RequestModel
    {
        public long ID { get; set; }
        public long MallID { get; set; }

        public long UID { get; set; }
    }

    /// <summary>
    /// 获取详情列表参数
    /// </summary>
    public class GetFeedbackListRequest : RequestModel
    {
        public long MallID;

        public long UID;
    }

    public class GetFeedbackListModel
    {
        public List<FeedbackListModel> List { get; set; }

    }

    public class GetFeedbackCountModel
    {
        public long Count { get; set; }
    }

    /// <summary>
    /// 获取列表数量
    /// </summary>
    public class GetFeedbackCountResponse : ResponseModel<GetFeedbackCountModel>
    {

    }

    /// <summary>
    /// 获取列表详情结果
    /// </summary>
    public class GetFeedbackListResponse : ResponseModel<GetFeedbackListModel>
    {

    }

    #region 发布反馈

    /// <summary>
    /// 发布反馈
    /// </summary>
    public class PostFeedbackRequest : RequestModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID;

        /// <summary>
        /// 用户姓名  （昵称）
        /// </summary>
        public string UserNickName;

        /// <summary>
        /// 姓名
        /// </summary>
        public string    UserName { get; set; }


        /// <summary>
        /// 头像
        /// </summary>
        public string UserAvatar;

        /// <summary>
        /// 用户手机
        /// </summary>
        public string UserMobile { get; set; }

        /// <summary>
        /// 用户会员卡号
        /// </summary>
        public string UserCardNo { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID;

        /// <summary>
        /// 反馈内容
        /// </summary>
        public string Content;

        /// <summary>
        /// 反馈图片
        /// </summary>
        public string Photo;

        /// <summary>
        /// 反馈图片宽度
        /// </summary>
        public int Width;
        /// <summary>
        /// 反馈图片高度
        /// </summary>
        public int Height;

        /// <summary>
        /// 状态
        /// </summary>
        public int Status;
    }

    #endregion

    #region 图片
    ///// <summary>
    ///// 图片
    ///// </summary>
    //public class Photo
    //{
    //    /// <summary>
    //    ///自增主键
    //    /// </summary>
    //    public long ID;

    //    /// <summary>
    //    ///图片类型
    //    /// </summary>
    //    public PhotoType Type;

    //    /// <summary>
    //    ///关联ID
    //    /// </summary>
    //    public long RID;

    //    /// <summary>
    //    ///图片相对路径
    //    /// </summary>
    //    public string Url;
    //    /// <summary>
    //    /// 图片宽度
    //    /// </summary>
    //    public int Width;
    //    /// <summary>
    //    /// 图片高度
    //    /// </summary>
    //    public int Height;

    //    /// <summary>
    //    ///状态
    //    /// </summary>
    //    public Status Status;

    //    /// <summary>
    //    ///记录创建时间
    //    /// </summary>
    //    public DateTime CreateTime;

    //    /// <summary>
    //    /// 
    //    /// </summary>
    //    public Photo()
    //    {
    //        CreateTime = DateTime.Now;
    //        Status = Status.Normal;
    //    }
    //}
    #endregion
}
