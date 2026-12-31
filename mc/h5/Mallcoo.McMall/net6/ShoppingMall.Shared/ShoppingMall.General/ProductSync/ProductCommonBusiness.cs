using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace ShoppingMall.General
{
    /// <summary>
    /// 商品相关
    /// </summary>
    public class ProductCommonBusiness
    {
        #region GetInstance
        private static Lazy<ProductCommonBusiness> _lazy = new Lazy<ProductCommonBusiness>(() => { return new ProductCommonBusiness(); });
        public static ProductCommonBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private ProductCommonBusiness()
        {

        }
        #endregion

        #region 仓储
        /// <summary>       
        /// 订单商品快照        
        /// </summary>        
        OrderProductSnapshootRepository snapshootRep => RepositoryContainer.Resolve<OrderProductSnapshootRepository>();

        /// <summary>
        /// 用户购买过的商品数量记录仓储
        /// </summary>
        UserGetProductRecordRepository ugprRep => RepositoryContainer.Resolve<UserGetProductRecordRepository>();

        /// <summary>
        /// 周期性限购 商品数量记录
        /// </summary>
        UserGetProductRecordForPeriodRepository userGetPfpRep => RepositoryContainer.Resolve<UserGetProductRecordForPeriodRepository>();
        ProductNoticeTaskCommonRepository productNoticeTaskRep => RepositoryContainer.Resolve<ProductNoticeTaskCommonRepository>();

        #endregion

        /// <summary>
        /// 重置用户对于该商品的购买数量记录
        /// </summary>
        /// <param name="orderDetailList">订单对应明细实体</param>
        public void QtyLimitUpdateCountReset(string orderTradeNo, List<OrderDetail> orderDetailList)
        {
            var products = snapshootRep.GetByOrderTradeNo<Product>(orderTradeNo);
            var product = new Product();
            foreach (var orderDetail in orderDetailList)
            {
                product = products.FirstOrDefault(o => o.ID == orderDetail.ProductID);
                if (product == null)//老数据的情况
                {
                    ugprRep.QtyLimitUpdateCountReset(orderDetail.MallID, orderDetail.UID, orderDetail.ProductID, orderDetail.Quantity);
                }
                else
                {
                    if (!product.HasQtyLimit)
                    {
                        continue;
                    }
                    if (product.QtyLimitType == QtyLimitTypeEnum.TotalLimit)
                    {
                        ugprRep.QtyLimitUpdateCountReset(orderDetail.MallID, orderDetail.UID, orderDetail.ProductID, orderDetail.Quantity);
                    }
                    else if (product.QtyLimitType == QtyLimitTypeEnum.PeriodLimit)
                    {
                        userGetPfpRep.QtyLimitUpdateCountReset(orderDetail.MallID, orderDetail.UID, orderDetail.ProductID, orderDetail.Quantity, GetPeriodLimitTime(orderDetail.CreateTime, product.PeriodLimitType), product.PeriodLimitType);
                    }
                }
            }
        }


        /// <summary>
        /// 时间转换
        /// </summary>
        /// <param name="d"></param>
        /// <param name="periodType"></param>
        /// <returns></returns>
        public int GetPeriodLimitTime(DateTime d, PeriodLimitTypeEnum periodType)
        {
            string timeStr = string.Empty;
            switch (periodType)
            {
                case PeriodLimitTypeEnum.Day:
                    timeStr = d.ToString("yyyyMMdd");
                    break;
                case PeriodLimitTypeEnum.Week:
                    GregorianCalendar gc = new GregorianCalendar();
                    int weekOfYear = gc.GetWeekOfYear(d, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
                    timeStr = d.ToString("yyyy") + weekOfYear;
                    break;
                case PeriodLimitTypeEnum.Mouth:
                    timeStr = d.ToString("yyyyMM");
                    break;
                default:
                    throw new Exception("数据错误");
            }
            return Convert.ToInt32(timeStr);
        }

        /// <summary>
        /// 消息提醒任务
        /// </summary>
        /// <param name="product"></param>
        /// <param name="user"></param>
        public void AddProductNotice(long productId,long mallId,long shopId, string userName, long uid)
        {
            if (!PushMallIDs.Contains(mallId)) { return; }
            productNoticeTaskRep.Insert(new ProductNoticeTask
            {
                MallID = mallId,
                NoticeType = ProductNoticeType.Insert,
                ProductID = productId,
                ShopID = shopId,
                Creator = userName,
                CreatorID = uid,
                UpdateTime = DateTime.Now,
                CreateTime = DateTime.Now
            });
        }
        /// <summary>
        /// 消息提醒商场
        /// </summary>
        private List<long> PushMallIDs = new List<long> { 11470, 10008, 10296 };

        /// <summary>
        /// 检查该商品是否符合优惠规则
        /// </summary>
        /// <param name="couponVerifyType">券核销类型</param>
        /// <param name="shopId">检查商品的商户Id</param>
        /// <param name="productId">检查商品ID</param>
        /// <param name="couponShoppIds">券条件 商户id集合</param>
        /// <param name="couponProductIds">券条件 商品id集合</param>
        /// <returns></returns>
        public bool CheckCouponPromotion(CouponVerificationType couponVerifyType, long shopId, long productId, List<long> couponShoppIds, List<long> couponProductIds)
        {
            couponShoppIds = couponShoppIds ?? new List<long>();
            couponProductIds = couponProductIds ?? new List<long>();
            if (couponVerifyType == CouponVerificationType.ShopVerification && !(couponShoppIds?.Contains(shopId) ?? false))
            {
                return false;
            }
            if (couponProductIds?.Count > 0 && !couponProductIds.Contains(productId))
            {
                return false;
            }
            return true;
        }
    }
}
