using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 评论
    /// </summary>
    public class CommentBusiness
    {
        #region GetInstance
        private static Lazy<CommentBusiness> _instance = new Lazy<CommentBusiness>(() => new CommentBusiness());

        public static CommentBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private CommentBusiness()
        { }

        CommentRepository CommentRep
        {
            get { return RepositoryContainer.Resolve<CommentRepository>(); }
        }


        /// <summary>
        /// 获取评论信息
        /// </summary>
        /// <param name="productID"></param>
        /// <returns></returns>
        public Tuple<long, List<Comment>> GetCommentList(long productID, long shopID, int pi = 1, int ps = 10)
        {
            return CommentRep.GetList(productID, shopID, pi, ps);
        }

        /// <summary>
        /// 添加评论信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public Result AddComment(Comment model)
        {
            Result<Comment> result = new Result<Comment>();

            //评分
            if (model.Score <= 0)
            {
                result.Code = CodeEnum.ScoreIsNull;
                result.Message = "请选择评分";
                return result;
            }

            //评价内容
            //if (string.IsNullOrWhiteSpace(model.Content))
            //{
            //    result.Code = CodeEnum.SomeIsNull;
            //    result.Message = "请填写评价内容";
            //    return result;
            //}

            result.Data = CommentRep.AddComment(model);
            return result;
        }
    }
}
