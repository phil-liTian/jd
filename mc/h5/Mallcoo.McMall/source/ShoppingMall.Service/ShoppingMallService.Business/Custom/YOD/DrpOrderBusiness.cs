using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business.Custom.YOD
{
    public class DrpOrderBusiness
    {
        #region GetInstance
        private static Lazy<DrpOrderBusiness> _instance = new Lazy<DrpOrderBusiness>(() => new DrpOrderBusiness());

        public static DrpOrderBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        public List<DrpCharge> GetChargeData(List<DrpCharge> drpChargeList, List<DrpCharge> refundDrpChargesList, DrpOrderItem item, int backquantity, decimal backPrice, ReturnOrderType returnOrderType, DrpOrder drpOrder)
        {
            var list = new List<DrpCharge>();
            //是否是最后数量
            bool isLast = item.Quantity - item.ReturnQuantity == backquantity;
            //拥挤
            decimal brokerage = 0;
            //寄存服务费
            GetSearviceFee(drpChargeList, refundDrpChargesList, backquantity, list, returnOrderType, item);

            // 佣金
            brokerage += GetBrokerage(drpChargeList, refundDrpChargesList, item, backquantity, DrpChargeType.Brokerage, backPrice, isLast, list, returnOrderType, drpOrder.OrderType == 4);
            //上级佣金
            brokerage += GetBrokerage(drpChargeList, refundDrpChargesList, item, backquantity, DrpChargeType.SuperiorBkge, backPrice, isLast, list, returnOrderType, drpOrder.OrderType == 4);
            //平台包装费
            brokerage += GetBrokerage(drpChargeList, refundDrpChargesList, item, backquantity, DrpChargeType.PlatformPkgFee, backPrice, isLast, list, returnOrderType, drpOrder.OrderType == 4);
            //平台抽成 
            brokerage += GetBrokerage(drpChargeList, refundDrpChargesList, item, backquantity, DrpChargeType.PlatformSvcFee, backPrice, isLast, list, returnOrderType, drpOrder.OrderType == 4);
            //平台复购抽成
            brokerage += GetBrokerage(drpChargeList, refundDrpChargesList, item, backquantity, DrpChargeType.PlatformReBkgeFee, backPrice, isLast, list, returnOrderType, drpOrder.OrderType == 4);

            //货款
            GetPayment(drpChargeList, backPrice, brokerage, list, returnOrderType, drpOrder.OrderType == 4);
            return list;
        }


        private void GetPayment(List<DrpCharge> drpChargeList, decimal backPrice, decimal brokerage, List<DrpCharge> list, ReturnOrderType returnOrderType, bool selfBuy)
        {
            if (selfBuy) { return; }
            var incomeDrpCharge = drpChargeList.FirstOrDefault(x => x.Type == DrpChargeType.Payment && x.Side == DrpFinanceType.Income);
            if (incomeDrpCharge == null) { return; }
            DrpCharge drpCharge = new DrpCharge(incomeDrpCharge.UID, incomeDrpCharge.ShopID, incomeDrpCharge.PayID
               , incomeDrpCharge.OrderID, incomeDrpCharge.OrderItemID, DrpChargeType.Payment
               , returnOrderType == ReturnOrderType.ReturnAmount ? DrpFinanceType.Refund : DrpFinanceType.AfterSale, incomeDrpCharge.Rate, backPrice - brokerage);
            list.Add(drpCharge);
        }

        private decimal GetBrokerage(List<DrpCharge> drpChargeList, List<DrpCharge> refundDrpChargesList, DrpOrderItem item, int backquantity, DrpChargeType brokerageType, decimal backPrice, bool isLast, List<DrpCharge> list, ReturnOrderType returnOrderType, bool selfBuy)
        {
            decimal brokerage = 0m;
            var incomeDrpCharge = drpChargeList.FirstOrDefault(x => x.Type == brokerageType && x.Side == DrpFinanceType.Income);

            if (incomeDrpCharge == null) { return 0m; }

            var returnDrpCharges = refundDrpChargesList.Where(x => x.Type == brokerageType && x.Side != DrpFinanceType.Income).ToList();
            decimal _amount = (incomeDrpCharge.Amount - returnDrpCharges.Sum(x => x.Amount));
            brokerage = isLast ? (_amount) : Math.Floor(backPrice * incomeDrpCharge.Rate) / 100m;
            if (selfBuy)
            {
                brokerage = isLast ? _amount : (Math.Floor(_amount * 100 * backquantity) / (item.Quantity - item.ReturnQuantity) / 100);
            }

            long shopId = incomeDrpCharge.ShopID;
            if (!selfBuy)
            {
                DrpCharge paymentChage = drpChargeList.FirstOrDefault(x => x.Type == DrpChargeType.Payment);
                shopId = paymentChage.ShopID;
            }
            DrpCharge drpCharge = new DrpCharge(incomeDrpCharge.UID, shopId, incomeDrpCharge.PayID
                , incomeDrpCharge.OrderID, incomeDrpCharge.OrderItemID, brokerageType
                , returnOrderType == ReturnOrderType.ReturnAmount ? DrpFinanceType.Refund : DrpFinanceType.AfterSale, incomeDrpCharge.Rate, brokerage);
            list.Add(drpCharge);
            return brokerage;
        }

        private decimal GetSearviceFee(List<DrpCharge> drpChargeList, List<DrpCharge> refundDrpChargesList, int backquantity, List<DrpCharge> list, ReturnOrderType returnOrderType, DrpOrderItem item)
        {
            decimal brokerage = 0m;
            var incomeDrpCharge = drpChargeList.FirstOrDefault(x => x.Type == DrpChargeType.StoreServiceFee && x.Side == DrpFinanceType.Income);

            if (incomeDrpCharge == null) { return 0m; }

            var returnDrpCharges = refundDrpChargesList.Where(x => x.Type == DrpChargeType.StoreServiceFee && x.Side != DrpFinanceType.Income).ToList();

            brokerage = item.Quantity - item.ReturnQuantity == backquantity ? (incomeDrpCharge.Amount - returnDrpCharges.Sum(x => x.Amount)) : (Math.Floor(incomeDrpCharge.Amount * 100 * backquantity / item.Quantity) / 100);
            DrpCharge drpCharge = new DrpCharge(incomeDrpCharge.UID, incomeDrpCharge.ShopID, incomeDrpCharge.PayID
                , incomeDrpCharge.OrderID, incomeDrpCharge.OrderItemID, DrpChargeType.StoreServiceFee
                , returnOrderType == ReturnOrderType.ReturnAmount ? DrpFinanceType.Refund : DrpFinanceType.AfterSale, incomeDrpCharge.Rate, brokerage);
            list.Add(drpCharge);
            return brokerage;
        }
    }
}
