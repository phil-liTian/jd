using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Fulu;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Request;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Service;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Fulu
{
    /// <summary>
    /// 福禄商品相关
    /// </summary>
    public class FuluProductBusiness
    {
        #region GetInstance

        private static Lazy<FuluProductBusiness> _instance = new Lazy<FuluProductBusiness>(() => new FuluProductBusiness());
        public static FuluProductBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        private FuluProductBusiness()
        { }
        #endregion


        #region 仓储

        /// <summary>
        /// 福禄配置
        /// </summary>
        FuluAccountConfigRepository fuLuAccountConfigRepo => RepositoryContainer.Resolve<FuluAccountConfigRepository>();

        #endregion


        /// <summary>
        /// 查找福禄商品规格数据
        /// </summary>
        /// <param name="name"></param>
        /// <param name="sku"></param>
        /// <param name="pageNo"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Result<FindSkusByGroupCodeResponse>> FindFuluSkus(string name, string sku, int pageNo = 1, int pageSize = 20)
        {
            Result<FindSkusByGroupCodeResponse> result = new Result<FindSkusByGroupCodeResponse>();

            GetFuluProductListRequest getRequest = new GetFuluProductListRequest()
            {
                MallID = 0,
                PageIndex = pageNo,
                PageSize = pageSize,
                ProductName = name,
                ProductCode = sku
            };

            PageResult<List<GetFuluProductListModel>> getResponse = await GetProductList(getRequest);

            #region 结果集拼接
            result.Code = getResponse.Code;
            result.Message = getResponse.Message;
            result.Data = new FindSkusByGroupCodeResponse() { skuList = new List<skuItem>() };
            if (getResponse.Data != null && getResponse.Data.Count > 0)
            {
                result.Data.totalCount = getResponse.Data.Count;
                foreach (GetFuluProductListModel item in getResponse.Data)
                {
                    skuItem thirdSku = new skuItem()
                    {
                        skuId = item.ProductId.ToString(),
                        skuName = item.ProductName,
                        spuId = item.ProductId.ToString(),
                        spuName = item.ProductName.ToString(),
                        skuPrice = item.FaceValue,
                        distributionPrice = item.PurchasePrice,
                        firstCategoryName = item.ProductType,
                        secondCategoryName = item.SalesStatus,
                        thirdCategoryName = item.StockStatus,
                        isImported = item.IsImported,
                    };
                    result.Data.skuList.Add(thirdSku);
                }
            }
            #endregion

            return result;
        }



        /// <summary>
        /// 获取福禄商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PageResult<List<GetFuluProductListModel>>> GetProductList(GetFuluProductListRequest request)
        {
            var result = new PageResult<List<GetFuluProductListModel>>();
            var config = fuLuAccountConfigRepo.GetByMallId(request.MallID);
            if (config == null)
            {
                result.SetError("未配置");
                return result;
            }
            long.TryParse(request.ProductCode, out long productId);
            var res = await FuluGetProductListService.GetInstance.Execute(new FuluGetProductListRequest
            {
                productId = productId,
                productName = request.ProductName ?? "",
                productType = request.ProductType ?? "",
                faceValue = ""
            }, config, request.MallID, request.MallID.ToString());
            if (!res.IsSuccess())
            {
                result.SetError("获取数据报错：" + res.msg);
                return result;
            }
            var data = res.data ?? new List<ThirdParty.Service.Impl.Fulu.Response.FuluGetProductListModel>();
            result.Count = data.Count;
            var dataList = data.OrderBy(x => x.productId).Skip((request.PageIndex - 1) * request.PageSize).Take(request.PageSize).ToList();
            var list = new List<GetFuluProductListModel>();
            var productCodeList = dataList.Select(x => x.productId + "").ToList();
            using (UnitOfWork work = new UnitOfWork())
            {
                productCodeList = work.ProductSpec.GetList(x => x.MallID == request.MallID && x.ProductSource3TP == Enum.ProductSource3TP.Fulu && x.Status == Mallcoo.Lib.Enum.Status.Normal && productCodeList.Contains(x.Code)).Select(x => x.Code).ToList();
            }
            foreach (var item in dataList)
            {
                list.Add(new GetFuluProductListModel
                {
                    FaceValue = item.faceValue,
                    ProductId = item.productId,
                    ProductName = item.productName,
                    ProductType = item.productType,
                    PurchasePrice = item.purchasePrice,
                    SalesStatus = item.salesStatus,
                    StockStatus = item.stockStatus,
                    TemplateId = item.templateId,
                    IsImported = productCodeList.Contains(item.productId.ToString())

                });
            }
            result.Data = list;
            return result;
        }

    }
}
