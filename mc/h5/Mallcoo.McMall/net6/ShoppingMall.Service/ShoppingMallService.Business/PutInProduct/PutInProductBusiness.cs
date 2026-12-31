using ShoppingMall.ContractModel;
using ShoppingMall.Service.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using ShoppingMall.Web.Util;
using ShoppingMall.Repository;
using ShoppingMall.Entity;
using ShoppingMall.ContractModel.PutInProduct;
using ShoppingMall.Enum.PutInProduct;

namespace ShoppingMallService.Business
{
    public class PutInProductBusiness
    {
        #region GetInstance

        private static Lazy<PutInProductBusiness> _instance = new Lazy<PutInProductBusiness>(() => new PutInProductBusiness());
        public static PutInProductBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        #endregion

        public PutInProductResponse PutInProductStock(PutInProductRequest request)
        {
            var res = new PutInProductResponse();
            //基础数据验证
            request.Verification();
            using (var work = new UnitOfWork())
            {
                var result = DeuctInventory(work, request);
                if (result.Count != 0)
                {
                    res.ErrorList = result.Select(o => new ErrorInfo
                    {
                        ProductId = o.ProductID,
                        SpecId = o.SkuID
                    }).ToList();
                }
                else
                { //返回投放记录数据 
                    var putInProducts = work.PutInProductRep.GetList(o => o.MallID == request.MallID && o.ThirdID == request.ThirdID && o.PutType == (PutTypeEnum)request.PutType && o.Status == Mc.Mall.Enum.Status.Normal).ToList();
                    res.putInItems = (from t in putInProducts
                                      select new PutInItem
                                      {
                                          ID = t.ID,
                                          ProductSource = t.ProductSource,
                                          ChildItemId = t.ChildItemId,
                                          MallID = t.MallID,
                                          ProductID = t.ProductID,
                                          ShopID = t.ShopID,
                                          SkuID = t.SkuID,
                                          StoreCount = t.StoreCount,
                                          StoreOverCount = t.StoreOverCount
                                      }).ToList();
                }

                return res;
            }

        }
        private List<PutInProduct> DeuctInventory(UnitOfWork work, PutInProductRequest request)
        {
            List<PutInProduct> addItems = new List<PutInProduct>();
            List<PutInProduct> updItems = new List<PutInProduct>();
            List<PutInProduct> delItems = new List<PutInProduct>();

            GetDeuctInventoryParam(request, addItems, updItems, delItems);
            return work.PutInProductRep.DeuctInventory(request.MallID, addItems, updItems, delItems);

        }

        /// <summary>
        /// 获取投放记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public List<PutInProduct> GetPutInProduct(GetPutInProductRequest request)
        {
            request.Verify();
            if (string.IsNullOrEmpty(request.ThirdID) && request.PutInIds != null && request.PutInIds.Where(o => o != 0).Count() == 0)
            {
                return new List<PutInProduct>();
            }
            using (var work = new UnitOfWork())
            {
                if (request.PutInIds != null && request.PutInIds.Count > 0)
                {
                    var query = work.PutInProductRep.GetList(o => o.MallID == request.MallId && o.PutType == (PutTypeEnum)request.PutType && o.Status == Mc.Mall.Enum.Status.Normal && request.PutInIds.Contains(o.ID));
                    return query.ToList();
                }
                else
                {
                    var query = work.PutInProductRep.GetList(o => o.MallID == request.MallId && o.ThirdID == request.ThirdID && o.PutType == (PutTypeEnum)request.PutType && o.Status == Mc.Mall.Enum.Status.Normal);
                    return query.ToList();
                }
            }
        }

        /// <summary>
        /// 获取扣库存 参数
        /// </summary>
        /// <param name="request"></param>
        /// <param name="addItems"></param>
        /// <param name="updItems"></param>
        /// <param name="delItems"></param>
        private void GetDeuctInventoryParam(PutInProductRequest request, List<PutInProduct> addItems, List<PutInProduct> updItems, List<PutInProduct> delItems)
        {
            if (request.AddCollection != null)
            {
                foreach (var item in request.AddCollection)
                {
                    addItems.Add(new PutInProduct
                    {
                        MallID = request.MallID,
                        ProductID = item.ProductID,
                        PutType = (PutTypeEnum)request.PutType,
                        ShopID = item.ShopID,
                        ProductSource = item.ProductSource,
                        StoreCount = item.Stock,
                        SkuID = item.SkuID,
                        StoreOverCount = item.Stock,
                        ThirdID = request.ThirdID,
                        ThirdName = request.ThirdName,
                        ChildItemId = item.ChildItemId,
                        CreateTime = request.OperateTime,
                        Creator = request.Operater,
                        CreatorId = request.OperaterID,
                        UpdateTime = request.OperateTime,
                        Updator = request.Operater,
                        UpdatorID = request.OperaterID
                    });
                }
            }
            GetParam(request, request.UpdCollection, updItems);
            GetParam(request, request.DelCollection, delItems);
        }

        private void GetParam(PutInProductRequest request, IEnumerable<BaseItem> baseItems, List<PutInProduct> Items)
        {
            if (baseItems != null)
            {
                foreach (var item in baseItems)
                {
                    Items.Add(new PutInProduct
                    {
                        MallID = request.MallID,
                        ProductID = item.ProductID,
                        PutType = (PutTypeEnum)request.PutType,
                        ShopID = item.ShopID,
                        StoreCount = item.Stock,
                        SkuID = item.SkuID,
                        StoreOverCount = item.Stock,
                        ThirdID = request.ThirdID,
                        ThirdName = request.ThirdName,
                        ChildItemId = item.ChildItemId,
                        CreateTime = request.OperateTime,
                        Creator = request.Operater,
                        CreatorId = request.OperaterID,
                        UpdateTime = request.OperateTime,
                        Updator = request.Operater,
                        UpdatorID = request.OperaterID
                    });
                }
            }
        }
    }
}
