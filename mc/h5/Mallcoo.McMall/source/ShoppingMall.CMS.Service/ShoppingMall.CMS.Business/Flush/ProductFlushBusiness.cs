using MongoDB.Repository;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using ShoppingMall.Repository;
using System.Data.SqlClient;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Enum;
using Mc.HF.Staging.Client.Factories;
using Mc.HF.Staging;
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.Web.Util;
using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.SS.Formula.Functions;
using static MongoDB.Driver.WriteConcern;
using static ShoppingMall.General.SkuSyncBusiness;

namespace ShoppingMall.CMS.Business.Flush
{
    /// <summary>
    /// 商品刷数据
    /// </summary>
    public class ProductFlushBusiness
    {
        #region GetInstance
        private static Lazy<ProductFlushBusiness> _lazy = new Lazy<ProductFlushBusiness>(() => { return new ProductFlushBusiness(); });
        public static ProductFlushBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private ProductFlushBusiness() { }
        #endregion

        #region 仓储

        CustomActivityRepository customActivityRep => MongoDB.Repository.RepositoryContainer.Resolve<CustomActivityRepository>();
        WineCellarRepository wineCellarRep => MongoDB.Repository.RepositoryContainer.Resolve<WineCellarRepository>();

        CustomStatisticsRepository customStatisticsRep => MongoDB.Repository.RepositoryContainer.Resolve<CustomStatisticsRepository>();

        CustomOrderRepository customOrderRep => MongoDB.Repository.RepositoryContainer.Resolve<CustomOrderRepository>();

        InviteRecordRepository inviteRecordRep => MongoDB.Repository.RepositoryContainer.Resolve<InviteRecordRepository>();

        ProductSkuHistoryRepository productSkuHistoryRep => MongoDB.Repository.RepositoryContainer.Resolve<ProductSkuHistoryRepository>();
        ProductSaleCountHistoryRepository productSaleCountHistoryRep => MongoDB.Repository.RepositoryContainer.Resolve<ProductSaleCountHistoryRepository>();

        /// <summary>
        /// 公共商品库同步配置
        /// </summary>
        ProductSyncConfigRepository productSyncConfigRep => MongoDB.Repository.RepositoryContainer.Resolve<ProductSyncConfigRepository>();

        ProductPickUpConfigRepository productPickUpConfigRep => MongoDB.Repository.RepositoryContainer.Resolve<ProductPickUpConfigRepository>();

        ProductExpandRepository productExpandRep => MongoDB.Repository.RepositoryContainer.Resolve<ProductExpandRepository>();

        PhotoRepository photoRep => MongoDB.Repository.RepositoryContainer.Resolve<PhotoRepository>();

        #endregion

        /// <summary>
        /// 每次最多获取的数据条数
        /// </summary>
        private const int PAGE_SIZE = 500;

        /// <summary>
        /// 刷数据
        /// </summary>
        public void Flush()
        {
            Console.WriteLine("开始刷数据流程， 请静候佳音");
            Console.WriteLine("----------------------------------------");

            try
            {
                using (UnitOfWork context = new UnitOfWork())
                {
                    SetProductSaleCount(context, 1);
                }

                Console.WriteLine("恭喜，流程全部完成！");
            }
            catch (Exception ex)
            {
                Console.WriteLine("执行报错，错误信息：{0}", ex);
            }
        }
        private void SetProductSaleCount(UnitOfWork context, int pageIndex)
        {
            Console.WriteLine("开始设置商品表的SaleCount（第{0}页的{1}条数据）", pageIndex, PAGE_SIZE);

            List<Product> productList = context.ProductRep.GetList(x => true, o => o.OrderBy(m => m.ID), pageIndex: pageIndex, pageSize: PAGE_SIZE).ToList();
            if (productList == null || productList.Count == 0) { Console.WriteLine("未获取到商品"); return; }

            IEnumerable<long> productIDs = productList.Select(x => x.ID);
            var saleCountDic = GetSaleCount(context, productIDs);

            foreach (var product in productList)
            {
                var productSaleCount = saleCountDic.ContainsKey(product.ID) ? saleCountDic[product.ID] : 0;

                if (productSaleCount > 0)
                {
                    product.SaleCount = productSaleCount;

                    context.ProductRep.Update(product);
                }
            }
            context.ProductRep.Save();

            Console.WriteLine("本批次商品的SaleCount更新完成");

            #region 开始下一批次的数据处理
            if (productList.Count >= PAGE_SIZE)
            {
                pageIndex += 1;
                SetProductSaleCount(context, pageIndex);
            }
            #endregion
        }

        /// <summary>
        /// 获取销量
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pidList"></param>
        /// <returns></returns>
        public Dictionary<long, long> GetSaleCount(UnitOfWork work, IEnumerable<long> pidList)
        {
            Dictionary<long, long> SaleCountDic = new Dictionary<long, long>();

            var skuDic = work.ProductSpec.GetList(x => pidList.Contains(x.ProductID) && x.Status == Mallcoo.Lib.Enum.Status.Normal).GroupBy(x => x.ProductID).ToDictionary(x => x.Key);

            foreach (var item in skuDic)
            {
                if (SaleCountDic.ContainsKey(item.Key) == false)
                {
                    SaleCountDic.Add(item.Key, item.Value.Sum(x => x.SaleCount));
                }
            }

            return SaleCountDic;
        }


        /// <summary>
        /// 批次数据调整
        /// </summary>
        public void UpdateBatch(long id, decimal price)
        {
            using (var context = new EFContext())
            {
                context.Database.ExecuteSqlCommand($"update sku_price_daily set guide_price={price} where id={id};", new SqlParameter[0]);
                //context.Database.ExecuteSqlCommand("update product_sale_total set batch=right(batch, 3) where length(batch)>3;", new SqlParameter[0]);
                //context.Database.ExecuteSqlCommand("update product_sale_detail set batch=right(batch, 3) where length(batch)>3;", new SqlParameter[0]);
                //context.Database.ExecuteSqlCommand("update product_sale_daily set batch=right(batch, 3) where length(batch)>3;", new SqlParameter[0]);
            }
        }

        public void UpdateActType()
        {
            customActivityRep.UpdateMany(x => x.ActType != Enum.Custom.ActTypeEnum.Creation, x => x.Set(t => t.ActType, Enum.Custom.ActTypeEnum.Normal));
            wineCellarRep.UpdateMany(x => x.ActType != Enum.Custom.ActTypeEnum.Creation, x => x.Set(t => t.ActType, Enum.Custom.ActTypeEnum.Normal));
            customStatisticsRep.UpdateMany(x => x.ActType != Enum.Custom.ActTypeEnum.Creation, x => x.Set(t => t.ActType, Enum.Custom.ActTypeEnum.Normal));
            customOrderRep.UpdateMany(x => x.ActType != Enum.Custom.ActTypeEnum.Creation, x => x.Set(t => t.ActType, Enum.Custom.ActTypeEnum.Normal));

        }


        /// <summary>
        /// 酉无忌刷数据
        /// </summary>
        /// <param name="mallId"></param>
        public void ProductFlush(long mallId, long productId, int saleCount)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                work.ProductRep.FlushSaleCount(mallId, productId, saleCount);
            }


        }


        /// <summary>
        /// 商品上下架数据刷新
        /// </summary>
        public void ProductHistoryFlush()
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                int count = SaveProductHistory(work, 1, 0);
            }
        }

        private int SaveProductHistory(UnitOfWork work, int pageIndex, int count)
        {
            var products = work.ProductRep.GetList(x => x.Status != Mallcoo.Lib.Enum.Status.Deleted && x.MallID > 0).OrderBy(x => x.ID).Skip((pageIndex - 1) * 1000).Take(1000)
                .Select(x => new
                {
                    x.ID,
                    x.Name,
                    x.MallID,
                    x.ShopID,
                    x.UpdateTime,
                    x.OnSaleTime,
                    x.OnSaleStatus,
                    x.Updator,
                    x.UpdatorID
                })
                .ToList();
            var productIds = products.Select(x => x.ID).ToList();
            var product_specs = work.ProductSpec.GetList(x => productIds.Contains(x.ProductID)).Select(x => new
            {
                x.ProductID,
                x.PropertyValueIds,
                x.PropertyValueNames,
                x.IsSale
            }).ToList();
            foreach (var product in products)
            {
                var productHistoryList = new List<ProductSkuHistory>();
                var productSpecs = product_specs.Where(x => x.ProductID == product.ID).ToList();
                foreach (var item in productSpecs)
                {
                    var dataOperateType = product.OnSaleStatus == Enum.OnSaleStatus.OnSale ? DataOperateType.Online : DataOperateType.Offline;
                    var entity = new ProductSkuHistory(product.MallID, product.ShopID, product.ID, product.Name, item.PropertyValueIds
                               , item.PropertyValueNames, dataOperateType, product.Updator, product.UpdatorID);
                    entity.OperateTime = product.OnSaleTime.HasValue ? product.OnSaleTime.Value : product.UpdateTime;
                    productHistoryList.Add(entity);
                }
                Console.WriteLine($"正在处理第{++count}条商品数据");

                productSkuHistoryRep.SaveHistoryList(productHistoryList);
            }

            if (products.Count == 1000)
            {
                SaveProductHistory(work, ++pageIndex, count);
            }
            return count;

        }

        public void UpdateSpecCode(long productId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                work.ProductSpec.UpdateCode(productId);
            }
        }

        /// <summary>
        /// 统计商品每日销量
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="day"></param>
        /// <returns></returns>
        public string SaveProductSaleCountHistory(long mallId, int day = 1)
        {
            var time = DateTime.Now.AddDays(-day);
            var tup = TimeHelper.GetTimeByDay(time);
            using (UnitOfWork work = new UnitOfWork())
            {
                var order_query = (from a in work.OrderRep.GetReadOnlyDbSet().AsNoTracking().Where(x => x.MallID == mallId
                             && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.OrderStatus != Enum.OrderStatus.Unpay && x.OrderStatus != Enum.OrderStatus.SystemClose && x.OrderStatus != Enum.OrderStatus.AuditClose)
                                   join b in work.OrderDetailRep.GetReadOnlyDbSet().AsNoTracking() on a.ID equals b.OrderID
                                   where a.PayTime >= tup.Item1 && a.PayTime <= tup.Item2 && b.OrderMode == OrderMode.Order
                                   select new
                                   {
                                       b.ProductID,
                                       b.ShopID,
                                       b.Quantity
                                   }).ToList();
                var return_query = (from a in work.ReturnOrderRep.GetReadOnlyDbSet().AsNoTracking().Where(x => x.MallID == mallId
                                  && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ReturnOrderStatus == Enum.ReturnOrderStatus.Returned)
                                    join b in work.OrderDetailRep.GetReadOnlyDbSet().AsNoTracking() on a.ReturnOrderDetailID equals b.ID
                                    where a.ReturnedTime >= tup.Item1 && a.ReturnedTime <= tup.Item2 && b.OrderMode == OrderMode.ReplenishOrder
                                    select new
                                    {
                                        ProductID = b.ProductID,
                                        b.ShopID,
                                        Quantity = -b.BackQuantity
                                    }).ToList();

                var list = order_query;
                list.AddRange(return_query);
                var gpList = (from a in list
                              group a by a.ProductID into g
                              select new
                              {
                                  ProductID = g.Key,
                                  ShopID = g.FirstOrDefault().ShopID,
                                  Quantity = g.Sum(x => x.Quantity)
                              }).ToList();
                foreach (var item in gpList)
                {
                    productSaleCountHistoryRep.InsertData(mallId, item.ShopID, item.ProductID, item.Quantity, time);
                }
            }
            return $"MallID-{mallId},{day}天前，商品销量完成";
        }


        /// <summary>
        /// 删除商场公共库同步渠道
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        public void DelProductSyncConfig(long mallId, long id)
        {
            productSyncConfigRep.DeleteOne(x => x.MallId == mallId && x.ID == id);
        }

        public string UpdateProductShopId(Stream fs, string fileExt, long mallID, long shopID)
        {
            IWorkbook workbook;
            if (fileExt == ".xlsx") { workbook = new XSSFWorkbook(fs); }
            else if (fileExt == ".xls") { workbook = new HSSFWorkbook(fs); }
            else { workbook = null; }
            if (workbook == null)
            {
                return "文件格式不正确";
            }
            ISheet sheet = workbook.GetSheetAt(0);
            var str = "执行结束：";
            using (UnitOfWork work = new UnitOfWork())
            {
                for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
                {
                    var productName = sheet.GetRow(i).GetCell(1) == null ? "" : sheet.GetRow(i).GetCell(1).ToString();
                    var productCode = sheet.GetRow(i).GetCell(2) == null ? "" : sheet.GetRow(i).GetCell(2).ToString();
                    var shopId = sheet.GetRow(i).GetCell(5) == null ? "" : sheet.GetRow(i).GetCell(5).ToString();
                    long sId = 0;
                    long.TryParse(shopId, out sId);
                    if (sId <= 0)
                    {
                        str += $"第{i}行执行失败";
                        continue;
                    }
                    var product = work.ProductRep.Get(x => x.MallID == mallID && x.Name == productName && x.Code == productCode);
                    if (product == null)
                    {
                        str += $"第{i}行执行失败-未查询到商品信息";
                        continue;
                    }
                    product.ShopID = sId;
                    work.ProductRep.Update(product);
                    var productSpecs = work.ProductSpec.GetListByProductID(product.ID).ToList();
                    foreach (var item in productSpecs)
                    {
                        item.ShopID = sId;
                        work.ProductSpec.Update(item);
                    }
                    productPickUpConfigRep.UpdateMany(x => x.ProductID == product.ID, x => x.Set(t => t.ShopID, sId));
                    productExpandRep.UpdateMany(x => x.ProductId == product.ID, x => x.Set(t => t.ShopId, sId));
                    productSaleCountHistoryRep.UpdateMany(x => x.ProductID == product.ID, x => x.Set(t => t.ShopID, sId));
                    productSkuHistoryRep.UpdateMany(x => x.ProductID == product.ID, x => x.Set(t => t.ShopID, sId));
                    work.Save();
                    str += $"第{i}行执行成功";
                }
            }
            return str;
        }

        /// <summary>
        /// 更新图片
        /// </summary>
        /// <param name="delId"></param>
        /// <param name="newId"></param>
        public void UpdatePhote(long delId, long newId)
        {
            if (delId > 0)
            {
                photoRep.DeleteOne(x => x.ID == delId);
            }
            if (newId > 0)
            {
                photoRep.UpdateOne(x => x.ID == newId, x => x.Set(t => t.IsDefault, true));
            }
        }

        /// <summary>
        /// 纠正券商品库存
        /// </summary>
        /// <param name="storeCount"></param>
        /// <param name="productId"></param>
        /// <param name="specId"></param>
        /// <returns></returns>
        public bool UpdateStore(int storeCount, long productId, long specId)
        {

            using (UnitOfWork work = new UnitOfWork())
            {
                var isOk = work.ProductSpec.UpdateInventory(-storeCount, productId, specId);
                work.Save();
                return isOk;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="url"></param>
        public void UpdatePhoto(long id, string url)
        {
            photoRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.Url, url));
        }

        public string UpOpenServiceLabel(long mallId)
        {
            productExpandRep.UpdateMany(x => x.MallId == mallId, x => x.Set(t => t.OpenServiceLabel, true));
            return "ok";
        }

        /// <summary>
        /// 更新商品每日商品销量数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        public void UpdateDailySaleProduct(long mallId, string date)
        {
            var now = Convert.ToDateTime(date);
            var tup = TimeHelper.GetTimeByDay(now.AddDays(-1));

            string dateStr = tup.Item1.ToString("yyyyMMdd");
            using (UnitOfWork work = new UnitOfWork())
            {
                var order_query = (from a in work.OrderRep.GetReadOnlyDbSet().AsNoTracking().Where(x => x.MallID == mallId
                            && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.OrderStatus != Enum.OrderStatus.Unpay && x.OrderStatus != Enum.OrderStatus.SystemClose && x.OrderStatus != Enum.OrderStatus.AuditClose)
                                   join b in work.OrderDetailRep.GetReadOnlyDbSet().AsNoTracking() on a.ID equals b.OrderID
                                   where a.PayTime >= tup.Item1 && a.PayTime <= tup.Item2 && b.OrderMode == OrderMode.Order
                                   select new
                                   {
                                       b.ProductID,
                                       b.ShopID,
                                       b.Quantity
                                   }).ToList();
                var return_query = (from a in work.ReturnOrderRep.GetReadOnlyDbSet().AsNoTracking().Where(x => x.MallID == mallId
                                  && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ReturnOrderStatus == Enum.ReturnOrderStatus.Returned)
                                    join b in work.OrderDetailRep.GetReadOnlyDbSet().AsNoTracking() on a.ReturnOrderDetailID equals b.ID
                                    where a.ReturnedTime >= tup.Item1 && a.ReturnedTime <= tup.Item2 && b.OrderMode == OrderMode.ReplenishOrder
                                    select new
                                    {
                                        ProductID = b.ProductID,
                                        b.ShopID,
                                        Quantity = -b.BackQuantity
                                    }).ToList();

                var list = order_query;
                list.AddRange(return_query);
                var gpList = (from a in list
                              group a by a.ProductID into g
                              select new
                              {
                                  ProductID = g.Key,
                                  ShopID = g.FirstOrDefault().ShopID,
                                  Quantity = g.Sum(x => x.Quantity)
                              }).ToList();

                foreach (var item in gpList)
                {
                    productSaleCountHistoryRep.InsertData(mallId, item.ShopID, item.ProductID, item.Quantity,now.AddDays(-1));
                }
            }
        }
    }
}
