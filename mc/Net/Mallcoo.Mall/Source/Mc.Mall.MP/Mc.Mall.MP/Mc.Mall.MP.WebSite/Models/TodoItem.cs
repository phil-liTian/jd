using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.WebSite.Models
{
    public class TodoItem 
    {
        /// <summary>
        /// 待审核团购退单数量
        /// </summary>
        
        public long WaitAuditTuanCount { get; set; }

        /// <summary>
        /// 待审核团购退单(名称)
        /// </summary>
        public string WaitAuditTuanName { get; set; }

        /// <summary>
        /// 待审核团购退单链接
        /// </summary>
        public string WaitAuditTuanNameUrl { get; set; }

        /// <summary>
        /// 待审核活动报名数量
        /// </summary>
        public long WaitAuditActivitySignCount { get; set; }

        /// <summary>
        /// 待审核活动报名(名称)
        /// </summary>
        public string WaitAuditActivitySignName { get; set; }

        /// <summary>
        /// 待审核活动报名链接
        /// </summary>
        public string WaitAuditActivitySignUrl { get; set; }

        /// <summary>
        /// 待审核拍照积分数量
        /// </summary>
        public long WaitAuditPhotographCount { get; set; }

        /// <summary>
        /// 待审核拍照积分(名称)
        /// </summary>
        public string WaitAuditPhotographName { get; set; }

        /// <summary>
        /// 待审核拍照积分链接
        /// </summary>
        public string WaitAuditPhotographUrl { get; set; }

        /// <summary>
        /// 新增意见反馈数量
        /// </summary>
        public long AddOpinionFeedbackCount { get; set; }

        /// <summary>
        /// 新增意见反馈(名称)
        /// </summary>
        public string AddOpinionFeedbackName { get; set; }
        /// <summary>
        /// 新增意见反馈
        /// </summary>
        public string AddOpinionFeedbackUrl { get; set; }

        /// <summary>
        /// 新增商户评论数量
        /// </summary>
        public long AddShopCommentCount { get; set; }

        /// <summary>
        /// 新增商户评论(名称)
        /// </summary>
        public string AddShopCommentName { get; set; }

        /// <summary>
        /// 新增商户评论
        /// </summary>
        public string AddShopCommentUrl { get; set; }

    }
}

