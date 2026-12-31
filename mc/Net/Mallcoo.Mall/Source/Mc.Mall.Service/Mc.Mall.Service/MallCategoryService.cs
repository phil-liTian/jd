using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
using Mc.Mall.Service.ContractModel;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service
{
    /// <summary>
    /// 业态
    /// </summary>
    public class MallCategoryService
    {
        private static MallCategoryRepo cateRepo = RepositoryContainer.Resolve<MallCategoryRepo>();
        private static AutoIncrementedRepo autoIncrementedRepo = RepositoryContainer.Resolve<AutoIncrementedRepo>();

        /// <summary>
        /// 业态列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetMallCateListResponse> GetList(GetMallCateListRequest request)
        {
            GetMallCateListResponse result = new GetMallCateListResponse();
            result.Data = new List<MallCategoryModel>();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var res = await cateRepo.GetListAsync(x => x.MallID == request.MallID && x.Status == Enum.Status.Normal && (x.ParentID == 0 || x.ParentID == -1 && x.Code == 0), null, o => o.Order, SortType.Descending);
            List<MallCategoryModel> list = new List<MallCategoryModel>();
            if (res != null && res.Count > 0)
            {
                res.Where(t => t.ParentID == 0).ToList().ForEach(t => list.Add(new MallCategoryModel()
                {
                    Code = t.Code,
                    Name = t.Name,
                    Icon = t.Icon
                }));

                result.Data = list;
            }

            return result;
        }
        /// <summary>
        /// 更新业态
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> UpdateMallCategoryList(UpdateMallCategoryListRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request.MallCaregoryModelList != null && request.MallCaregoryModelList.Count > 0)
            {
                long def = 0;
                List<UpdateMallCategoryModel> mclistone = request.MallCaregoryModelList.Where(t => t.Level == 1).ToList();
                List<UpdateMallCategoryModel> mclisttwo = request.MallCaregoryModelList.Where(t => t.Level == 2).ToList();
                var maxCate = await cateRepo.GetAsync(t => t.MallID == request.MallID && t.Status != Enum.Status.Deleted, sortExp: t => t.Code, sortType: MongoDB.Repository.SortType.Descending, readPreference: MongoDB.Driver.ReadPreference.Primary);

                if (mclistone != null && mclistone.Count > 0)
                {
                    if (maxCate != null)
                    {
                        def = maxCate.Code + 20;
                    }
                    else
                    {
                        def = 100;
                    }
                    foreach (var item in mclistone)
                    {
                        MallCategory nMallCategory = null;
                        nMallCategory = await cateRepo.GetAsync(x => x.MallID == request.MallID && (((x.RefID != null && x.RefID != "") && x.RefID == item.CategoryID) || ((x.RefID == null || x.RefID == "") && x.Name == System.Web.HttpUtility.UrlDecode(item.Name))) && x.Level == 1);
                        if (nMallCategory == null)
                        {
                            long maxcode = 0;
                            maxcode = await autoIncrementedRepo.GetIncValue(request.MallID, "MallCategory", "ParentCode", 20, def);
                            nMallCategory = new MallCategory();
                            nMallCategory.MallID = request.MallID;
                            nMallCategory.Level = 1;
                            nMallCategory.Name = System.Web.HttpUtility.UrlDecode(item.Name);
                            nMallCategory.Code = Convert.ToInt32(maxcode);
                            nMallCategory.Status = item.Status;
                            nMallCategory.CreateTime = DateTime.Now;
                            nMallCategory.UpdateTime = DateTime.Now;
                            nMallCategory.RefID = item.CategoryID;
                            await cateRepo.InsertAsync(nMallCategory, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                        }
                        else
                        {
                            var oldomcc = nMallCategory.ToBsonDocument();
                            nMallCategory.Name = System.Web.HttpUtility.UrlDecode(item.Name);
                            nMallCategory.UpdateTime = DateTime.Now;
                            nMallCategory.Status = item.Status;
                            nMallCategory.RefID = item.CategoryID;
                            await cateRepo.UpdateOneAsync(x => x.ID == nMallCategory.ID, nMallCategory, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                        }
                    }
                }

                if (mclisttwo != null && mclisttwo.Count > 0)
                {
                    if (maxCate != null)
                    {
                        def = maxCate.Code + 1;
                    }
                    else
                    {
                        def = 10001;
                    }
                    foreach (var item in mclisttwo)
                    {
                        MallCategory nMallCategory = null;

                        MallCategory P_MallCategory = await cateRepo.GetAsync(x => x.MallID == request.MallID && x.RefID == item.ParentCategoryID && x.Level == 1, readPreference: ReadPreference.PrimaryPreferred);//父业态
                        if (P_MallCategory == null)
                        {
                            continue;
                        }
                        nMallCategory = await cateRepo.GetAsync(x => x.MallID == request.MallID && x.ParentID == P_MallCategory.Code && (((x.RefID != null && x.RefID != "") && x.RefID == item.CategoryID) || ((x.RefID == null || x.RefID == "") && x.Name == item.Name)) && x.Level == 2);

                        if (nMallCategory == null)
                        {
                            long maxcode = 0;

                            maxcode = await autoIncrementedRepo.GetIncValue(request.MallID, "MallCategory", "ChildCode", 1, def);
                            nMallCategory = new MallCategory();
                            nMallCategory.Name = System.Web.HttpUtility.UrlDecode(item.Name);
                            nMallCategory.Level = 2;
                            nMallCategory.RefID = item.CategoryID;
                            nMallCategory.MallID = request.MallID;
                            nMallCategory.Code = Convert.ToInt32(maxcode);
                            nMallCategory.Status = Status.Normal;
                            nMallCategory.CreateTime = DateTime.Now;
                            nMallCategory.UpdateTime = DateTime.Now;
                            nMallCategory.ParentID = P_MallCategory.Code;

                            await cateRepo.InsertAsync(nMallCategory, writeConcern: WriteConcern.Acknowledged);
                        }
                        else
                        {
                            var oldomcc = nMallCategory.ToBsonDocument();
                            nMallCategory.Name = System.Web.HttpUtility.UrlDecode(item.Name);
                            nMallCategory.ParentID = P_MallCategory.Code;
                            nMallCategory.UpdateTime = DateTime.Now;
                            nMallCategory.Status = item.Status;
                            nMallCategory.RefID = item.CategoryID;

                            await cateRepo.UpdateOneAsync(x => x.ID == nMallCategory.ID, nMallCategory, writeConcern: WriteConcern.Acknowledged);
                        }
                    }
                }
            }
            return res;
        }

        /// <summary>
        /// 获取业态列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetMallCateListV2Response> GetMallCategoryList(GetMallCateListV2Request request)
        {
            GetMallCateListV2Response result = new GetMallCateListV2Response();
            result.Data = new List<MallCategoryV2Model>();

            var res = await cateRepo.GetMallCategoryList(request.MallID,request.ParentID,request.Level,request.PageIndex, request.PageSize);
            var mallCategoryAllList = await cateRepo.GetMallCategoryList(request.MallID,null,null,1,999999);
            var list= new List<MallCategoryV2Model>();
            if (res != null && res.Count > 0)
            {
                res.ForEach(t => list.Add(new MallCategoryV2Model()
                {
                    ParentID = t.ParentID,
                    ParentName = t.ParentID>0?mallCategoryAllList.Where(x => x.MallID == t.MallID && x.Code == t.ParentID && x.Level == 1 && x.Status != Status.Deleted).Select(x => x.Name).FirstOrDefault():"",
                    ID = t.Code,
                    Name = t.Name,
                    Icon=t.Icon,
                    Order = t.Order,
                    CategoryType = t.CategoryType
                }));

                result.Data = list;
            }

            return result;
        }

        /// <summary>
        /// 新增业态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<InsertMallCateResponse> InsertMallCategory(InsertMallCateRequest request)
        {
            InsertMallCateResponse result = new InsertMallCateResponse();
            result.Data = new MallCategoryV2Model();

            var mallCategoryAllList = await cateRepo.GetMallCategoryList(request.MallID, null, null, 1, 999999);
            var maxCate = await cateRepo.GetAsync(t => t.MallID == request.MallID && t.Status != Enum.Status.Deleted, sortExp: t => t.Code, sortType: MongoDB.Repository.SortType.Descending);

            int maxcode = 0;
            if (maxCate != null)
            {
                maxcode = maxCate.Code + ((request.ParentID.HasValue && request.ParentID > 0) ? 1 : 20);
            }
            else
            {
                maxcode = 100;
            }

            var entity = new MallCategory()
            {
                MallID= request.MallID,
                Name = request.Name,
                Order= request.Order,
                CategoryType= request.CategoryType.HasValue ? request.CategoryType : 0
            };
            if (request.ParentID.HasValue && request.ParentID > 0)
            {
                var mallCategory = await cateRepo.GetAsync(x => x.MallID == request.MallID && x.Code == request.ParentID && x.Status != Status.Deleted);
                if (mallCategory == null)
                {
                    result.Code = -1;
                    result.Message = "父业态不存在";
                    return result;
                }

                var catmodel = await cateRepo.GetAsync(x => x.MallID == request.MallID && x.ParentID == request.ParentID && x.Name == request.Name && x.Status != Status.Deleted);
                if (catmodel != null)
                {
                    result.Code = -1;
                    result.Message = "业态名称已存在";
                    return result;
                }
                entity.ParentID = request.ParentID.Value;
                entity.Level = 2;
                entity.Code = (int)await autoIncrementedRepo.GetIncValue(request.MallID, "MallCategory", "ChildCode", 1, maxcode);
            }
            else {
                var catmodel = await cateRepo.GetAsync(x => x.MallID == request.MallID && x.Name == request.Name &&x.Level==1 && x.Status != Status.Deleted);
                if (catmodel != null)
                {
                    result.Code = -1;
                    result.Message = "业态名称已存在";
                    return result;
                }
                entity.Level = 1;
                entity.Icon = request.Icon;
                entity.Code = (int)await autoIncrementedRepo.GetIncValue(request.MallID, "MallCategory", "ParentCode", 20, maxcode);
            }

            var res = await cateRepo.InsertMallCategory(entity);
            if (res!=null) {
                result.Data = new MallCategoryV2Model()
                {
                    ParentID = res.ParentID,
                    ParentName = res.ParentID > 0 ? mallCategoryAllList.Where(x => x.MallID == res.MallID && x.Code == res.ParentID && x.Level == 1 && x.Status != Status.Deleted).Select(x => x.Name).FirstOrDefault() : "",
                    ID = res.Code,
                    Name =res.Name,
                    Icon =res.Icon,
                    Order =res.Order,
                    CategoryType = res.CategoryType
                };
            }
            
            return result;

        }

        /// <summary>
        /// 编辑业态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<UpdateMallCateResponse> UpdateMallCategory(UpdateMallCateRequest request)
        {
            UpdateMallCateResponse result = new UpdateMallCateResponse();
            result.Data = new MallCategoryV2Model();

            var mallCategoryAllList = await cateRepo.GetMallCategoryList(request.MallID, null, null, 1, 999999);
            var mallCategory = await cateRepo.GetAsync(x => x.MallID == request.MallID && x.Code == request.ID && x.Status != Status.Deleted);
            if (mallCategory == null) {
                result.Code = -1;
                result.Message = "业态不存在";
                return result;
            }
            
            if (mallCategory.ParentID > 0 && !mallCategory.Name.Equals(request.Name))
            {
                var catmodel = await cateRepo.GetAsync(x => x.MallID == request.MallID && x.ParentID == mallCategory.ParentID && x.Name == request.Name && x.Status != Status.Deleted);
                if (catmodel != null)
                {
                    result.Code = -1;
                    result.Message = "业态名称已存在";
                    return result;
                }
                
            }
            else if(mallCategory.ParentID == 0 && !mallCategory.Name.Equals(request.Name))
            {
                var catmodel = await cateRepo.GetAsync(x => x.MallID == request.MallID && x.Name == request.Name && x.Level == 1 && x.Status != Status.Deleted);
                if (catmodel != null)
                {
                    result.Code = -1;
                    result.Message = "业态名称已存在";
                    return result;
                }
            }
            mallCategory.Name = request.Name;
            if (mallCategory.Level==1) {
                mallCategory.Icon = request.Icon;
            }
            mallCategory.Order = request.Order;
            mallCategory.CategoryType = request.CategoryType;
            mallCategory.UpdateTime = DateTime.Now;
            var res = await cateRepo.UpdateMallCategory(mallCategory);
            if (res != null)
            {
                result.Data = new MallCategoryV2Model()
                {
                    ParentID = res.ParentID,
                    ParentName = res.ParentID > 0 ? mallCategoryAllList.Where(x => x.MallID == res.MallID && x.Code == res.ParentID && x.Level == 1 && x.Status != Status.Deleted).Select(x => x.Name).FirstOrDefault() : "",
                    ID = res.Code,
                    Name = res.Name,
                    Icon = res.Icon,
                    Order = res.Order,
                    CategoryType = res.CategoryType
                };
            }

            return result;

        }
    }
}
