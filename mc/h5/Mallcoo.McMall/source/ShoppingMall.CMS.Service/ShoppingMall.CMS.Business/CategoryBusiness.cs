using Mallcoo.Lib.Enum;
using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Pgae;
using ShoppingMall.CMS.BusinessModel.Category;
using ShoppingMall.CMS.BusinessModel.Category.Request;
using ShoppingMall.CMS.BusinessModel.Category.Response;
using ShoppingMall.CMS.Repository;
using ShoppingMall.ContractModel;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 分类
    /// </summary>
    public class CategoryBusiness
    {

        #region GetInstance

        private static Lazy<CategoryBusiness> _instance = new Lazy<CategoryBusiness>(() => new CategoryBusiness());
        public static CategoryBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 获取分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<Page<GetCategoryListDto>> GetList(GetCategoryListRequest request)
        {
            var result = new Result<Page<GetCategoryListDto>>();
            result.Data = new Page<GetCategoryListDto>();
            using (UnitOfWork work = new UnitOfWork())
            {
                IQueryable<Category> categoryQuery = work.CategoryRep.GetList(request.MallID, request.ShopID, request.Name, request.Desc, request.Status);
                result.Data.Count = categoryQuery.Count();
                result.Data.Data = categoryQuery.OrderBy(x => x.CreateTime).ThenByDescending(x => x.ID)
                    .Skip((request.PageIndex - 1) * request.PageSize).Take(request.PageSize)
                    .Select(x => new GetCategoryListDto
                    {
                        ID = x.ID,
                        Name = x.Name,
                        Desc = x.Desc,
                        ShopID = x.ShopID,
                        MallID = x.MallID,
                        Sort = x.Sort,
                        Status = x.Status,
                        UpdateTime = x.UpdateTime,
                        Updator = x.Updator
                    }).ToList();
            }
            return result;
        }

        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result SaveData(SaveCategoryRequest request, CMSUserSModel user)
        {
            var result = CheckRequest(request);
            if (result.Code != CodeEnum.Success) { return result; }
            var entity = new Category();
            entity.ID = request.ID;
            entity.Name = request.Name;
            entity.MallID = request.MallID;
            entity.ShopID = request.ShopID;
            entity.Sort = request.Sort;
            entity.Desc = request.Desc??"";
            entity.Creator = user.Name;
            entity.CreatorID = user.ID;
            entity.Updator = user.Name;
            entity.UpdatorID = user.ID;
            if (request.ID > 0)
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var isOk = work.CategoryRep.UpdateOne(entity);
                    work.Save();
                    if (!isOk)
                    {
                        return Result.Error(CodeEnum.Error, "更新失败");
                    }
                }
                return result;
            }

            using (UnitOfWork work = new UnitOfWork())
            {
                work.CategoryRep.Insert(entity);
                work.Save();
            }

            return result;
        }

        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result CheckRequest(SaveCategoryRequest request)
        {
            if (request.MallID <= 0 || request.ShopID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Result.Error(CodeEnum.ParamError, "请输入分类名称");
            }
            if (!string.IsNullOrWhiteSpace(request.Desc) && request.Desc.Length > 50)
            {
                return Result.Error(CodeEnum.ParamError, "分类描述最多支持50个字符");
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                var count = work.CategoryRep.Count(c => c.MallID == request.MallID && c.ShopID == request.ShopID && c.ID != request.ID && c.Name == request.Name && c.Status != Mallcoo.Lib.Enum.Status.Deleted);
                if (count > 0)
                {
                    return Result.Error(CodeEnum.ParamError, "分类名称已存在，请调整");
                }
            }
            return Result.Success();
        }


        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="request"></param>
        /// <param name="status"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result UpdateStatus(UpdCategoryStatusRequest request, Status status, CMSUserSModel user)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                bool isOk = work.CategoryRep.UpdateStatus(request.MallID, request.ShopID, request.ID, status, user.ID, user.Name);
                if (!isOk)
                {
                    return Result.Error(CodeEnum.Error, "更新失败");
                }
                work.Save();
            }
            return Result.Success();

        }

        /// <summary>
        /// 获取分类下拉列表数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<List<GetCategorySelectDto>> GetCategorySelect(GetCategorySelectRequest request)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var list = work.CategoryRep.GetList(x => x.MallID == request.MallID && x.ShopID == request.ShopID && x.Status == Status.Normal).OrderByDescending(x => x.Sort).Select(
                       t => new GetCategorySelectDto
                       {
                           Id = t.ID,
                           Name = t.Name
                       }).ToList();
                return Result<List<GetCategorySelectDto>>.Success(list);
            }
        }
    }
}
