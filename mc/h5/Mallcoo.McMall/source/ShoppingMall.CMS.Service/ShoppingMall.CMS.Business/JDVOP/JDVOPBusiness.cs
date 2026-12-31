using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using NPOI.OpenXmlFormats;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.JDVOP
{
    /// <summary>
    /// JDVOP相关接口交互
    /// </summary>
    public class JDVOPBusiness
    {
        #region GetInstance
        private static Lazy<JDVOPBusiness> _instance = new Lazy<JDVOPBusiness>(() => new JDVOPBusiness());
        public static JDVOPBusiness GetInstance => _instance.Value;
        #endregion

        /// <summary>
        /// 售后回寄地址
        /// </summary>
        ReturnAddressRepository ReturnAddressRep { get { return RepositoryContainer.Resolve<ReturnAddressRepository>(); } }

        ProductExpandRepository productExpandRep => RepositoryContainer.Resolve<ProductExpandRepository>();

        /// <summary>
        /// 获取惠本地商品列表
        /// </summary>
        /// <param name="name"></param>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Result<FindSkusByGroupCodeResponse> FindSkus(string name, int pageNo = 1, int pageSize = 20)
        {
            Result<FindSkusByGroupCodeResponse> result = new Result<FindSkusByGroupCodeResponse>() { Data = new FindSkusByGroupCodeResponse() };

            JDVOPRpcResult<GoodsSearchModel> searchResponse = JDVOPService.GetInstance.GoodsSearchSku(0, name, pageSize, pageNo);
            if (!searchResponse.Success)
            {
                result.SetErrorMsg(searchResponse.ResultMessage);
                return result;
            }

            result.Data = ConvertData(searchResponse.Result);
            return result;
        }

        /// <summary>
        /// 数据转换
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        private FindSkusByGroupCodeResponse ConvertData(GoodsSearchModel data)
        {
            var res = new FindSkusByGroupCodeResponse();
            res.skuList = new List<skuItem>();
            if (data == null || data.SkuHitResultPaging == null || data.SkuHitResultPaging.PageItemTotal <= 0)
            {
                return res;
            }
            res.totalCount = data.SkuHitResultPaging.PageItemTotal;
            #region 获取已导入productSpec记录
            var skuIDList_local = data.SkuHitResultPaging.Items.Select(x => x.SkuId).Distinct().ToList();
            List<skuItem> skuList = new List<skuItem>();
            Dictionary<string, string> importedProductSpecList = new Dictionary<string, string>();
            using (UnitOfWork work = new UnitOfWork())
            {
                importedProductSpecList = work.ProductSpec.GetList(x => x.ProductSource3TP == ProductSource3TP.JDVOP && skuIDList_local.Contains(x.Code) && x.Status == Status.Normal).GroupBy(x => x.Code).ToDictionary(x => x.Key, t => t.Key);
            }
            #endregion

            #region 获取其对应的售卖价格
            JDVOPRpcResult<List<GetSellPriceGoodsModel>> sellPriceResult = JDVOPService.GetInstance.GetSellPrice(0, skuIDList_local);
            #endregion

            foreach (var item in data.SkuHitResultPaging.Items)
            {
                skuItem skuItem = new skuItem
                {
                    skuId = item.SkuId,
                    isImported = importedProductSpecList.ContainsKey(item.SkuId),
                    mainImg = $"{JDVOPConstant.IMAGE_BASE_URL}{JDVOPConstant.IMAGE_BASE_URL_N4}/{item.ImageUrl}",
                    skuName = item.SkuName,
                    spuId = item.SpuId,
                    spuName = "",
                    firstCategoryName = item.CategoryName1,
                    secondCategoryName = item.CategoryName2,
                    thirdCategoryName = item.CategoryName3
                };

                //价格处理
                if (sellPriceResult.Success && sellPriceResult.Result != null && sellPriceResult.Result.Count > 0)
                {
                    GetSellPriceGoodsModel priceModel = sellPriceResult.Result.FirstOrDefault(x => x.SkuId.ToString() == item.SkuId);
                    //没有价格的不要展示
                    if (priceModel == null || string.IsNullOrEmpty(priceModel.SalePrice))
                    {
                        continue;
                    }
                    if (priceModel != null)
                    {
                        skuItem.distributionPrice = priceModel.SalePrice;
                        skuItem.skuPrice = priceModel.SalePrice;
                    }
                }

                res.skuList.Add(skuItem);
            }

            return res;
        }

        /// <summary>
        /// 获取VOP售后回寄地址
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <param name="afsServiceId"></param>
        public void CreateReturnAddress(ReturnOrder returnOrder, long jdOrderId)
        {
            var returnAddress = ReturnAddressRep.Get(x => x.ReturnOrderID == returnOrder.ID);

            if (returnAddress != null)
            {
                return;//
            }
            try
            {
                #region 获取售后服务单回寄地址, 并新建ReturnAddress

                JDVOPRpcResult<AfsAddressInfoOpenModel> addressRes = JDVOPService.GetInstance.QueryAfsAddressInfos(returnOrder.MallID, jdOrderId, returnOrder.ID.ToString());
                if (addressRes.Success && addressRes.Result != null)
                {
                    #region 新建ReturnAddress

                    returnAddress = new ReturnAddress()
                    {
                        MallID = returnOrder.MallID,
                        ShopID = returnOrder.ShopID,
                        OrderID = returnOrder.OrderID,
                        ReturnOrderID = returnOrder.ID,
                        Contact = addressRes.Result.afterServiceReceiver,
                        Mobile = addressRes.Result.afterServicePhone,
                        Phone = addressRes.Result.afterServiceTel,
                        ProvinceID = 0,
                        Province = "",
                        CityID = 0,
                        City = "",
                        DistrictID = 0,
                        District = "",
                        TownID = 0,
                        Town = "",
                        Address = addressRes.Result.afterServiceAddress
                    };

                    ReturnAddressRep.Insert(returnAddress);

                    #endregion
                }

                #endregion
            }
            catch (Exception)
            {
                return;
            }
        }

        /// <summary>
        /// 更新jdvop商品税率
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Result<int> UpdateJdVopProductTax(int pageIndex, int pageSize)
        {
            var result = new Result<int>();
            var products = new List<Product>();
            var productSpecs = new List<ProductSpec>();
            var productIds = new List<long>();
            using (UnitOfWork work = new UnitOfWork())
            {
                products = work.ProductRep.GetList(x => x.ProductSource3TP == ProductSource3TP.JDVOP && x.Status != Status.Deleted).OrderBy(x => x.ID).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                productIds = products.Select(x => x.ID).ToList();
                productSpecs = work.ProductSpec.GetList(x => x.ProductSource3TP == ProductSource3TP.JDVOP && productIds.Contains(x.ProductID) && x.Status != Status.Deleted).ToList();
            }
            var productExpandList = productExpandRep.GetList(x => productIds.Contains(x.ID));

            foreach (var product in products)
            {
                var productSpec = productSpecs.FirstOrDefault(x => x.ProductID == product.ID);
                var res = JDVOPService.GetInstance.GetSkuDetailInfo(product.MallID, productSpec.Code);
                if (!res.Success)
                {
                    result.SetErrorMsg(res.ResultMessage);
                    return result;
                }
                var taxCode = res.Result.TaxCode;
                var tax = string.IsNullOrWhiteSpace(res.Result.TaxRatePercentage) ? 0 : Convert.ToDecimal(res.Result.TaxRatePercentage);
                var productExpand = productExpandList.FirstOrDefault(x => x.ProductId == product.ID);
                if (productExpand != null)
                {
                    productExpandRep.UpdateMany(x => x.ProductId == product.ID, x => x.Set(t => t.TaxCategoryCode, taxCode).Set(t => t.Tax, tax));
                }
                else {
                    productExpand=new ProductExpand();
                    productExpand.MallId = product.MallID;
                    productExpand.ShopId = product.ShopID;
                    productExpand.ProductId = product.ID;
                    productExpand.CreateTime=DateTime.Now;
                    productExpand.UpdateTime=DateTime.Now;
                    productExpand.Tax  =tax;
                    productExpand.TaxCategoryCode = taxCode;
                    productExpandRep.Insert(productExpand);
                }
            }
            result.Data = products.Count;
            return result;
        }
    }
}
