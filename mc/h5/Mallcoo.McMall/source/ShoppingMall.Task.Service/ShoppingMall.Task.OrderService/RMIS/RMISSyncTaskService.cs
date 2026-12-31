using Mallcoo.Lib.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Consume.Service.ContractModel;
using Mc.PayCenter.Protocol;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Inventory;
using ShoppingMall.Open.Repository.Mongo;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Impl.RMIS;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Request.Product;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Response.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ShoppingMall.Task.OrderService.OrderCoupon;

namespace ShoppingMall.Task.OrderService
{
    public class RMISSyncTaskService
    {

        #region GetInstance
        private static Lazy<RMISSyncTaskService> _lazy = new Lazy<RMISSyncTaskService>(() => { return new RMISSyncTaskService(); });
        public static RMISSyncTaskService GetInstance => _lazy.Value;
        private RMISSyncTaskService() { }
        #endregion


        /// <summary>
        /// 每条任务最多处理次数
        /// </summary>
        private static int ExcuteCount = 3;

        /// <summary>
        /// 每次处理的任务条数
        /// </summary>
        static int _pageSize = 100;

        #region 仓储
        private static RMISSyncTaskRepository taskRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<RMISSyncTaskRepository>();
            }
        }
        private static ProductChosenRepository ProductChosenRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ProductChosenRepository>();
            }
        }


        private static MallConfigRepository MallConfigRep
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MallConfigRepository>(); }
        }

        private static ProductExpandRepository productExpandRep => MongoDB.Repository.RepositoryContainer.Resolve<ProductExpandRepository>();
        #endregion

        public  void StartJob()
        {
            string tracId = Guid.NewGuid().ToString("n");
            var taskList = taskRep.GetList(filterExp: x => x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ExcuteCount < ExcuteCount, limit: _pageSize);
            if (taskList == null || taskList.Count == 0)
            {
                return;
            }

            var productIds = taskList.Select(x => x.ProductID).Distinct().ToList();

            List<Product> productAllInTask = new List<Product>();
            List<ProductSpec> productSpecAllInTask = new List<ProductSpec>();
            List<ProductSpecExpenses> productSpecExpAllInTask = new List<ProductSpecExpenses>();
            Dictionary<long, IGrouping<long, Product>> productListByMall = new Dictionary<long, IGrouping<long, Product>>();
            Dictionary<long, IGrouping<long, ProductSpec>> productSpecListByMall = new Dictionary<long, IGrouping<long, ProductSpec>>();
            Dictionary<long, IGrouping<long, ProductSpecExpenses>> producSpecExpByMall = new Dictionary<long, IGrouping<long, ProductSpecExpenses>>();
            var productExpandList = productExpandRep.GetList(x => productIds.Contains(x.ProductId));
            ///绑定第三方sku不做更新
            var thirdProductIds= productExpandList.Where(x=>x.ThirdSkuList!=null &&x.ThirdSkuList.Count>0).Select(x=>x.ProductId).ToList();
            using (UnitOfWork work = new UnitOfWork())
            {
                productAllInTask = work.ProductRep.GetList(x => productIds.Contains(x.ID) && !thirdProductIds.Contains(x.ID)).ToList();
               
                productListByMall = productAllInTask.GroupBy(x => x.MallID).ToDictionary(x => x.Key);

                productSpecAllInTask = work.ProductSpec.GetList(x => productIds.Contains(x.ProductID) && x.Status == Status.Normal).ToList();
                productSpecListByMall = productSpecAllInTask.GroupBy(x => x.MallID).ToDictionary(x => x.Key);

                productSpecExpAllInTask = work.ProductSpecExpenses.GetList(x => productIds.Contains(x.ProductID) && x.Status == Status.Normal).ToList();
                producSpecExpByMall = productSpecExpAllInTask.GroupBy(x => x.MallID).ToDictionary(x => x.Key);
            }

            List<GetPrdBaseInfo_Model> prdBaseInfoList = new List<GetPrdBaseInfo_Model>();
            List<GetPriceAndStore> priceAndStoreList = new List<GetPriceAndStore>();
            foreach (var productSpecList in productSpecListByMall)
            {
                var rmisGCodes = productSpecList.Value.Select(x => x.Code).Distinct().ToList();

                #region 获取商品基础信息

                GetPrdBaseInfoRequest request = new GetPrdBaseInfoRequest()
                {
                    IsNotPage = true,
                    Tag = new ThirdParty.Service.Model.RMIS.Tag()
                    {
                        GdsCode = string.Join(",", rmisGCodes)
                    }
                };

                var getPrdBaseInfoRes = RMIS_ProductService.GetInstance.GetPrdBaseInfo(productSpecList.Key, request);
                Loger.GetInstance.LogInfo($"获取昂捷商品信息：sku 为{JsonConvert.SerializeObject(rmisGCodes)},接口返回结果：{JsonConvert.SerializeObject(getPrdBaseInfoRes)}", tracId);

                //若接口调用失败，则直接等待下次执行
                if (!getPrdBaseInfoRes.IsSuccess) {
                    return;
                }
                if (getPrdBaseInfoRes.IsSuccess && getPrdBaseInfoRes.ObjectData != null && getPrdBaseInfoRes.ObjectData.ReturnObject != null && getPrdBaseInfoRes.ObjectData.ReturnObject.Count > 0)
                {
                    prdBaseInfoList.AddRange(getPrdBaseInfoRes.ObjectData.ReturnObject);
                }
                #endregion

                #region 获取商品价格库存

                GetProductPriceAndStoreRequest stockRequest = new GetProductPriceAndStoreRequest()
                {
                    IsNotPage = true,
                    Tag = new ThirdParty.Service.Model.RMIS.Tag()
                    {
                        GdsCode = string.Join(",", rmisGCodes),
                        StoreId = RMIS_APIUtil.GetInstance.GetStoreID(productSpecList.Key, MallConfigRep.GetByMallID),
                    }
                };

                var getPrdPriceAndStoreRes = RMIS_ProductService.GetInstance.GetPrdPriceAndStore(productSpecList.Key, stockRequest);

                if (getPrdPriceAndStoreRes.IsSuccess && getPrdPriceAndStoreRes.ObjectData != null && getPrdPriceAndStoreRes.ObjectData.ReturnObject != null && getPrdPriceAndStoreRes.ObjectData.ReturnObject.Count > 0)
                {
                    priceAndStoreList.AddRange(getPrdPriceAndStoreRes.ObjectData.ReturnObject);
                }

                #endregion
            }
            Loger.GetInstance.LogInfo($"本次执行任务数量：{taskList.Count},具体数据为：{JsonConvert.SerializeObject(taskList)}", tracId);
            foreach (var task in taskList)
            {

                #region 基础数据匹配和校验

                if (thirdProductIds.Contains(task.ProductID)) {
                    Loger.GetInstance.LogInfo($"当前商品为组合商品，不做商品同步：{task.ProductID}", tracId);
                    SyncSuccess(task.ID, "当前商品为组合商品，不做商品同步", ExcuteCount);
                    continue;
                }
                var product = productAllInTask.FirstOrDefault(x => x.ID == task.ProductID);
                if (product == null)
                {
                    Loger.GetInstance.LogError($"未找到商品信息task：{JsonConvert.SerializeObject(task)}", tracId);
                    SyncFail(task.ID, "未找到对应商品数据");
                    continue;
                }
                if (product.Status == Status.Deleted)
                {
                    DeleteTask(task.ID);
                    continue;
                }

                //同个商品会有多个 sku 
                var productSpecList = productSpecAllInTask.Where(x => x.ProductID == product.ID).ToList();
                if (productSpecList.Count == 0)
                {
                    Loger.GetInstance.LogError($"未找到商品规格信息product：{JsonConvert.SerializeObject(product)}", tracId);
                    SyncFail(task.ID, "未找到对应规格数据");
                    continue;
                }

                var productSpecExpList = productSpecExpAllInTask.Where(x => x.ProductID == product.ID).ToList();
                if (productSpecExpList.Count == 0)
                {
                    Loger.GetInstance.LogError($"未找到对应规格价格数据product：{JsonConvert.SerializeObject(product)}", tracId);
                    SyncFail(task.ID, "未找到对应规格价格数据");
                    continue;
                }

                foreach (var productSpec in productSpecList)
                {
                    var productSpecExp = productSpecExpList.FirstOrDefault(x => x.ProductSpecID == productSpec.ID);
                    if (productSpecExp == null)
                    {
                        Loger.GetInstance.LogError($"未找到对应规格价格数据productSpec：{JsonConvert.SerializeObject(productSpec)}", tracId);
                        continue;
                    }
                    GetPrdBaseInfo_Model rmis_PrdBaseInfo = prdBaseInfoList.FirstOrDefault(x => x.c_gcode == productSpec.Code);

                    GetPriceAndStore rmis_PrdPriceAndStore = priceAndStoreList.FirstOrDefault(x => x.c_gcode == productSpec.Code);
                    if (rmis_PrdPriceAndStore == null)
                    {
                        Loger.GetInstance.LogError($"未找到对应第三方规格数据数据productSpec：{JsonConvert.SerializeObject(productSpec)}", tracId);
                        SyncFail(task.ID, "未找到对应第三方规格数据数据");
                        continue;
                    }
                    UpdateProductInfo(rmis_PrdBaseInfo, rmis_PrdPriceAndStore, product, productSpec, productSpecExp, tracId);
                }
                SyncSuccess(task.ID, "");
                #endregion

            }
        }

        /// <summary>
        /// 更新商品相关信息
        /// </summary>
        /// <param name="rmis_PrdBaseInfo"></param>
        /// <param name="rmis_PrdPriceAndStore"></param>
        /// <param name="product"></param>
        /// <param name="productSpec"></param>
        /// <param name="productSpecExp"></param>
        private  void UpdateProductInfo(GetPrdBaseInfo_Model rmis_PrdBaseInfo, GetPriceAndStore rmis_PrdPriceAndStore, Product product, ProductSpec productSpec, ProductSpecExpenses productSpecExp, string tracId)
        {
            bool productNeedUpdate = false;
            bool productSpecNeedUpdate = false;
            bool productSpecExpNeedUpdate = false;
            try
            {
                #region 上下架、删除处理

                if (rmis_PrdBaseInfo == null)
                {
                    //作废的，或者暂停销售的商品，可能会查不到商品基础信息
                    productNeedUpdate = true;
                    product.OnSaleStatus = OnSaleStatus.Offline;
                    product.OnSaleTime = DateTime.Now;
                    product.Updator = "系统任务";
                    ProductChosenRep.UpdateIsDisplayByProductID(product.ID, false); //操作精选商品的“是否在首页显示”
                }
                else if (rmis_PrdBaseInfo.c_status == "作废" && product.Status != Status.Deleted)
                {
                    productNeedUpdate = true;
                    product.Status = Status.Deleted;
                    product.OnSaleStatus = OnSaleStatus.Offline;
                    product.OnSaleTime = DateTime.Now;
                    product.Updator = "系统任务";
                    ProductChosenRep.UpdateIsDisplayByProductID(product.ID, false); //操作精选商品的“是否在首页显示”
                }
                else if (rmis_PrdBaseInfo.c_sale_status == "暂停销售" && product.OnSaleStatus != OnSaleStatus.Offline)
                {
                    productNeedUpdate = true;
                    product.OnSaleStatus = OnSaleStatus.Offline;
                    product.OnSaleTime = DateTime.Now;
                    product.Updator = "系统任务";
                    ProductChosenRep.UpdateIsDisplayByProductID(product.ID, false); //操作精选商品的“是否在首页显示”
                }
                else if (rmis_PrdBaseInfo.c_sale_status == "正常销售" && product.OnSaleStatus != OnSaleStatus.OnSale)
                {
                    //不自动上架
                    //productNeedUpdate = true;
                    //product.OnSaleStatus = OnSaleStatus.OnSale;
                }

                #endregion

                #region 价格更新

                var c_price = Convert.ToDecimal(rmis_PrdPriceAndStore.c_price);
                if (c_price != productSpecExp.CostPrice)
                {
                    productSpecExp.CostPrice = c_price;
                    productSpecExp.SumPrice = c_price;
                    productSpecExp.Price = c_price;
                    productSpecExp.Points = 0;

                    product.Price = c_price;
                    product.Bonus = 0;//默认全金额支付

                    productNeedUpdate = true;
                    productSpecExpNeedUpdate = true;
                }

                #endregion

                #region 库存更新
                //商品编号为 0000开头的商品下单时不去校验库存数量，默认直接下单,因为0000开头编号的商品属于组合购商品
                if (rmis_PrdPriceAndStore.c_gcode.StartsWith("0000") == false)
                {
                    var c_number = Convert.ToInt64(rmis_PrdPriceAndStore.c_number);
                    if ((c_number != -1 && c_number != productSpec.StoreCount) || (c_number == -1 && productSpec.StoreCount != 0))
                    {
                        if (product.StoreCount < 0) product.StoreCount = 0;
                        long storeCount = c_number <= 0 ? 0 : c_number;
                        product.StoreCount += (storeCount - productSpec.StoreCount);
                        productSpec.StoreCount = storeCount;

                        productNeedUpdate = true;
                        productSpecNeedUpdate = true;
                    }
                }

                #endregion

                using (UnitOfWork work = new UnitOfWork())
                {
                    if (productSpecNeedUpdate)
                    {
                        productSpec.UpdateTime = DateTime.Now;
                        work.ProductSpec.Update(productSpec);
                    }
                    if (productNeedUpdate)
                    {
                        product.UpdateTime = DateTime.Now;
                        work.ProductRep.Update(product);
                    }

                    if (productSpecExpNeedUpdate)
                    {
                        productSpecExp.UpdateTime = DateTime.Now;
                        work.ProductSpecExpenses.Update(productSpecExp);
                    }

                    if (productNeedUpdate || productSpecNeedUpdate || productSpecExpNeedUpdate)
                    {
                        work.Save();
                    }
                }

                //同步商品拓展信息
                SyncProductExpand(product, rmis_PrdBaseInfo);


            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"更新商品失败:{ex.Message}——product:{JsonConvert.SerializeObject(product)}，productSpec：{JsonConvert.SerializeObject(productSpec)},productSpecExp:{JsonConvert.SerializeObject(productSpecExp)}", tracId);
            }
        }

        /// <summary>
        /// 同步商品拓展信息
        /// </summary>
        /// <param name="product"></param>
        /// <param name="skuInfo"></param>
        private  void SyncProductExpand(Product product, GetPrdBaseInfo_Model skuInfo)
        {
            decimal tax = Convert.ToDecimal(skuInfo.c_tax_rate);

            ProductExpand expand = productExpandRep.GetByProductID(product.ID);
            if (expand == null)
            {
                productExpandRep.Insert(new ProductExpand
                {
                    MallId = product.MallID,
                    ShopId = product.ShopID,
                    ProductId = product.ID,
                    OpenedPreSaleCount = false,
                    PreSaleCount = 0,
                    Tax = tax,
                    TaxCategoryCode = skuInfo.c_gds_tax_code,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now,
                    Creator = product.Creator,
                    CreatorID = product.CreatorID,
                    Updator = product.Updator,
                    UpdatorID = product.UpdatorID
                });
            }
            else
            {
                //修改信息
                productExpandRep.UpdateInfo(product.ID, tax, skuInfo.c_gds_tax_code);
            }
        }

        /// <summary>
        /// 成功处理 - 该任务表为长期任务，所以需要冻结，而不是删除
        /// </summary>
        /// <param name="id"></param>
        /// <param name="message"></param>
        private  void SyncSuccess(string id, string message,int excuteCount=1)
        {
            taskRep.UpdateOne(x => x.ID == id, RMISSyncTaskRepository.Update.Set(x => x.Message, message).Set(x => x.LastSyncTime, DateTime.Now)
                .Set(x => x.Status, Status.Freezed).Inc(x => x.ExcuteCount, excuteCount));
        }

        /// <summary>
        /// 失败处理
        /// </summary>
        /// <param name="id"></param>
        /// <param name="message"></param>
        private  void SyncFail(string id, string message)
        {
            taskRep.UpdateOne(x => x.ID == id, RMISSyncTaskRepository.Update.Set(x => x.Message, message).Inc(x => x.ExcuteCount, 1));
        }

        /// <summary>
        /// 已经删除的商品，对应的任务需要删除掉
        /// </summary>
        /// <param name="id"></param>
        private  void DeleteTask(string id)
        {
            taskRep.DeleteOne(x => x.ID == id);
        }
    }
}
