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

        /// <summary>
        /// 获取商场二级分类集合
        /// </summary>
        /// <param name="request">入参：MallID（商场ID）、Status（1-正常，0-所有）</param>
        /// <returns></returns>
        public async Task<SubCategoryResponse> GetSubCategoryList(SubCategoryRequest request)
        {
            SubCategoryResponse result = new SubCategoryResponse();
            if (request == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            // 第一步：查询此商场的根目录（IsRoot=true, ParentID=0, Status=Normal），只有一条记录
            var rootList = await articleCategoryRepo.GetList(request.MallID, 0);
            var root = rootList.FirstOrDefault();
            if (root == null)
            {
                result.Data = new List<SubCategoryItem>();
                return result;
            }

            // 第二步：查询根目录下非隐藏且状态正常的一级分类
            var firstLevelList = await articleCategoryRepo.GetListByParentIDs(request.MallID, new[] { root.ID }, onlyNotHide: request.OnlyNotHide);
            if (!firstLevelList.Any())
            {
                result.Data = new List<SubCategoryItem>();
                return result;
            }
            var firstLevelIDs = firstLevelList.Select(t => t.ID).ToList();

            // 第三步：查询一级分类下在文章分类中不隐藏的子分类（即二级分类）
            var subList = await articleCategoryRepo.GetListByParentIDs(request.MallID, firstLevelIDs, onlyNotHide: request.OnlyNotHide);
            result.Data = subList.Select(t => new SubCategoryItem { ID = t.ID, Name = t.Title }).ToList();
            return result;
        }
    }
}
