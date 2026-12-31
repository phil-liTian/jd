using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository
{
    /// <summary>
    /// 评论仓储
    /// </summary>
    public class CommentRepository : ShoppingMallBaseRepository_Mongo<Comment, long>
    {
    }
}
