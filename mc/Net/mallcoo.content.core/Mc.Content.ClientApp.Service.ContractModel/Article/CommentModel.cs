using Mc.Content.Entity;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service.ContractModel
{
    public class CommentListRequest : RequestModel
    {
        public long MallID { get; set; }

        public long AID { get; set; }

        public int PI { get; set; } = 0;

        public int PS { get; set; } = 5;
    }

    public class RevertListRequest : RequestModel
    {
        public long MallID { get; set; }

        public long PID { get; set; }
        public long AID { get; set; }

        public int PI { get; set; } = 0;

        public int PS { get; set; } = 10;
    }

    public class CommentList : ArticleComment
    {
        public List<CommentDetail> Revert { get; set; }

        public long RevertCount { get; set; }
    }

    public class AddCommentRequest : RequestModel
    {
        public long MallID { get; set; }

        /// <summary>
        /// 评论图片
        /// </summary>
        public List<string> PL { get; set; }

        /// <summary>
        /// 回复相应的评论ID
        /// </summary>
        public long PID { get; set; }
        /// <summary>
        /// 文章编号
        /// </summary>
        public long AID { get; set; }
        /// <summary>
        /// 回复给谁
        /// </summary>
        public string TN { get; set; }
        /// <summary>
        /// 评论、回复内容
        /// </summary>
        public string C { get; set; }
    }


    public class CommentDetailRequest : RequestModel
    {
        public long MallID { get; set; }

        public long ID { get; set; }

        public long AID { get; set; }
    }

    public class CommentDetail : ArticleComment
    {
    }

    public class CommentLikeRequest : RequestModel
    {
        public long MallID { get; set; }

        public long ID { get; set; }

        public long AID { get; set; }
    }
}
