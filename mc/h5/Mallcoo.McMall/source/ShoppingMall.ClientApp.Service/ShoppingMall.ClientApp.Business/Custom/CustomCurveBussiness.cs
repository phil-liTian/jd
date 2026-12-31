using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.Repository.Mongo.Custom.ERP;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.Curve;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ClientApp.ServiceModel;

namespace ShoppingMall.ClientApp.Business.Custom
{
    /// <summary>
    /// 交易曲线相关
    /// </summary>
    public class CustomCurveBussiness
    {
        #region GetInstance
        private static Lazy<CustomCurveBussiness> _instance = new Lazy<CustomCurveBussiness>(() => new CustomCurveBussiness());

        public static CustomCurveBussiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private CustomCurveBussiness()
        { }

        #region  仓储
        /// <summary>
        /// 订单商品明细
        /// </summary>
        private CustomOrderSkuRepository CustomOrderSkuRep => RepositoryContainer.Resolve<CustomOrderSkuRepository>();

        #endregion

        /// <summary>
        /// 获取交易曲线图数据
        /// </summary>
        /// <param name="skuID"></param>
        /// <param name="batch"></param>
        /// <param name="dataType">1 近1月| 2 近3月 | 3 近6月 | 4 近1年 | 5 近3年</param>
        public List<GetCurveDataModel> GetCurveData(string skuID, string batch, CurveDateType dataType = CurveDateType.OneMouth)
        {
            Tuple<DateTime, DateTime> tup = GetSearchTime(dataType);
            DateTime startTime = tup.Item1;
            DateTime endTime = tup.Item2;
            long.TryParse(skuID.Split(',')[0], out long winebodyId);
            using (UnitOfWork work = new UnitOfWork())
            {
                var batchQty = (int)work.CustomProductBatchRep.GetList(x => x.WineBodyID == winebodyId && x.Batch == batch).Sum(t => t.Total);
                var query1 = work.SkuPriceDailyRep.GetList(x => x.WineBodyID == winebodyId && x.Batch == batch && x.CreateTime >= startTime && x.CreateTime <= endTime)
                    .GroupBy(x => x.DateStr).Select(x => new
                    {
                        DateStr = x.Key,
                        CreateTime = x.FirstOrDefault().CreateTime,
                        SaleQty = x.Sum(t => t.SaleQty),
                        DepositQty = x.Sum(t => t.DepositQty),
                        SalePrice = x.FirstOrDefault().SalePrice,
                        GuidePrice = x.FirstOrDefault().GuidePrice,

                    }).ToList();

                var data = new List<GetCurveDataModel>();
                foreach (var item in query1)
                {
                    var info = new GetCurveDataModel();
                    info.DateStr = item.DateStr;
                    info.Date = item.CreateTime;
                    info.SalePrice = item.SalePrice;
                    var depositRate = BatchHelper.GetDepositRate(item.SaleQty > batchQty ? batchQty : item.SaleQty, item.DepositQty);
                    var batchOver = item.SalePrice != item.GuidePrice;
                    info.GuidePrice = BatchHelper.GetGuidePrice(batchOver, item.SalePrice, depositRate);
                    data.Add(info);
                }
                return data;
            }

        }

        /// <summary>
        /// 获取搜索时间
        /// </summary>
        /// <param name="dataType"></param>
        /// <returns></returns>
        private Tuple<DateTime, DateTime> GetSearchTime(CurveDateType dataType)
        {
            DateTime endTime = Convert.ToDateTime(DateTime.Now.ToString("D").ToString());
            DateTime startTime = endTime.AddMonths(-1);
            switch (dataType)
            {
                case CurveDateType.OneMouth:
                    startTime = endTime.AddMonths(-1);
                    break;
                case CurveDateType.ThreeMouth:
                    startTime = endTime.AddMonths(-3);
                    break;
                case CurveDateType.SixMouth:
                    startTime = endTime.AddMonths(-6);
                    break;
                case CurveDateType.OneYear:
                    startTime = endTime.AddYears(-1);
                    break;
                case CurveDateType.ThreeYear:
                    startTime = endTime.AddYears(-3);
                    break;
                default:
                    break;
            }

            return new Tuple<DateTime, DateTime>(startTime, endTime);

        }

        /// <summary>
        /// 获取订单商品交易曲线图概览数据
        /// </summary>
        /// <param name="customOrderDetail"></param>
        /// <param name="batch"></param>
        /// <returns></returns>
        public ResponseModel<GetOverViewByOrderModel> GetOverViewByOrder(CustomOrderDetail customOrderDetail, string batch)
        {
            var result = new ResponseModel<GetOverViewByOrderModel>();
            var data = new GetOverViewByOrderModel();
            var orderSkuList = CustomOrderSkuRep.GetList(x => x.COrderDetailID == customOrderDetail.ID);
            if (orderSkuList.Count == 0) {
                result.Data = data;
                return result; }
            CustomOrderSku orderSku = orderSkuList.FirstOrDefault();
            data.BatchList = orderSkuList.Select(x => x.BarCode).AsQueryable().Cast<string>().Select(t => t.Substring(0, t.Length - 4)).Distinct().ToList();
            data.BatchList = data.BatchList.Select(t => t.Substring(t.Length - 3, 3)).ToList();
            if (!string.IsNullOrEmpty(batch))
            {
                orderSku = orderSkuList.FirstOrDefault(x => x.BarCode.StartsWith(batch));
            }
            else
            {
                batch = orderSku.BarCode.Substring(0, orderSku.BarCode.Length - 4);
                batch = batch.Substring(batch.Length - 3, 3);
            }
            data.BarCode = orderSku.BarCode;
            data.ProductName = customOrderDetail.PropertyValueNames.Split(',')[0];
            string dateStr = DateTime.Now.AddDays(-1).ToString("yyyyMMdd");
            string dateStr1 = DateTime.Now.AddDays(-2).ToString("yyyyMMdd");
            string skuID = customOrderDetail.PropertyValueIds;
            long.TryParse(skuID.Split(',')[0], out long wineBodyId);
            using (UnitOfWork work = new UnitOfWork())
            {
                data.BatchQty = work.CustomProductBatchRep.GetList(x => x.WineBodyID == wineBodyId && x.Batch == batch).Sum(t => t.Total);
                var skuPriceDailys = work.SkuPriceDailyRep.GetList(x => x.WineBodyID == wineBodyId && x.Batch == batch && x.DateStr == dateStr).ToList();
                data.SaleQty = skuPriceDailys.Sum(t => (int?)t.SaleQty) ?? 0;
                if (data.SaleQty > data.BatchQty)
                {
                    data.SaleQty = (int)data.BatchQty;
                }
                data.DepositQty = skuPriceDailys.Sum(t => (int?)t.DepositQty) ?? 0;
                data.DepositRate = BatchHelper.GetDepositRate(data.SaleQty, data.DepositQty);
                var batchOver = skuPriceDailys.Exists(x => x.SalePrice != x.GuidePrice);
                data.GuidePrice = BatchHelper.GetGuidePrice(batchOver, skuPriceDailys.FirstOrDefault().SalePrice, data.DepositRate);
                data.Batch = batch;
                var skuPriceDaily = skuPriceDailys.FirstOrDefault();
                if (skuPriceDaily == null) {
                    result.Code = Code.CodeEnum.Error;
                    result.Message = "数据48小时内更新";
                    result.Data = data;
                    return result;
                }
                decimal salePrice = skuPriceDaily.SalePrice;
                data.Increment = data.GuidePrice - Convert.ToDecimal(salePrice);
                var _skuPriceDailys = work.SkuPriceDailyRep.GetList(x => x.WineBodyID == wineBodyId && x.Batch == data.Batch && x.DateStr == dateStr1).ToList();
                data.SalePrice = salePrice;
                if (data.GuidePrice == 0)
                {
                    data.SalePriceIncRate = 0;
                }
                else
                {
                    data.SalePriceIncRate = Math.Floor((data.GuidePrice - salePrice) * 10000 / data.GuidePrice) / 100;
                }
                var _saleQty = _skuPriceDailys.Sum(t => (int?)t.SaleQty) ?? 0;
                if (_saleQty > data.BatchQty)
                {
                    _saleQty = (int)data.BatchQty;
                }
                var _skuPriceDaily = _skuPriceDailys.FirstOrDefault();
                if (_skuPriceDaily == null) {
                    result.Code = Code.CodeEnum.Error;
                    result.Message = "数据48小时内更新";
                    result.Data = data;
                    return result;
                }
                decimal _depositRate = BatchHelper.GetDepositRate(_saleQty, _skuPriceDailys.Sum(t => (int?)t.DepositQty) ?? 0);
                var _batchOver = _skuPriceDailys.Exists(x => x.SalePrice != x.GuidePrice);
                decimal _guidePrice = BatchHelper.GetGuidePrice(_batchOver, _skuPriceDaily.SalePrice, _depositRate);
                if (_guidePrice > 0)
                {
                    data.GuideInc = data.GuidePrice - _guidePrice;
                    data.GuideIncRate = Math.Floor((data.GuidePrice - _guidePrice) * 10000 / _guidePrice) / 100;
                }
                var order = CustomOrderBusiness.GetInstance.GetCustomOrder(customOrderDetail.COrderID);
                data.OrderDate = order.PayTime?.ToString("yyyy.M.d");
                if (!order.PayTime.HasValue)
                {
                    data.OrderDate = order.CreateTime.ToString("yyyy.M.d");
                }
                data.Batch = orderSku.BarCode.Substring(0, 2) + orderSku.BarCode.Substring(4, 5);
            }
            result.Data = data;
            return result;
        }

        /// <summary>
        /// 根据商品码获取落地页交易曲线预览数据
        /// </summary>
        /// <param name="customOrderDetail"></param>
        /// <param name="orderSku"></param>
        /// <param name="barCode"></param>
        /// <returns></returns>
        public CurveOverViewModel GetOverViewByBarCode(CustomOrderDetail customOrderDetail, CustomOrderSku orderSku, string barCode)
        {

            var data = new CurveOverViewModel(barCode);
            if (orderSku == null)
            {
                return data;
            }
            string dateStr = DateTime.Now.AddDays(-1).ToString("yyyyMMdd");
            string dateStr1 = DateTime.Now.AddDays(-2).ToString("yyyyMMdd");
            string skuID = customOrderDetail.PropertyValueIds;
            long.TryParse(skuID.Split(',')[0], out long wineBodyId);
            using (UnitOfWork work = new UnitOfWork())
            {
                var skuPriceDailys = work.SkuPriceDailyRep.GetList(x => x.WineBodyID == wineBodyId && x.Batch == data.Batch && x.DateStr == dateStr).ToList();
                var _skuPriceDailys = work.SkuPriceDailyRep.GetList(x => x.WineBodyID == wineBodyId && x.Batch == data.Batch && x.DateStr == dateStr1).ToList();
                data.BatchQty = work.CustomProductBatchRep.GetList(x => x.WineBodyID == wineBodyId && x.Batch == data.Batch).Sum(t => t.Total);
                data.SaleQty = skuPriceDailys.Sum(t => (int?)t.SaleQty) ?? 0;
                if (data.SaleQty > (int)data.BatchQty)
                {
                    data.SaleQty = (int)data.BatchQty;
                }
                data.DepositQty = skuPriceDailys.Sum(t => (int?)t.DepositQty) ?? 0;
                data.DepositRate = BatchHelper.GetDepositRate(data.SaleQty, data.DepositQty);
                var batchOver = skuPriceDailys.Exists(x => x.SalePrice != x.GuidePrice);
                var skuPriceDaily = skuPriceDailys.FirstOrDefault();
                if (skuPriceDaily == null) {
                    return data;
                }
                data.GuidePrice = BatchHelper.GetGuidePrice(batchOver, skuPriceDaily.SalePrice, data.DepositRate);
                decimal salePrice = skuPriceDaily.SalePrice;
                data.SalePrice = Convert.ToDecimal(salePrice);
                if (data.GuidePrice == 0)
                {
                    data.SalePriceIncRate = 0;
                }
                else
                {
                    data.SalePriceIncRate = Math.Floor((data.GuidePrice - Convert.ToDecimal(salePrice)) * 10000 / data.GuidePrice) / 100;
                }
                var _saleQty = _skuPriceDailys.Sum(t => (int?)t.SaleQty) ?? 0;
                if (_saleQty > data.BatchQty)
                {
                    _saleQty = (int)data.BatchQty;
                }
                var _skuPriceDaily = _skuPriceDailys.FirstOrDefault();
                if (_skuPriceDaily == null) {
                    return data;
                }
                decimal _depositRate = BatchHelper.GetDepositRate(_saleQty, _skuPriceDailys.Sum(t => (int?)t.DepositQty) ?? 0);
                var _batchOver = _skuPriceDailys.Exists(x => x.SalePrice != x.GuidePrice);
                decimal _guidePrice = BatchHelper.GetGuidePrice(_batchOver, _skuPriceDaily.SalePrice, _depositRate);
                if (_guidePrice > 0)
                {
                    data.GuideInc = data.GuidePrice - _guidePrice;
                    if (_guidePrice != 0)
                    {
                        data.GuideIncRate = Math.Floor((data.GuidePrice - _guidePrice) * 10000 / _guidePrice) / 100;
                    }
                }
                var order = CustomOrderBusiness.GetInstance.GetCustomOrder(customOrderDetail.COrderID);
                data.OrderDate = order.PayTime?.ToString("yyyy.M.d");
                if (!order.PayTime.HasValue)
                {
                    data.OrderDate = order.CreateTime.ToString("yyyy.M.d");
                }

                data.Batch = $"JG{customOrderDetail.ProductSpecCode.Substring(2, 2)}{ data.Batch}";
            }

            return data;
        }
    }
}
