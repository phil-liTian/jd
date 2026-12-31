using Newtonsoft.Json;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 订单金额计算相关
    /// </summary>
    public class OrderPriceBusiness
    {
        #region GetInstance

        private static Lazy<OrderPriceBusiness> _instance = new Lazy<OrderPriceBusiness>(() => new OrderPriceBusiness());
        public static OrderPriceBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储



        #endregion

        /// <summary>
        /// 会员权益折扣
        /// </summary>
        /// <param name="item"></param>
        /// <param name="seckillPriceModel"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="promotionList"></param>
        /// <param name="result"></param>
        public void CalculateMember(OrderDetail item, List<OrderDetail> orderDetailList, List<MemberBModel> promotionList, List<PromotionItem> result)
        {

            foreach (var pt in promotionList)
            {
                if (pt.DiscountPrice == 0) { continue; }
                if (pt.SkuIdList.Contains(item.PropertyValueIds))
                {
                    decimal price = item.OrlSalePrice.Value * item.Quantity;

                    decimal Amount = orderDetailList.Where(o => pt.SkuIdList.Contains(o.PropertyValueIds)).Sum(o => o.Quantity * o.OrlSalePrice.Value);
                    decimal promotion = 0;
                    decimal theoryPromotion = 0;//理论优惠
                    if (price == 0)
                    {
                        pt.Index++;
                        continue;
                    }
                    if (pt.SkuIdList.Count == pt.Index + 1)
                    {//判断是否是最后一个
                        promotion = pt.DiscountPrice - pt.Amount;
                        theoryPromotion = pt.TheoryDiscountPrice - pt.TheoryAmount;
                    }
                    else
                    {
                        promotion = Math.Floor(price * pt.DiscountPrice * 100 / Amount) / 100;
                        pt.Amount += promotion;


                        //理论优惠
                        theoryPromotion = Math.Floor(price * pt.TheoryDiscountPrice * 100 / Amount) / 100;
                        pt.TheoryAmount += theoryPromotion;
                    }
                    pt.Index++;
                    if (promotionList.IndexOf(pt) + 1 == promotionList.Count)
                    {
                        if (promotion + result.Sum(o => o.SubPromotionPrice) == 0)
                        {
                            promotion = (decimal)0.01;
                            pt.Amount += promotion;
                            pt.TheoryAmount += promotion;
                        }
                    }

                    result.Add(new PromotionItem
                    {
                        CouponID = 0,
                        PromotionPrice = promotion,
                        TheoryPromotionPrice = theoryPromotion,
                        PromotionPoints = 0,
                        SubPromotionPrice = promotion,
                        SubPromotionPoints = 0,
                        Type = PromotionType.MemberPromotion,
                        CouponCode = "",
                        RefId = pt.ActivityId,
                        ShopIds = pt.ShopIdList,
                        VCode = "",
                        JsonStr = pt.RuleStr,
                        OpenBudget = pt.OpenBudget,
                        MemberEntity = new MemberEntity
                        {
                            RuleType = pt.Members.FirstOrDefault().RuleType,
                            FoldPromotionList = pt.FoldPromotionList,
                            Members = pt.Members.Select(x => new MemberList
                            {
                                CardID = x.Id,
                                CardName = x.Name,
                                IsPro = x.IsPro
                            }).ToList()
                        }
                    });
                }
            }
        }




        /// <summary>
        /// 自动满减与会员折扣不可叠加时，总体计算--包含满减
        /// </summary>
        /// <param name="orderPromotionList"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        private List<OrderPromotionDetail> GetTotalPromotionByMoney(List<OrderPromotionDetail> orderPromotionList, List<OrderDetail> orderDetailList)
        {
            var _orderPromotionList = ModelConverter.ConvertObject<List<OrderPromotionDetail>, List<OrderPromotionDetail>>(orderPromotionList);
            foreach (var item in _orderPromotionList)
            {
                var orderDetail = orderDetailList.FirstOrDefault(x => x.OrderDetailNbr == item.OrderDetailNbr);
                var memberPromotion = item.PromotionItems.FirstOrDefault(x => x.Type == PromotionType.MemberPromotion);

                if (memberPromotion != null && (memberPromotion.MemberEntity?.FoldPromotionList == null || !memberPromotion.MemberEntity.FoldPromotionList.Contains(PromotionCatetory.MoneyOff)))
                {
                    item.PromotionItems = item.PromotionItems.Where(x => x.Type != PromotionType.MemberPromotion).ToList();
                }
                item.PromotionItems = GetProtionItemByOver(orderDetail.SubTotalPrice, item.PromotionItems);
            }

            return _orderPromotionList;
        }


        /// <summary>
        /// 优先计算优惠类型--比如秒杀、拼团 优惠后 再优惠其它的优惠
        /// </summary>
        private List<PromotionType> fistCalcPromotion = new List<PromotionType> {
            PromotionType.Seckill,
            PromotionType.Group,
        };

        /// <summary>
        /// 判断商品的优惠金额是否超过商品的实付价格
        /// </summary>
        /// <param name="amount"></param>
        /// <param name="promotionItems"></param>
        /// <returns></returns>
        public List<PromotionItem> GetProtionItemByOver(decimal amount, List<PromotionItem> promotionItems)
        {
            if (promotionItems.Exists(x => x.Type == PromotionType.FullQuantity || x.Type == PromotionType.FullMoney || fistCalcPromotion.Contains(x.Type)))
            {
                amount -= promotionItems.Where(x => x.Type == PromotionType.FullQuantity || x.Type == PromotionType.FullMoney || fistCalcPromotion.Contains(x.Type)).Sum(x => x.PromotionPrice);
            }
            var _promotionItems = promotionItems.Where(x => x.Type != PromotionType.FullQuantity && x.Type != PromotionType.FullMoney && !fistCalcPromotion.Contains(x.Type)).ToList();
            decimal promotionAmount = _promotionItems.Sum(o => o.SubPromotionPrice);
            if (amount < promotionAmount)//如果优惠金额大于商品的实付金额 那么实际优惠金额为商品的实付金额
            {
                var list = new List<PromotionItem>();
                decimal discountAmount = 0;
                _promotionItems = _promotionItems.OrderBy(x => x.PromotionPrice).ToList();
                foreach (var item in _promotionItems)
                {
                    var index = _promotionItems.IndexOf(item);
                    decimal discountPrice = 0;
                    if (index == _promotionItems.Count - 1)
                    {
                        discountPrice = amount - discountAmount;
                    }
                    else
                    {
                        //按照顺序扣减
                        discountPrice = amount - item.SubPromotionPrice > 0 ? item.SubPromotionPrice : item.SubPromotionPrice - amount;
                        discountAmount += discountPrice;
                    }
                    list.Add(new PromotionItem
                    {
                        CouponID = item.CouponID,
                        SubPromotionPrice = discountPrice,
                        SubPromotionPoints = item.SubPromotionPoints,
                        PromotionPrice = discountPrice,
                        PromotionPoints = item.SubPromotionPoints,
                        Type = item.Type,
                        CouponCode = item.CouponCode,
                        RefId = item.RefId,
                        ShopIds = item.ShopIds,
                        VCode = item.VCode,
                        JsonStr = item.JsonStr,
                        OpenBudget = item.OpenBudget,
                        RefItemId = item.RefItemId,
                        TheoryPromotionPrice = item.TheoryPromotionPrice,
                        MedalEntity = item.MedalEntity,
                        MemberEntity = item.MemberEntity
                    });
                }
                list.AddRange(promotionItems.Where(x => x.Type == PromotionType.FullQuantity || x.Type == PromotionType.FullMoney || fistCalcPromotion.Contains(x.Type)).ToList());
                return list;
            }

            return promotionItems;
        }



        /// <summary>
        /// 自动满减与会员折扣不可叠加时，总体计算--包含会员权益
        /// </summary>
        /// <param name="orderPromotionList"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        private List<OrderPromotionDetail> GetTotalPromotionByMember(List<OrderPromotionDetail> orderPromotionList, List<OrderDetail> orderDetailList)
        {
            var _orderPromotionList = ModelConverter.ConvertObject<List<OrderPromotionDetail>, List<OrderPromotionDetail>>(orderPromotionList);
            foreach (var item in _orderPromotionList)
            {
                var orderDetail = orderDetailList.FirstOrDefault(x => x.OrderDetailNbr == item.OrderDetailNbr);
                var memberPromotion = item.PromotionItems.FirstOrDefault(x => x.Type == PromotionType.MemberPromotion);

                if (memberPromotion != null && (memberPromotion.MemberEntity?.FoldPromotionList == null || !memberPromotion.MemberEntity.FoldPromotionList.Contains(PromotionCatetory.MoneyOff)))
                {
                    item.PromotionItems = item.PromotionItems.Where(x => x.Type != PromotionType.FullMoney && x.Type != PromotionType.FullQuantity).ToList();
                }
                item.PromotionItems = GetProtionItemByOver(orderDetail.SubTotalPrice, item.PromotionItems);
            }

            return _orderPromotionList;
        }


        /// <summary>
        /// 满减会员权益获取最佳优惠
        /// </summary>
        /// <param name="orderPromotionList"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        public List<OrderPromotionDetail> GetOptimalPromotion(List<OrderPromotionDetail> orderPromotionList, List<OrderDetail> orderDetailList)
        {

            var moneyOffPromotion = OrderPriceBusiness.GetInstance.GetTotalPromotionByMoney(orderPromotionList, orderDetailList);
            var memberPromotion = OrderPriceBusiness.GetInstance.GetTotalPromotionByMember(orderPromotionList, orderDetailList);
            decimal moneyOffPromtionTotal = moneyOffPromotion.SelectMany(x => x.PromotionItems).Sum(x => x.SubPromotionPrice);
            decimal memberPromtionTotal = memberPromotion.SelectMany(x => x.PromotionItems).Sum(x => x.SubPromotionPrice);

            return (moneyOffPromtionTotal > memberPromtionTotal ? moneyOffPromotion : memberPromotion);
        }

        /// <summary>
        /// 计算最佳优惠方案（订单确认页面）
        /// </summary>
        /// <param name="orderPromotionList"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="extendIn"></param>
        /// <param name="list"></param>
        /// <returns></returns>
        public List<OrderPromotionDetail> GetBestPromotion(List<OrderPromotionDetail> orderPromotionList, List<OrderDetail> orderDetailList, List<ExtendIn_Items> extendIn, PromotionDetailList list, List<DiscountIn_Items> discountInData)
        {
            if (orderPromotionList.Count == 0)
            {
                return orderPromotionList;
            }

            List<OrderPromotionDetail> _orderPromotionList = new List<OrderPromotionDetail>();
            //判断是否为自动计算满减优惠
            bool isAutoMoneyOff = !discountInData.Any(x => x.OrderRecord == DataDict.MoneyOff_FullQuantity || x.OrderRecord == DataDict.MoneyOff_FullMoney) && list.moneyOffDeatils?.Count > 0;

            ///是否需要分开计算
            bool partCule = isAutoMoneyOff && list.memberBModels.Any(x => x.FoldPromotionList == null || x.FoldPromotionList.Count == 0 || !x.FoldPromotionList.Contains(PromotionCatetory.MoneyOff));

            if (partCule)
            {
                _orderPromotionList = GetOptimalPromotion(orderPromotionList, orderDetailList);
            }
            else
            {
                //重新计算优惠信息（遇到满减有优惠券叠加以及不与会员权益叠加的情况下，需要计算最佳优惠金额）
                foreach (var item in orderPromotionList)
                {
                    var orderDetail = orderDetailList.FirstOrDefault(x => x.OrderDetailNbr == item.OrderDetailNbr);

                    var promotionList = GetProtionItemByOver(orderDetail.SubTotalPrice, item.PromotionItems.Where(x => x.Type != PromotionType.Group && x.Type != PromotionType.Seckill).ToList());
                    promotionList.AddRange(item.PromotionItems.Where(x => x.Type == PromotionType.Group || x.Type == PromotionType.Seckill).ToList());
                    item.PromotionItems = promotionList;
                }
                _orderPromotionList = orderPromotionList;
            }
            foreach (var item in orderDetailList)
            {
                var promotions = _orderPromotionList.FirstOrDefault(x => x.OrderDetailNbr == item.OrderDetailNbr)?.PromotionItems ?? new List<PromotionItem>();
                if (promotions.Count == 0) { continue; }
                item.SubTotalPrice = item.OrlSalePrice.Value * item.Quantity - promotions.Sum(o => o.SubPromotionPrice);
            }

            return _orderPromotionList;
        }

        /// <summary>
        /// 计算最佳优惠方案（订单提交）
        /// </summary>
        /// <param name="requestModel"></param>
        /// <param name="list"></param>
        /// <param name="orderPromotionList"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        public List<OrderPromotionDetail> GetBestPromotion(OrderSubmitSModel requestModel, PromotionDetailList list, List<OrderPromotionDetail> orderPromotionList, List<OrderDetail> orderDetailList)
        {
            if (orderPromotionList.Count == 0)
            {
                return orderPromotionList;
            }
            List<OrderPromotionDetail> _orderPromotionList = new List<OrderPromotionDetail>();
            List<PromotionData> extendIn = new List<PromotionData>();
            if (!string.IsNullOrWhiteSpace(requestModel.promotionData))
            {
                extendIn = JsonConvert.DeserializeObject<List<PromotionData>>(requestModel.promotionData);
            }

            bool isAutoMoneyOff = !extendIn.Any(x => x.RightsID == DataDict.MoneyOff_FullQuantity.ToString() || x.RightsID == DataDict.MoneyOff_FullMoney.ToString()) && list.moneyOffDeatils?.Count > 0;
            bool partCule = isAutoMoneyOff && list.memberBModels.Any(x => x.FoldPromotionList == null || x.FoldPromotionList.Count == 0 || !x.FoldPromotionList.Contains(PromotionCatetory.MoneyOff));

            if (partCule)
            {
                _orderPromotionList = GetOptimalPromotion(orderPromotionList, orderDetailList);
            }
            else
            {
                //重新计算优惠信息（遇到满减有优惠券叠加以及不与会员权益叠加的情况下，需要计算最佳优惠金额）
                foreach (var item in orderPromotionList)
                {
                    var orderDetail = orderDetailList.FirstOrDefault(x => x.OrderDetailNbr == item.OrderDetailNbr);

                    item.PromotionItems = GetProtionItemByOver(orderDetail.SubTotalPrice, item.PromotionItems);
                }
                _orderPromotionList = orderPromotionList;
            }
            foreach (var item in orderDetailList)
            {
                var info = _orderPromotionList.FirstOrDefault(x => x.OrderDetailNbr == item.OrderDetailNbr);
                var promotions = info?.PromotionItems ?? new List<PromotionItem>();
                if (promotions.Count == 0) { continue; }

                item.SubTotalPrice = item.OrlSalePrice.Value * item.Quantity - info.PromotionItems.Sum(o => o.SubPromotionPrice);
                item.SubTotalPrice2 = (double)item.SubTotalPrice - item.BackPrice;
                item.SubTotalPoints = item.OrlSalePoint.Value * item.Quantity - info.PromotionItems.Sum(o => o.SubPromotionPoints);
                item.SubTotalPoints2 = (double)item.SubTotalPoints - item.BackPoints;
            }
            return _orderPromotionList;

        }





    }

}