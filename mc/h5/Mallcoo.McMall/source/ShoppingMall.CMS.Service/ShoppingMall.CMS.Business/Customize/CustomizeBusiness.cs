using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using Mc.Mall.Service.ContractModel;
using System.Data;
using MongoDB.Driver;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 部分定制化接口
    /// </summary>
    public class CustomizeBusiness
    {
        #region GetInstance

        private static Lazy<CustomizeBusiness> _instance = new Lazy<CustomizeBusiness>(() => new CustomizeBusiness());
        public static CustomizeBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private CustomizeBusiness()
        { }
        #endregion

        #region 商场交易数据统计

        /// <summary>
        /// 订单列表查询
        /// </summary>
        /// <param name="search"></param>
        /// <param name="isExport">是否是导出数据</param>
        /// <returns></returns>
        public Result<MallTradeDataResponse> GetMallTradeStatistic(MallTradeDataRequest request)
        {
            Result<MallTradeDataResponse> result = new Result<MallTradeDataResponse>()
            {
                Data=new MallTradeDataResponse()
                {
                    MallID=request.MallID
                }
            };

            #region 参数校验

            if (request.MallID < 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "MallID不能为空";
                return result;
            }

            if (request.StartTime.HasValue == false)
            {
                result.Code = CodeEnum.Error;
                result.Message = "请输入查询开始时间";
                return result;
            }

            if (request.EndTime.HasValue == false)
            {
                result.Code = CodeEnum.Error;
                result.Message = "请输入查询结束时间";
                return result;
            }

            if (request.StartTime.Value.AddDays(31) < request.EndTime.Value)
            {
                result.Code = CodeEnum.Error;
                result.Message = "仅支持查询30天的数据";
                return result;
            }

            #endregion

            using (var work = new OrderUnitOfWork())
            {
                try
                {
                    #region 查询条件

                    var predicate = PredicateBuilder.True<Order>();

                    //MallID过滤
                    predicate = predicate.And(r => r.MallID == request.MallID && r.Status == Mallcoo.Lib.Enum.Status.Normal);

                    //成功交易订单： 就是用户确认收货的订单，包括（用户自提，配送后用户确认收货，十五天自动确认收货）
                    predicate = predicate.And(r => r.OrderStatus==OrderStatus.Accomplished && r.ReceiptTime.HasValue);

                    #region 下单时间过滤

                    predicate = predicate.And(r => r.CreateTime > request.StartTime.Value);
                    var endtTime = request.EndTime.Value.AddDays(1).AddSeconds(-1);
                    predicate = predicate.And(r => r.CreateTime <= endtTime);

                    #endregion

                    #endregion

                    var queryAll = work.Set<Order>().AsNoTracking().AsExpandable().Where(predicate);
                    var orderAll = queryAll.Select(x => new {
                        x.ID,
                        x.ShopID,
                        ReceiptTimeValue=x.ReceiptTime.Value,
                        x.PostFee,
                        x.BackPostFee
                    }).ToList();//获取所有的商户ID

                    var orderIDsAll = orderAll.Select(x => x.ID).ToList();
                    var orderDetailsQuery = work.Set<OrderDetail>().AsNoTracking().Where(r => orderIDsAll.Contains(r.OrderID) && r.OrderMode == OrderMode.Order);
                    var orderDetailsAll = orderDetailsQuery.Select(x => new
                    {
                        x.ID,
                        x.OrderID,
                        x.ShopID,
                        x.ProductID,
                        x.ProductName,
                        x.UID,
                        x.Quantity,
                        x.SubTotalPrice,
                        x.BackPrice,
                        x.BackQuantity
                    });


                    var shopIds = orderAll.Select(x => x.ShopID).Distinct().ToList();
                    List<ShopInfoModel> shops = new List<ShopInfoModel>();

                    #region 获取商场商户名称,兼容公共商品库虚拟商户

                    GetBatchShopsReqModel gshopRequest = new GetBatchShopsReqModel()
                    {
                        MallID = request.MallID,
                        shopIds = shopIds
                    };

                    shops = MallShopBusiness.GetInstance.GetShopByIDs(new List<GetBatchShopsReqModel>() { gshopRequest }, true).Data;

                    #endregion

                    List<DayTradeStatistic> dayTradeStatistic = new List<DayTradeStatistic>();

                    #region 按日期维度查询数据
                    var dates = orderAll.Select(r => r.ReceiptTimeValue.ToString("yyyy-MM-dd")).Distinct().ToList();//已确认收货时间为准

                    foreach (var date in dates)
                    {
                        DayTradeStatistic DayTradeStatistic = new DayTradeStatistic() {
                            Day=date
                        };

                        List<ShopTradeStatistic> shopTradeStatistics = new List<ShopTradeStatistic>();

                        #region 按商户维度查询数据
                        
                        foreach (var shopID in shopIds)
                        {
                            var shop = shops.FirstOrDefault(A => A.ShopID == shopID);
                            
                            var orders = orderAll.Where(x => x.ShopID == shopID && x.ReceiptTimeValue.ToString("yyyy-MM-dd") ==date);//通过日期和商户来过滤'

                            if (orders.ToList().Count == 0)
                            {
                                continue;//某商户在某个日期下无订单数据时，跳过
                            }

                            var postFee_All = orders.Sum(r => r.PostFee);//用户总支付运费
                            var backPostFee_All = orders.Sum(r => r.BackPostFee);//用户总实收运费

                            var orderIds = orders.Select(r => r.ID).ToList();
                            //var orderDetailsList = work.Set<OrderDetail>().AsNoTracking().Where(r => orderIds.Contains(r.OrderID) && r.OrderMode == OrderMode.Order)
                            var orderDetailsList = orderDetailsAll.Where(x => orderIds.Contains(x.OrderID)).ToList()
                                .GroupBy(x => x.ProductID)
                                .Select(r => new
                                {
                                    ProductID = r.Key,
                                    r.FirstOrDefault().ProductName,//商品名称
                                    BuyerList = r.Select(x => x.UID).ToList(),//交易人数
                                    SaleCount = r.Sum(x => x.Quantity),//交易数量总和
                                    TotalSaleAmount = r.Sum(x => x.SubTotalPrice),//购买商品价格(金额)总和
                                    TotalRefundAmount = r.Sum(x => x.BackPrice),//已退款金额
                                    TotalRefundCount = r.Sum(x => x.BackQuantity),//已退款笔数
                                }).ToList();

                            List<ProductTradeStatistic> productTradeStatistics = new List<ProductTradeStatistic>();
                            foreach (var spuOrderDetails in orderDetailsList)
                            {
                                ProductTradeStatistic productTradeStatistic = new ProductTradeStatistic()
                                {
                                    ProductID = spuOrderDetails.ProductID,
                                    ProductName = spuOrderDetails.ProductName,//商品名称
                                    BuyerCount = spuOrderDetails.BuyerList.Distinct().Count(),//交易人数
                                    SaleCount = spuOrderDetails.SaleCount,//交易数量总和
                                    TotalSaleAmount = spuOrderDetails.TotalSaleAmount,//购买商品价格(金额)总和
                                    TotalRefundAmount = Convert.ToDecimal(spuOrderDetails.TotalRefundAmount),//已退款金额
                                    TotalRefundCount = spuOrderDetails.TotalRefundCount,//已退款笔数
                                };
                                productTradeStatistic.TotalGetAmount = productTradeStatistic.TotalSaleAmount - productTradeStatistic.TotalRefundAmount;//实收金额

                                productTradeStatistics.Add(productTradeStatistic);
                            }

                            #region 拼接ShopTradeStatistic返回
                            ShopTradeStatistic ShopTradeStatistic = new ShopTradeStatistic()
                            {
                                ShopId = shopID,
                                ShopName = shop.ShopName,
                                PostFee= postFee_All,
                                BackPostFee=backPostFee_All,
                                ProductTradeStatistics = productTradeStatistics
                            };
                            shopTradeStatistics.Add(ShopTradeStatistic);
                            #endregion
                        }

                        #endregion

                        DayTradeStatistic.ShopTradeStatistics = shopTradeStatistics;
                        dayTradeStatistic.Add(DayTradeStatistic);
                    }

                    #endregion

                    #region 拼接数据返回

                    result.Data.MallID = request.MallID;
                    result.Data.MallName = shops.Count>0? shops.FirstOrDefault().MallName:"";
                    result.Data.DayTradeStatistics = dayTradeStatistic;

                    #endregion
                }
                catch (Exception ex)
                {
                    result.SetException(ex);
                }
            }

            return result;
        }

        #endregion
    }
}
