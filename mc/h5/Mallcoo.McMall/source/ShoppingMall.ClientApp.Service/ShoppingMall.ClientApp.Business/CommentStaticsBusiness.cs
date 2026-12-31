using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 评论统计
    /// </summary>
    public class CommentStaticsBusiness
    {
        #region GetInstance
        private static Lazy<CommentStaticsBusiness> _instance = new Lazy<CommentStaticsBusiness>(() => new CommentStaticsBusiness());

        public static CommentStaticsBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private CommentStaticsBusiness()
        { }

        CommentStaticsRepository CommentStaticsRep
        {
            get { return RepositoryContainer.Resolve<CommentStaticsRepository>(); }
        }

        /// <summary>
        /// 根据商品ID获取评论统计
        /// </summary>
        /// <param name="productId"></param>
        /// <param name="type">评论类别</param>
        /// <returns></returns>
        public CommentStatics GetCommentStaticsByPID(long productId, CommitType type)
        {
            return CommentStaticsRep.GetByPID(productId, type);
        }

        /// <summary>
        /// 添加及修改评论统计
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public Result AddOrUpdateCommentStatics(CommentStatics model)
        {
            Result<CommentStatics> result = new Result<CommentStatics>();

            string ex = CommentStaticsRep.AddOrUpdateCommentStatics(model);
            if (!string.IsNullOrWhiteSpace(ex))
            {
                result.Code = CodeEnum.Error;
                result.Message = ex;
            }

            return result;
        }

        /// <summary>
        /// 获取商品好评率
        /// </summary>
        /// <param name="productIds"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public List<CommentStatics> GetCommentStatics(List<long> productIds) {
            return CommentStaticsRep.GetFavorRate(productIds, CommitType.ItemCommit);
        }
    }
}
