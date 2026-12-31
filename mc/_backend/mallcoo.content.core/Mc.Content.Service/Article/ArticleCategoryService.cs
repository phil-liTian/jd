using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.Entity;
using Mc.Content.Service.Code;
using Mc.Content.Service.ContractModel.Article.Model;
using Mc.Content.Service.ContractModel.Article.Params;
using Mc.Content.Service.Repository;
using Mc.Util;

namespace Mc.Content.Service.Article
{
    /// <summary>
    /// 文章分类
    /// </summary>
    public class ArticleCategoryService
    {
        #region 初始化
        private ArticleCategoryRepo articleCategoryRepo => RepositoryContainer.Resolve<ArticleCategoryRepo>();
        #endregion

        public async Task<ArticleCategoryResponse> GetArticleCategoryList(ArticleCategoryRequest request)
        {
            ArticleCategoryResponse result = new ArticleCategoryResponse();
            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            List<ArticleCategoryModel> listModel = new List<ArticleCategoryModel>();
            var list = await articleCategoryRepo.GetList(request.MallID, request.ParentID.Value,request.sf,request.sd);
            if (list.Any())
            {
                listModel = ModelConverter.ConvertObject<List<ArticleCategory>, List<ArticleCategoryModel>>(list);
            }
            result.Data = listModel;
            return result;
        }
    }
}
