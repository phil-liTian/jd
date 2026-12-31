using Mc.Mall.Enum;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.MPUserIdentity.ContractModel;

namespace ShoppingMall.CMS.Business
{
    public class ProductChosenBusiness
    {
        #region GetInstance

        private static Lazy<ProductChosenBusiness> _instance = new Lazy<ProductChosenBusiness>(() => new ProductChosenBusiness());
        public static ProductChosenBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private ProductChosenBusiness()
        {

        }

        ProductChosenRepository ProductChosenRep
        {
            get { return RepositoryContainer.Resolve<ProductChosenRepository>(); }
        }

        ProductChosenCategoryRepository ProductChosenCategroyRep
        {
            get { return RepositoryContainer.Resolve<ProductChosenCategoryRepository>(); }
        }

        #region 商品精选

        #region 查询
        /// <summary>
        /// 商品精选
        /// </summary>
        /// <param name="mallId">商场</param>
        /// <returns></returns>
        public Result<List<ProductChosen>> GetList(long mallId)
        {
            var result = new Result<List<ProductChosen>>();

            try
            {
                result.Data = this.ProductChosenRep.GetList(r => r.MallID == mallId && r.Status == Status.Normal).ToList();
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }

            return result;
        }

        /// <summary>
        /// 根据ID查询精选商品
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result<ProductChosen> GetEntity(long id, long mallId)
        {
            var result = new Result<ProductChosen>();

            try
            {
                result.Data = this.ProductChosenRep.Get(x=>x.ID==id&&x.MallID== mallId);
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        /// <summary>
        /// 判断重复
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="categoryID"></param>
        /// <param name="itemID"></param>
        /// <returns></returns>
        public Result<bool> GetRepeat(long mallID, long categoryID, long itemID)
        {
            var result = new Result<bool>();
            try
            {
                long count = 0;
                List<ProductChosen> list = ProductChosenRep.GetList(out count, mallID, categoryID, itemID, false);
                if (list != null && list.Count > 0)
                {
                    result.Data = true;
                }
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        #endregion

        #region 新增、修改

        /// <summary>
        /// 批量新增精选商品
        /// </summary>
        /// <param name="chosenList">精选商品集合</param>
        /// <returns></returns>
        public Result<Dictionary<long, bool>> AddBatch(List<ProductChosen> chosenList,CMSUserSModel currentUser)
        {
            Result<Dictionary<long, bool>> result = new Result<Dictionary<long, bool>>();

            #region 基础参数校验
            if (chosenList == null || chosenList.Count == 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }

            ///商场层，禁止向公共商品库聚合分类中添加精选商品
            if (chosenList[0].MallID > 0)
            {
                var productChosonCategroy = this.ProductChosenCategroyRep.Get(x => x.MallID == chosenList[0].MallID && x.ID == chosenList[0].CategoryID);

                if (productChosonCategroy != null && productChosonCategroy.LinkedID > 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "禁止新增精选商品到该公共商品库分类";
                    return result;
                }
            }

            foreach (var productChosen in chosenList)
            {
                if (productChosen.Type == Enum.ItemType.AdShow)
                {
                    if (productChosen.Title == null || productChosen.Title.Trim() == "")
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "标题不可以为空";
                        return result;
                    }

                    if (productChosen.Photo == null || productChosen.Photo.Trim() == "")
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "图片不可为空";
                        return result;
                    }
                }
                productChosen.Creator = productChosen.Updator = currentUser.Name;
                productChosen.CreatorID = productChosen.UpdatorID = currentUser.ID;
                productChosen.CreateTime = productChosen.UpdateTime = DateTime.Now;
            }

            #endregion

            result.Data = new Dictionary<long, bool>(chosenList.Count);

            //需要新增的精选商品
            List<ProductChosen> insertChosenList = new List<ProductChosen>(chosenList.Count);

            #region 重复校验
            List<ProductChosen> AllChosenList = new List<ProductChosen>();
            AllChosenList = ProductChosenRep.GetAllList(chosenList[0].MallID, chosenList[0].CategoryID);
            //新增的精选商品描述
            long rank = AllChosenList.Count > 0 ? AllChosenList.Min(x => x.Rank) - 1 : 1;
            foreach (var chosen in chosenList)
            {
                var oldChosen = AllChosenList.FirstOrDefault(x => x.Type == Enum.ItemType.Product && x.ItemID == chosen.ItemID);
                if (oldChosen != null && chosen.Type == Enum.ItemType.Product)
                {
                    result.Data.Add(chosen.ItemID, false);
                }
                else
                {
                    chosen.Rank = rank;

                    result.Data.Add(chosen.ItemID, true);
                    insertChosenList.Add(chosen);

                    rank--;
                }
            }
            #endregion

            #region 数据保存
            if (insertChosenList.Count > 0)
            {
                ProductChosenRep.InsertBatch(insertChosenList);

                //公共库同步
                Task.Run(() =>
                {
                    PCLSyncBusiness.GetInstance.ConductProductChosen(insertChosenList);
                });
            }
            #endregion 

            return result;
        }

        /// <summary>
        /// 新增精选商品信息
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Result<bool> Add(ProductChosen entity)
        {
            var result = new Result<bool>();
            try
            {
                long rank = 1;
                var list = this.ProductChosenRep.GetList(r => r.MallID == entity.MallID && r.CategoryID == entity.CategoryID).ToList();
                if (list.Count > 0)
                {
                    rank = list.Max(r => r.Rank) + 1;
                }
                entity.Rank = rank;
                ProductChosenRep.Insert(entity);
                result.Data = true;
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        /// <summary>
        /// 修改精选商品信息
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Result<bool> UpdateEntity(ProductChosen entity)
        {
            var result = new Result<bool>();
            try
            {
                #region 基础数据验证

                if (entity.Type == Enum.ItemType.AdShow)
                {
                    if (entity.Title == null || entity.Title.Trim() == "")
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "标题不可以为空";
                        return result;
                    }

                    if (entity.Photo == null || entity.Photo.Trim() == "")
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "图片不可为空";
                        return result;
                    }
                }

                #endregion

                //商场层，只能修改公共库精商品的首页展示字段
                if (entity.MallID > 0 && entity.LinkedID > 0)
                {
                    var updateEntity = this.ProductChosenRep.Get(entity.ID);
                    updateEntity.IsDisplayOnIndex = entity.IsDisplayOnIndex;
                    this.ProductChosenRep.UpdateOne(x => x.ID == updateEntity.ID, updateEntity);

                }
                else
                {
                    this.ProductChosenRep.UpdateByEntity(entity);
                }

                //公共库编辑精选商品时，需要同步到各个商场
                Task.Run(() =>
                {
                    PCLSyncBusiness.GetInstance.ConductProductChosen(new List<ProductChosen>() { entity });
                });

                result.Data = true;
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }
        #endregion

        #endregion

        #region 删除操作

        public Result<bool> DelEntity(long id, long mallId)
        {
            var result = new Result<bool>();
            try
            {
                var productChosen = this.ProductChosenRep.Get(x=>x.ID==id&& x.MallID== mallId);

                //商场层禁止删除公共库精选商品
                if (productChosen.MallID > 0 && productChosen.LinkedID > 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "该精选商品属于公共库精选商品，禁止操作";
                    return result;
                }

                var updatedItem = this.ProductChosenRep.FindOneAndUpdate((x => x.ID == id), u => u.Set(x => x.Status, Status.Deleted));

                //公共库编辑精选商品时，需要同步到各个商场
                Task.Run(() =>
                {
                    PCLSyncBusiness.GetInstance.ConductProductChosen(new List<ProductChosen>() { updatedItem });
                });

                result.Data = true;
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result DelBacth(ChoseDeleteBatchRequest request) {
            var result = new Result();
            var productChosens = this.ProductChosenRep.GetList(x=>request.ItemIds.Contains(x.ID));
            var pclChosens= productChosens.Where(x => x.MallID > 0 && x.LinkedID > 0).ToList();
            if (pclChosens.Count>0) {
                result.Code = CodeEnum.Error;
                result.Message = $"存在属于公共库精选商品，禁止操作：{string.Join(",", pclChosens.Select(x => x.Name).ToList())}";
                return result;
            }

            var updatedItem = this.ProductChosenRep.UpdateMany((x => request.ItemIds.Contains( x.ID)), u => u.Set(x => x.Status, Status.Deleted));
            return result;
        }
        #endregion

        #region 商品节点移动(上移、下移、拖拽)

        /// <summary>
        /// 商品节点移动(上移、下移、拖拽)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<bool> ChangeItemSort(ChangeItemSortModel request)
        {
            var result = new Result<bool>();

            #region 基础数据验证
            var prdChosenSource = this.ProductChosenRep.Get(request.SourceID);
            var prdChosenTarget = this.ProductChosenRep.Get(request.TargetID);
            if (prdChosenSource == null || prdChosenTarget == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "数据查询失败";
                return result;
            }

            if (prdChosenSource.CategoryID != prdChosenTarget.CategoryID)
            {
                result.Code = CodeEnum.Error;
                result.Message = "不能跨分类排序";
                return result;
            }
            //商场层禁止移动，拖拽来改变精选商品的排序
            if (prdChosenSource.MallID > 0 && (prdChosenSource.LinkedID > 0 || prdChosenTarget.LinkedID > 0))
            {
                result.Code = CodeEnum.Error;
                result.Message = "该精选商品属于公共库精选商品，禁止操作";
                return result;
            }
            //如果rank值一样，则重置其下所有精选商品排序
            List<ProductChosen> allChosenList = null;
            if (prdChosenSource.Rank == prdChosenTarget.Rank)
            {
                //在精选商品排序错误时，重新对其进行排序
                allChosenList = ChosenItemSortReset(prdChosenSource.MallID, prdChosenSource.CategoryID, prdChosenSource, prdChosenTarget);
                //result.Code = CodeEnum.Error;
                //result.Message = "数据异常，请联系管理员";
                //return result;
            }
            #endregion

            try
            {
                //获取移动的商品Rank值之间的所有精选商品数据，包含移动的商品数据本身
                var incluedPrdChosenList = this.ProductChosenRep.GetList(
                x => x.MallID == prdChosenSource.MallID
                && x.CategoryID == prdChosenSource.CategoryID
                && x.Rank >= (prdChosenSource.Rank <= prdChosenTarget.Rank ? prdChosenSource.Rank : prdChosenTarget.Rank)
                && x.Rank <= (prdChosenSource.Rank <= prdChosenTarget.Rank ? prdChosenTarget.Rank : prdChosenSource.Rank)
                && x.Status == Status.Normal, sortExp: x => x.Rank);

                //考虑到Rank的不连续性 和 已经被删除的数据的rank占用问题，所以不用rank+1的方式，而是逐条替换
                int length = incluedPrdChosenList.Count;
                if (prdChosenSource.Rank > prdChosenTarget.Rank)//表示从下(大)往上(小)移动，则每次与后面一条数据交换rank
                {
                    prdChosenSource.Rank = incluedPrdChosenList[0].Rank;
                    this.ProductChosenRep.UpdateByEntity(prdChosenSource);

                    for (int i = 0; i < length - 1; i++)
                    {
                        incluedPrdChosenList[i].Rank = incluedPrdChosenList[i + 1].Rank;

                        this.ProductChosenRep.UpdateByEntity(incluedPrdChosenList[i]);
                    }

                }
                else//表示从上(小)往下(大)移动
                {
                    prdChosenSource.Rank = incluedPrdChosenList[length - 2].Rank;
                    this.ProductChosenRep.UpdateByEntity(prdChosenSource);

                    for (int i = length - 2; i > 0; i--)
                    {
                        incluedPrdChosenList[i].Rank = incluedPrdChosenList[i - 1].Rank;

                        this.ProductChosenRep.UpdateByEntity(incluedPrdChosenList[i]);
                    }
                }

                //重新换取移动过的所有精选商品数据，作同步排序到各个商场的操作
                if (prdChosenSource.MallID == 0 && (prdChosenSource.ProductSource == Enum.ProductSource.PublicProduct && prdChosenTarget.ProductSource == Enum.ProductSource.PublicProduct))
                {
                    if (allChosenList != null)
                    {
                        incluedPrdChosenList = allChosenList;
                    }
                    var pclproductChosenIDs = incluedPrdChosenList.Select(x => x.ID).ToList();

                    var pclproductChosenList = this.ProductChosenRep.GetList(x => pclproductChosenIDs.Contains(x.ID));

                    Task.Run(() =>
                    {
                        PCLSyncBusiness.GetInstance.ConductProductChosen(pclproductChosenList);
                    });
                }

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
        /// 在精选商品排序错误时，重新对其进行排序
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="categoryID">精选商品分类ID</param>
        /// <param name="prdChosenSource">源精选商品</param>
        /// <param name="prdChosenTarget">目标精选商品</param>
        private List<ProductChosen> ChosenItemSortReset(long mallID, long categoryID
            , ProductChosen prdChosenSource, ProductChosen prdChosenTarget)
        {
            //获取当前精选商品分类下所有的精选商品，重全部重新排序
            List<ProductChosen> chosenList = ProductChosenRep.GetList(x => x.MallID == mallID && x.CategoryID == categoryID
            && x.Status == Status.Normal);
            if (chosenList == null || chosenList.Count == 0) { return chosenList; }
            chosenList = chosenList.OrderBy(x => x.Rank).ThenByDescending(x => x.UpdateTime).ToList();

            #region 重新排列该分类下所有精选商品
            int rank = 1;
            foreach (var chosen in chosenList)
            {
                if (prdChosenSource != null && chosen.ID == prdChosenSource.ID)
                {
                    prdChosenSource.Rank = rank;
                }
                else if (prdChosenTarget != null && chosen.ID == prdChosenTarget.ID)
                {
                    prdChosenTarget.Rank = rank;
                }

                ProductChosenRep.UpdateOne(x => x.ID == chosen.ID, u => u.Set(x => x.Rank, rank));

                rank++;
            }
            #endregion

            return chosenList;
        }

        #endregion
    }
}
