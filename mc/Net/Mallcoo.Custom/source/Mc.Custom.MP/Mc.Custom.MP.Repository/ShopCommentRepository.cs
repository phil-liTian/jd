using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Discount;
using Mc.Custom.Entity.ShopComment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    /// <summary>
    /// 商户评论
    /// </summary>
    public class ShopCommentRepository : CustomBaseRepository_Mongo<ShopComment, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public ShopCommentRepository() : base()
        {

        }
        #endregion
    }
}
