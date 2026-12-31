using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.BusinessModel.Custom.YOD;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.BatchCustom;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel.SModel;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Response;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.Custom
{
    /// <summary>
    /// 分销相关
    /// </summary>
    public class YODBusiness
    {
        #region GetInstance
        private static Lazy<YODBusiness> _instance = new Lazy<YODBusiness>(() => new YODBusiness());

        public static YODBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private YODBusiness()
        { }


        #region 仓储
        private DrpCustomerBindTaskRepository drpCustomerBindTaskRep => RepositoryContainer.Resolve<DrpCustomerBindTaskRepository>();

        #endregion

        /// <summary>
        /// 获取经销商 sku商品库存
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="orderConfirmModel"></param>
        /// <param name="selfBuy"></param>
        /// <returns></returns>
        public async Task<ResponseModel> GetAgentStock(long mid, long uid, COrderConfirmResponse orderConfirmModel, bool selfBuy, string distributCode)
        {
            var result = new ResponseModel();
            if (!selfBuy) { return result; }
            var request = new InventoryPickupQueryRequest();
            string skuId = orderConfirmModel.OrderConfirmProductList.FirstOrDefault()?.PropertyValueIds ?? "";
            request.ProjectID = mid;
            request.UserID = uid;
            request.RefSkuID = skuId;
            request.UserCode = distributCode;
            var res = await InventoryPickupQueryService.GetInstance.Execute(request, mid, skuId);
            if (res.BizCode != 1)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "未获取到库存，请稍后再试";
                return result;
            }
            foreach (var item in orderConfirmModel.ProductStockList)
            {
                if (item.PropertyValueIds == res.Data.RefSkuID)
                {
                    item.Stock = res.Data.CurrentQty;
                }
            }
            foreach (var item in orderConfirmModel.OrderConfirmProductList)
            {
                if (item.PropertyValueIds == res.Data.RefSkuID)
                {
                    item.SumPrice = res.Data.Price;
                    item.ProductSpecPrice = res.Data.Price;
                    item.ProductSpecBonus =0;
                    item.ProductSpecPrice2 = res.Data.Price;
                    item.ProductSpecBonus2 = 0;
                }
            }

            return result;
        }

        /// <summary>
        /// 获取经销商商品价格
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="skuId"></param>
        /// <returns></returns>
        public async Task<ResponseModel<Tuple<string,decimal>>> GetAgentStock(long mid, long uid, string  skuId, string userCode)
        {
            var result = new ResponseModel<Tuple<string, decimal>>();
           
            var request = new InventoryPickupQueryRequest();
          
            request.ProjectID = mid;
            request.UserID = uid;
            request.RefSkuID = skuId;
            request.UserCode = userCode;
            var res = await InventoryPickupQueryService.GetInstance.Execute(request, mid, skuId);
            if (res.BizCode != 1)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = res.Msg;
                return result;
            }
            result.Data = new Tuple<string, decimal>(res.Data.RefSkuID, res.Data.Price);
            
            return result;
        }

        /// <summary>
        /// 获取经销商 sku商品库存
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="orderConfirmModel"></param>
        /// <param name="selfBuy"></param>
        /// <returns></returns>
        public async Task<ResponseModel<int, decimal>> GetAgentStock(long mid, long uid, OrderSubmitSModel orderSubmitModel, string distributCode)
        {
            var result = new ResponseModel<int, decimal>();
            var request = new InventoryPickupQueryRequest();
            string skuId = orderSubmitModel.ProductModelList.FirstOrDefault()?.PropertyValueIds ?? "";
            request.ProjectID = mid;
            request.UserID = uid;
            request.RefSkuID = skuId;
            request.UserCode = distributCode;
            var res = await InventoryPickupQueryService.GetInstance.Execute(request, mid, skuId);
            if (res.BizCode != 1)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "未获取到库存，请稍后再试";
                return result;
            }
            result.Data = res.Data.CurrentQty;
            result.Data2 = res.Data.Price;
            return result;
        }

        /// <summary>
        /// 获取平台抽佣比例
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<ResponseModel<PlateformRateModel>> GetPlateformRate(long mid, long uid)
        {
            var result = new ResponseModel<PlateformRateModel>();
            var res = await GetPlatformConfigService.GetInstance.Execute(new GetPlatformConfigRequest() { ProjectID = mid }, mid, mid.ToString());
            if (res.BizCode != 1)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "未获取到库存，请稍后再试";
                return result;
            }

            result.Data = new PlateformRateModel();
            result.Data.BkgeRate = res.Data.BkgeRate;
            result.Data.PkgSvcRate = res.Data.PkgSvcRate;
            result.Data.ReBkgeRate = res.Data.ReBkgeRate;
            result.Data.ShopID = res.Data.ShopID;
            result.Data.UserID = 0;
            //是否复购
            using (UnitOfWork work = new UnitOfWork())
            {
                result.Data.IsReOrder = work.OrderRep.Count(x => x.MallID == mid && x.UID == uid && x.OrderPayStatus == Enum.OrderPayStatus.Payed) > 0;
            }
            return result;

        }


        /// <summary>
        /// 分销绑定客户关系
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="distributCode"></param>
        /// <returns></returns>
        public async Task CustomerBind(long mallID, long uid, string distributCode,long shareId=0)
        {
            var request = new ThirdParty.Service.Impl.ShoppingDistribute.Request.CustomerBindRequest();
            request.CustomerID = uid;
            request.ProjectID = mallID;
            request.UserCode = distributCode;
            request.UserId = shareId;
            await CustomerBindService.GetInstance.Execute(request, mallID, distributCode);
        }

        /// <summary>
        /// 分销绑定客户关系
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="distributCode"></param>
        /// <returns></returns>
        public void CustomerBind(long mallID, long uid, long shareId)
        {
            drpCustomerBindTaskRep.Insert(new DrpCustomerBindTask(mallID,shareId,uid));
        }

        /// <summary>
        /// 分销获取商品库存
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="orderConfirmModel"></param>
        /// <param name="selfBuy"></param>
        /// <returns></returns>
        public async Task GetDrpStock(long mid, long uid, COrderConfirmResponse orderConfirmModel, ServiceModel.Custom.Request.COrderConfirmRequest request, List<DShoppingCart> shoppingCarts)
        {
            InventoryQueryRequest req = new InventoryQueryRequest(mid, 0, uid);
            req.Products = GetInventoryQueryProduct(request.ShoppingCartIds,request.ProductId,request.PropertyValueIds,request.DistributCode, shoppingCarts);
            var res= await InventoryQueryService.GetInstance.Execute(req,mid,mid.ToString());
            if (res.BizCode != 1) { return; }
            foreach (var item in res.Data)
            {
                foreach (var model in orderConfirmModel.ProductStockList)
                {
                    if (model.PropertyValueIds == item.RefSkuID)
                    {
                        model.Stock += item.Quantity;
                    }
                }
            }
            return;
            
        }

        /// <summary>
        /// 分销获取商品库存
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="orderConfirmModel"></param>
        /// <returns></returns>
        public async Task GetDrpStock(long mid, long uid, BCOrderConfirmResponse orderConfirmModel, BCOrderConfirmRequest request)
        {
            InventoryQueryRequest req = new InventoryQueryRequest(mid, 0, uid);

            foreach (var item in orderConfirmModel.OrderConfirmProductList)
            {
                req.Products.Add(new QueryProductModel()
                {
                    ProductID = item.ProductID,
                    RefSkuID = item.PropertyValueIds,
                    UserCode = ""
                }) ;
            }

            var res = await InventoryQueryService.GetInstance.Execute(req, mid, mid.ToString());
            if (res.BizCode != 1) { return; }
            foreach (var item in res.Data)
            {
                foreach (var model in orderConfirmModel.OrderConfirmProductList)
                {
                    if (model.PropertyValueIds == item.RefSkuID)
                    {
                        model.Stock += item.Quantity;
                    }
                }
            }
            return;

        }

        /// <summary>
        /// 获取查库存商品信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="shoppingCarts"></param>
        /// <returns></returns>
        public List<QueryProductModel> GetInventoryQueryProduct(List<long> shoppingCartIds, long productID, string skuID, string distributCode, List<DShoppingCart> shoppingCarts)
        {
            List<QueryProductModel> list = new List<QueryProductModel>();
            if (shoppingCartIds == null || shoppingCartIds.Count == 0)
            {
                list.Add(new QueryProductModel
                {
                    ProductID = productID,
                    RefSkuID = skuID,
                    UserCode = StringUtility.CheckStr(distributCode),
                });
            }
            else
            {
                foreach (var item in shoppingCarts)
                {
                    list.Add(new QueryProductModel
                    {
                        ProductID = item.ProductID,
                        RefSkuID = item.PropertyValueIds,
                        UserCode = StringUtility.CheckStr(item.DistributCode),
                    });
                }
                list = list.Distinct().ToList();
            }
            return list;
        }

        /// <summary>
        /// 酒体获取经销商库存
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productID"></param>
        /// <param name="skuList"></param>
        /// <param name="DistributCode"></param>
        /// <param name="userID"></param>
        public async Task GetAgencyStock(List<WineBodySModel> wineBodyList, long mallID, long productID,List<string> skuList, string DistributCode, long userID)
        {
            if (skuList.Count == 0) { return; }
            var request = new InventoryQueryRequest();
            request.CustomerID = userID;
            request.ProjectID = mallID;
            request.ContainsAllWhenNonBind = userID == 0;
            request.Products = skuList.Select(t => new QueryProductModel
            {
                ProductID=productID,
                RefSkuID=t,
                UserCode= StringUtility.CheckStr(DistributCode),
            }).ToList();
            var res = await InventoryQueryService.GetInstance.Execute(request, mallID, mallID.ToString());
            if (res.BizCode != 1) { return; }
            foreach (var item in res.Data)
            {
                foreach (var model in wineBodyList)
                {
                    if (model.ShowSellOut) { continue; }
                    if (item.RefSkuID.Contains(model.PropertyValueID.ToString()))
                    {
                        model.ShowSellOut=true;
                    }
                }
            }
            return;

        }

        /// <summary>
        /// 风味获取经销商库存
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productID"></param>
        /// <param name="skuList"></param>
        /// <param name="DistributCode"></param>
        /// <param name="userID"></param>
        public async Task GetAgencyStock(List<RelishSModel> wineBodyList, long mallID, long productID, List<string> skuList, string DistributCode, long userID)
        {
            if (skuList.Count == 0) { return; }
            var request = new InventoryQueryRequest();
            request.CustomerID = userID;
            request.ProjectID = mallID;
            request.ContainsAllWhenNonBind = userID == 0;
            request.Products = skuList.Select(t => new QueryProductModel
            {
                ProductID = productID,
                RefSkuID = t,
                UserCode = StringUtility.CheckStr(DistributCode),
            }).ToList();
            var res = await InventoryQueryService.GetInstance.Execute(request, mallID, mallID.ToString());
            if (res.BizCode != 1) { return; }
            foreach (var item in res.Data)
            {
                foreach (var model in wineBodyList)
                {
                    if (model.ShowSellOut) { continue; }
                    if (item.RefSkuID.Contains(model.PropertyValueID.ToString()))
                    {
                        model.ShowSellOut = true;
                    }
                }
            }
            return;

        }


       /// <summary>
       /// 规格获取经销商库存
       /// </summary>
       /// <param name="specList"></param>
       /// <param name="mallID"></param>
       /// <param name="productID"></param>
       /// <param name="DistributCode"></param>
       /// <param name="userID"></param>
       /// <returns></returns>
        public async Task GetAgencyStock(List<SpecSModel> specList, long mallID, long productID, string DistributCode, long userID)
        {
            if (specList.Count == 0) { return; }
            var request = new InventoryQueryRequest();
            request.CustomerID = userID;
            request.ProjectID = mallID;
            request.ContainsAllWhenNonBind = userID == 0;
            request.Products = specList.Select(t => new QueryProductModel
            {
                ProductID = productID,
                RefSkuID = t.PropertyValueIds,
                UserCode = StringUtility.CheckStr(DistributCode),
            }).ToList();
            var res = await InventoryQueryService.GetInstance.Execute(request, mallID, mallID.ToString());
            if (res.BizCode != 1) { return; }
            foreach (var item in res.Data)
            {
                var spec = specList.FirstOrDefault(x => item.RefSkuID.Equals(x.PropertyValueIds));
                if (spec != null)
                {
                    //叠加经销商库存
                    spec.CurrentStock += item.Quantity;
                }
            }
            return;

        }


        /// <summary>
        /// 根据DistributCode 获取用户ID
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userCode"></param>
        /// <returns></returns>
        public async Task<long> GetDrpUserIDByCode(long mallID,string DistributCode) {
            var res = await GetUserByCodeService.GetInstance.Execute(new GetUserByCodeRequest
            {
                ProjectID=mallID,
                UserCode= DistributCode
            },mallID, DistributCode);
            return res.Data?.UserID ?? 0;
        }

        /// <summary>
        /// 员工代下单 校验用户身份
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="distributCode"></param>
        /// <param name="distributOrderNo"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<ResponseModel> CheckStaffIdentity(long mallID, long uid, string distributCode, string distributOrderNo)
        {
            var res = await GetStaffCustomDetailService.GetInstance.Execute(new GetStaffCustomDetailRequest {CustomerID=uid,ProjectID=mallID,CustomNbr=distributOrderNo,UserCode=distributCode },mallID,distributOrderNo);
            if (res.BizCode != 1) {
                return ResponseModel.Error(res.BizCode==1001?Code.CodeEnum.UserTokenIsError: Code.CodeEnum.Error, res.BizCode == 1001 ? "用户不一致，请重新登录":res.Msg);
            }
            return ResponseModel.Success("");
        }

        /// <summary>
        /// 定制单数据校验
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="distributCode"></param>
        /// <param name="distributOrderNo"></param>
        /// <param name="productModelList"></param>
        /// <returns></returns>

        public async Task<ResponseModel<List<GetStaffCustomDetailModel>>> CheckStaffOrderData(long mid, long uid, string distributCode, string distributOrderNo, List<COrderProductSModel> productModelList)
        {
            var res = await GetStaffCustomDetailService.GetInstance.Execute(new GetStaffCustomDetailRequest { CustomerID = uid, ProjectID = mid, CustomNbr = distributOrderNo, UserCode = distributCode }, mid, distributOrderNo);
            if (res.BizCode != 1)
            {
                return ResponseModel<List<GetStaffCustomDetailModel>>.Error(res.BizCode == 1001 ? Code.CodeEnum.UserTokenError : Code.CodeEnum.Error, res.Msg);
            }
            var orderData = res.Data;
            var  productModel= productModelList.FirstOrDefault();
            productModelList=new List<COrderProductSModel>();
            foreach (var item in orderData)
            {
                var model = ModelConverter.ConvertObject<COrderProductSModel, COrderProductSModel>(productModel);
                model.ProductID = item.ProductID;
                model.PropertyValueIds = item.RefSkuID;
                model.Quantity = item.Quantity;
                productModelList.Add(model);
            }
            return ResponseModel<List<GetStaffCustomDetailModel>>.Success(res.Data);
        }
    }
}
