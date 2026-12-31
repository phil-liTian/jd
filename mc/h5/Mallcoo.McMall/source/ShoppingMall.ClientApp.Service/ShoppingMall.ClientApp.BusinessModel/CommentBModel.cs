using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    public class CommentBModel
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
        /// 评论人头像
        /// </summary>
        public string UserPhoto { get; set; }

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
        /// 产品ID
        /// </summary>
        public long ProductID;

        /// <summary>
        /// 规格值Ids | 2,3
        /// </summary>
        public string AttributeValueIds;

        /// <summary>
        /// 规格名称 | 颜色,尺码 Property
        /// </summary>
        public string AttributeValueNames;

        /// <summary>
        /// 属性名称 | 红色,170 PropertyValue
        /// </summary>
        public string PropertyNames;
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
        /// 关联ID（如商品ID、照片ID）
        /// </summary>
        public long? RID { get; set; }

        /// <summary>
        /// (关联类型：如：ShopType商户类型)
        /// </summary>
        public int? RType { get; set; }

        /// <summary>
        /// 关联名称（如商品名称）
        /// </summary>
        public string RName { get; set; }

        /// <summary>
        /// 统计时间
        /// </summary>
        public long MillisecondsTime { get; set; }

        /// <summary>
        /// 父级ID
        /// </summary>
        public long ParentID { get; set; }

        /// <summary>
        /// 是否已回复
        /// </summary>
        public bool IsReply { get; set; }

        ///// <summary>
        ///// 人均消费
        ///// </summary>
        //public double PerPay { get; set; }

        ///// <summary>
        ///// 地区名称
        ///// </summary>
        //public string City { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        #region other
        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long? UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion
    }
}
