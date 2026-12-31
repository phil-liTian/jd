using Mc.Mall.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 评论
    /// </summary>
    public class CommentList
    {
        /// <summary>
        /// 评论
        /// </summary>
        public List<CommentSModel> CommentInfoList { get; set; }

        /// <summary>
        /// 评论统计
        /// </summary>
        public CommentStaticsSModel GetCommentStatics { get; set; }
    }

    #region 评论 CommentSModel
    /// <summary>
    /// 评论
    /// </summary>
    public class CommentSModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        #region 评论
        /// <summary>
        /// 评论人用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 评论人昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        ///头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 评论类别
        /// </summary>
        public CommitType CommitType { get; set; }

        /// <summary>
        /// 酷评,10分制
        /// </summary>
        public double Score { get; set; }

        /// <summary>
        /// 评论内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 评论图片
        /// </summary>
        public string Photos { get; set; }

        /// <summary>
        /// 评论时间
        /// </summary>
        public DateTime CommentTime { get; set; }
        #endregion

        #region 产品 规格、属性值
        /// <summary>
        /// 关联ID（如商品ID、ID）
        /// </summary>
        public long? RefID { get; set; }

        /// <summary>
        /// (关联类型：如：ShopType商户类型)
        /// </summary>
        public CommitType RefType { get; set; }

        /// <summary>
        /// 关联名称（如商品名称）
        /// </summary>
        public string RefName { get; set; }

        /// <summary>
        /// 属性Ids | 2,3
        /// </summary>
        public string PropertyIds { get; set; }

        /// <summary>
        /// 属性名称 | 颜色,尺码
        /// </summary>
        public string PropertyNames { get; set; }

        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }
        #endregion

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 内部订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 内部订单详细Id
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 父级ID
        /// </summary>
        public long ParentID { get; set; }

        /// <summary>
        /// 是否已回复
        /// </summary>
        public bool IsReply { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 评价对应的所有图片的集合
        /// </summary>
        public List<PhotoSModel> PhotoList { get; set; }

        /// <summary>
        /// 评论数量
        /// </summary>
        public long Count { get; set; }
    }
    #endregion

    #region 评论统计 CommentStaticsSModel
    /// <summary>
    /// 评论统计
    /// </summary>
    public class CommentStaticsSModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 评论类型
        /// </summary>
        public CommitType Type { get; set; }

        /// <summary>
        /// 关联ID
        /// </summary>
        public long RefID { get; set; }
         
        /// <summary>
        /// 平均分
        /// </summary>
        public double AVGScore { get; set; }


        /// <summary>
        /// 评价总数
        /// </summary>
        public int CommentSum { get; set; }

        /// <summary>
        /// 统计项
        /// </summary>
        public List<CommentStaticsValueSModel> CommentStaticsList { get; set; }
         
    }

    /// <summary>
    /// 统计项
    /// </summary>
    public class CommentStaticsValueSModel
    {
        /// <summary>
        /// 类型
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int CommentSum { get; set; }
    }
    #endregion
}
