using EmitMapper;
using Mc.Content.ClientApp.Repository;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service
{
    public class CategoryService
    {
        private CategoryRepo categoryRepo = new CategoryRepo();
        private ArticleRepo artileRepo = new ArticleRepo();
        public async Task<CategoryListResponse> GetList(CategoryListRequest request)
        {
            var res = new CategoryListResponse();
            long rootID = await categoryRepo.GetRoot(request.MallID);
            if (rootID == -1)
            {
                res.Data = new CategoryListRes { List = new List<CategoryContractModel>(), PName = "内容分类" };
                return res;
            }
            var list = await categoryRepo.GetList(request, rootID);
            var ret = ObjectMapperManager.DefaultInstance.GetMapper<List<ArticleCategory>, List<CategoryContractModel>>().Map(list);
            foreach (var category in ret)
            {
                category.SubCategoryCount = await categoryRepo.SubCategoryCount(request.MallID, category.ID);
                category.ArticleCount = await artileRepo.ArticleCount(request.MallID, category.ID, request.PID);
            }

            //上次分类
            string PName = null;
            int CategoryDisplay = 0;
            int ContentDisplay = 0;
            bool ISDisplayTitle = true;
            long pID = rootID;
            if (request.PID.HasValue && request.PID.Value > 0)
                pID = request.PID.Value;

            var pCategory = await categoryRepo.GetDetail(request.MallID, pID, 1);
            if (pCategory != null)
            {
                PName = pCategory.Title;
                CategoryDisplay = (int)pCategory.CategoryModel;
                ContentDisplay = (int)pCategory.ContentModel;
                ISDisplayTitle = pCategory.ISDisplayTitle;
            }

            res.Data = new CategoryListRes { List = ret, PName = PName, CategoryModel = CategoryDisplay, ISDisplayTitle = ISDisplayTitle };
            return res;
        }

        public async Task<CategoryDetailResponse> GetDetail(CategoryDetailRequest request)
        {
            //查询分类图片，名称，标题等
            var category = await categoryRepo.GetDetail(request.MallID, request.ID);
            var mapCategory = ObjectMapperManager.DefaultInstance.GetMapper<ArticleCategory, CategoryContractModel>().Map(category);
            var res = new CategoryDetailResponse();
            res.Data = mapCategory;
            return res;
        }

        public async Task<CategoryDetailResponse> GetRootCategory(CategoryDetailRequest request)
        {
            var root = await categoryRepo.GetAsync(c => c.MallID == request.MallID && c.Status == Mall.Enum.Status.Normal && c.ParentID == 0);
            if (root != null)
                return new CategoryDetailResponse { Code = 1, Data = new CategoryContractModel { Title = root.Title, ID = root.ID } };
            else
                return new CategoryDetailResponse { Code = 0, Data = null };
        }
    }
}
