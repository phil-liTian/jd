using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 用户购买商品记录业务
    /// </summary>
    public class GetProductRecordBusiness
    {
        #region GetInstance
        private static Lazy<GetProductRecordBusiness> _lazy = new Lazy<GetProductRecordBusiness>(() => { return new GetProductRecordBusiness(); });
        public static GetProductRecordBusiness GetInstance => _lazy.Value;
        private GetProductRecordBusiness() { }
        #endregion

        #region Init
        /// <summary>
        /// 用户购买过的商品数量记录仓储
        /// </summary>
        private UserGetProductRecordRepository ugprRep => RepositoryContainer.Resolve<UserGetProductRecordRepository>();
        /// <summary>
        /// 周期性限制
        /// </summary>
        private UserGetProductRecordForPeriodRepository ugprRfpRep => RepositoryContainer.Resolve<UserGetProductRecordForPeriodRepository>();
        #endregion

        #region 检查用户对于商品购买的限购数量
        /// <summary>
        /// 检查用户对于商品购买的限购数量
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="qtyLimitBModelList">购买的商品信息集合</param>
        public Result<List<Tuple<long,int>>> QtyLimitCheck(long mallID, long userID, List<QtyLimitBModel> qtyLimitBModelList)
        {
            Result<List<Tuple<long, int>>> result = new Result<List<Tuple<long, int>>>();
            result.Data = new List<Tuple<long, int>>();

            #region 同一商品，不同规格数量聚合（ProductID重复）
            var qtyLimitBModelLookup = qtyLimitBModelList.ToLookup(x => x.ProductID);
            List<QtyLimitBModel> qtyLimitDistinctList = new List<QtyLimitBModel>(qtyLimitBModelList.Count);
            foreach (var qtyLimit in qtyLimitBModelLookup)
            {
                qtyLimitDistinctList.Add(new QtyLimitBModel()
                {
                    ProductID = qtyLimit.Key,
                    Quantity = qtyLimit.Sum(x => x.Quantity)
                });
            }
            #endregion

            //获取所有商品信息
            IEnumerable<long> productIDs = qtyLimitDistinctList.Select(x => x.ProductID).Distinct();
            List<Product> productList = null;
            using (UnitOfWork context = new UnitOfWork())
            {
                productList = context.ProductRep.GetList(x => productIDs.Contains(x.ID)).ToList();
            }

            #region 商品限购数量检查
            foreach (var qtcLimit in qtyLimitDistinctList)
            {
                Product product = productList.First(x => x.ID == qtcLimit.ProductID);

                if (!product.HasQtyLimit)
                {
                    continue;
                }
                int limit = 0;
                bool qtyLimitResult = false;
                if (product.QtyLimitType == Enum.QtyLimitTypeEnum.TotalLimit) { 
                   var res = ugprRep.QtyLimitCheck(mallID, userID, qtcLimit.ProductID, qtcLimit.Quantity, product.QtyLimit, product.HasQtyLimit);
                    qtyLimitResult = res.Item1;
                    limit = res.Item2;
                }
                else if (product.QtyLimitType == Enum.QtyLimitTypeEnum.PeriodLimit)
                {
                    var res = ugprRfpRep.QtyLimitCheck(mallID, userID, qtcLimit.ProductID, qtcLimit.Quantity, product.QtyLimit, GetPeriodLimitTime(DateTime.Now, product.PeriodLimitType), product.PeriodLimitType);
                    qtyLimitResult = res.Item1;
                    limit = res.Item2;
                }
                if (!qtyLimitResult)
                {
                    result.Code = Code.CodeEnum.QtyProductIsWrong;
                    result.Message = string.Format("抱歉，已超过“{0}”限购数量，无法购买（限购 {1} {2}）", product.Name, product.QtyLimit, product.Unit);
                    return result;
                }
                result.Data.Add(new Tuple<long, int>(product.ID,limit));
            }
            #endregion

            return result;
        }
        /// <summary>
        /// 时间转换
        /// </summary>
        /// <param name="d"></param>
        /// <param name="periodType"></param>
        /// <returns></returns>
        public int GetPeriodLimitTime(DateTime d, PeriodLimitTypeEnum periodType)
        {
            return ProductCommonBusiness.GetInstance.GetPeriodLimitTime(d,periodType);
        }
        #endregion

        #region 更新用户购买商品数量限购操作(+count操作)

        /// <summary>
        /// 更新用户领取数量(+1操作)
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="qtyLimitBModelList">购买的商品信息集合</param>
        /// <returns></returns>
        public void QtyLimitUpdateCount(long mallID, long userID, List<QtyLimitBModel> qtyLimitBModelList)
        {
            foreach (var qtcLimit in qtyLimitBModelList)
            {
                if (!qtcLimit.HasQtyLimit)
                {
                    continue;
                }
                if (qtcLimit.QtyLimitType == QtyLimitTypeEnum.TotalLimit)
                {

                    ugprRep.QtyLimitUpdateCount(mallID, userID, qtcLimit.ProductID, qtcLimit.Quantity);
                }
                else
                {
                    ugprRfpRep.QtyLimitUpdateCount(new Entity.Record.UserGetProductRecordForPeriod
                    {
                        Count = qtcLimit.Quantity,
                        MallID = mallID,
                        PeriodType = qtcLimit.PeriodLimitType,
                        ProductID = qtcLimit.ProductID,
                        PurchaseTime = GetPeriodLimitTime(DateTime.Now, qtcLimit.PeriodLimitType),
                        UserID = userID
                    });
                }
            }
        }
        #endregion
    }
}
