using Mc.Mall.Enum;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class ProductChosenCategoryBusiness
    {
        #region GetInstance

        private static Lazy<ProductChosenCategoryBusiness> _instance = new Lazy<ProductChosenCategoryBusiness>(() => new ProductChosenCategoryBusiness());
        public static ProductChosenCategoryBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private ProductChosenCategoryBusiness()
        {

        }

        ProductChosenCategoryRepository ProductChosenCategoryRep
        {
            get { return RepositoryContainer.Resolve<ProductChosenCategoryRepository>(); }
        }


        #region 获取商品分类信息
        /// <summary>
        /// 
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="ifPaging">是否分页true分页</param>
        /// <returns></returns>
        public Result<List<ProductChosenCategory>> GetList(out long count, long mallId, bool ifPaging = true, int pageIndex = 1, int pageSize = 10)
        {
            var result = new Result<List<ProductChosenCategory>>();
            try
            {
                result.Data = ProductChosenCategoryRep.GetList(out count, mallId, 0, ifPaging, pageIndex, pageSize);
            }
            catch (Exception ex)
            {
                count = 0;
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }

            return result;
        }



        public Result<ProductChosenCategory> Get(long id)
        {
            var result = new Result<ProductChosenCategory>();
            try
            {
                result.Data = ProductChosenCategoryRep.Get(id);
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        #endregion

        public Result<ProductChosenCategory> Add(ProductChosenCategory entity)
        {
            var result = new Result<ProductChosenCategory>();
            try
            {
                //首先判断名称是否重复
                var model = ProductChosenCategoryRep.Get(x => x.MallID == entity.MallID && x.Name == entity.Name && x.Status == Status.Normal && x.ContentType == ContentType.Item);
                if (model == null)
                {
                    var rank = 1;
                    var list = ProductChosenCategoryRep.GetList(r => r.MallID == entity.MallID && r.ParentID == entity.ParentID).ToList();
                    if (list.Count > 0)
                    {
                        rank = list.Min(r => r.Rank) - 1;
                    }
                    entity.Rank = rank;

                    ProductChosenCategoryRep.Insert(entity);
                    result.Data = entity;

                    //公共库 同步
                    PCLSyncBusiness.GetInstance.ConductProductChosenCategory(entity);
                }
                else
                {
                    result.Message = "标题不能相同！";
                    result.Code = CodeEnum.Error;
                }
            }
            catch (Exception ex)
            {
                result.Message = "新增失败！";
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        public Result<bool> UpdateByEntity(ProductChosenCategory entity)
        {
            var result = new Result<bool>();
            try
            {
                var model = ProductChosenCategoryRep.Get(x => x.ID != entity.ID && x.MallID == entity.MallID && x.Name == entity.Name && x.Status == Status.Normal);
                if (model == null)
                {
                    if (entity.MallID > 0 && entity.LinkedID > 0)
                    {
                        ProductChosenCategoryRep.UpdateMallPCLCategory(entity);//商场层，仅能修改公共商品聚合分类的首页展示+Rank排序字段
                    }
                    else
                    {
                        var orginEntity = ProductChosenCategoryRep.Get(entity.ID);

                        ProductChosenCategoryRep.UpdateByEntity(entity);

                        //公共库 同步
                        PCLSyncBusiness.GetInstance.ConductProductChosenCategory(entity, isUpdateDisplayOnIndex: orginEntity.IsDisplayOnIndex != entity.IsDisplayOnIndex);
                    }
                    result.Data = true;
                }
                else
                {
                    result.Message = "标题不能相同！";
                    result.Code = CodeEnum.Error;
                }
            }
            catch (Exception ex)
            {
                result.Message = "修改失败！";
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;

        }

        /// <summary>
        /// 分类节点(上移、下移)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<bool> ChangeCategorySort(ChangeItemSortModel request)
        {
            var result = new Result<bool>();
            try
            {
                #region 基础数据验证

                var prdChosenCategorySource = this.ProductChosenCategoryRep.Get(request.SourceID);
                var prdChosenCategoryTarget = this.ProductChosenCategoryRep.Get(request.TargetID);
                if (prdChosenCategorySource == null || prdChosenCategoryTarget == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "数据查询失败";
                    return result;
                }

                ///如果rank值一样，则不做移动处理，并提示用户
                if (prdChosenCategorySource.Rank == prdChosenCategoryTarget.Rank)
                {
                    //精选商品分类排序重置
                    ChangeCategorySortReset(request.MallID, prdChosenCategorySource, prdChosenCategoryTarget);
                }
                #endregion

                var tmpSort = prdChosenCategorySource.Rank;

                this.ProductChosenCategoryRep.UpdateOne(x => x.ID == prdChosenCategorySource.ID, u => u.Set(x => x.Rank, prdChosenCategoryTarget.Rank));

                this.ProductChosenCategoryRep.UpdateOne(x => x.ID == prdChosenCategoryTarget.ID, u => u.Set(x => x.Rank, tmpSort));

                result.Data = true;
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Message = ex.Message.ToString();
                result.Code = CodeEnum.Error;
            }
            return result;

        }

        /// <summary>
        /// 精选商品分类排序重置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="pdccSource">源分类</param>
        /// <param name="pdccTarget">目标分类</param>
        private void ChangeCategorySortReset(long mallID, ProductChosenCategory pdccSource, ProductChosenCategory pdccTarget)
        {
            //获取此商场的所有精选商品分类的排序信息
            List<ProductChosenCategory> pcCategoryList = ProductChosenCategoryRep.GetRankListByMallID(mallID);
            if (pcCategoryList == null || pcCategoryList.Count == 0) { return; }

            //按照顺序重新排序（将重复的排序处理掉）
            pcCategoryList = pcCategoryList.OrderBy(x => x.Rank).ToList();
            int rank = 1;
            foreach (var pcCategory in pcCategoryList)
            {
                if (pdccSource != null && pcCategory.ID == pdccSource.ID)
                {
                    pdccSource.Rank = rank;
                }
                else if (pdccTarget != null && pcCategory.ID == pdccTarget.ID)
                {
                    pdccTarget.Rank = rank;
                }

                this.ProductChosenCategoryRep.UpdateOne(x => x.ID == pcCategory.ID, u => u.Set(x => x.Rank, rank));
                rank += 1;
            }
        }

        /// <summary>
        /// 删除分类
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result<bool> DelCategory(long? id, long mallId)
        {
            var result = new Result<bool>();
            try
            {
                var productChosenCategory = ProductChosenCategoryRep.Get(x => x.ID == id.Value && x.MallID == mallId);

                #region 基础数据验证

                if (productChosenCategory.MallID > 0 && productChosenCategory.LinkedID > 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "公共商品库聚合分类，禁止删除";
                    return result;
                }

                #endregion

                var updatedItem = ProductChosenCategoryRep.FindOneAndUpdate((x => x.ID == id.Value), u => u.Set(x => x.Status, Status.Deleted));

                //公共库 同步
                PCLSyncBusiness.GetInstance.ConductProductChosenCategory(updatedItem);

                result.Data = true;
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }


    }
}
