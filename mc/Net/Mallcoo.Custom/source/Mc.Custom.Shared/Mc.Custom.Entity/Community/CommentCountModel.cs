using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Community
{
    /// <summary>
    /// 根据内容Id获取评论数量
    /// </summary>
    public class CommentCountModel
    {
        /// <summary>
        /// 内容id
        /// </summary>
        public long ContentId;
        /// <summary>
        /// 未审核的数量
        /// </summary>
        public long Count;

    }
}
