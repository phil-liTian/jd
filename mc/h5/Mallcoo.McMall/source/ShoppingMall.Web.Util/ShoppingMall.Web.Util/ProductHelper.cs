using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util
{
    /// <summary>
    /// 商品 帮助类
    /// </summary>
    public static class ProductHelper
    {
        /// <summary>
        /// 获取商品下架状态
        /// </summary>
        /// <param name="saleStatus">商品自带的上架状态</param>
        /// <param name="putawayStartTime">商品配置的上架时间</param>
        /// <param name="putawayEndTime">商品配置的下架时间</param>
        /// <returns></returns>
        public static OnSaleStatus GetSaleStatus(OnSaleStatus saleStatus, DateTime? putawayStartTime, DateTime? putawayEndTime)
        {
            DateTime nowTime = DateTime.Now;

            if (saleStatus != OnSaleStatus.OnSale) { return saleStatus; }

            //设置了 上、下架时间 ，且当前不在该时间段内，则商品处于 下架 状态
            if ((putawayStartTime != null && putawayStartTime > nowTime) || (putawayEndTime != null && putawayEndTime <= nowTime))
            {
                saleStatus = OnSaleStatus.Offline;
            }

            return saleStatus;
        }

        #region 规格价格积分验证
        /// <summary>
        /// 规格价格积分验证
        /// </summary>
        /// <param name="productMoney">基础配置 金额转换值</param>
        /// <param name="productBonus">基础配置 积分转换值</param>
        /// <param name="sumPrice">总价</param>
        /// <param name="price">需支付</param>
        /// <param name="skuDesc">sku 描述/名称</param>
        /// <param name="pagePoint">页面上计算好的积分值</param>
        /// <returns>bool：是否验证通过（true：验证通过），string：验证不通过时的错误消息</returns>
        public static Tuple<bool, string> CheckPoint(decimal productMoney, decimal productBonus, decimal sumPrice, decimal price,
            string skuDesc, decimal pagePoint)
        {
            //需支付的金额 必须要小于 总价
            if (price > sumPrice)
            {
                return new Tuple<bool, string>(false, "【" + skuDesc + "】这种规格的需支付金额不能大于总价");
            }

            var point = GetPointByPrice(productMoney, productBonus, sumPrice, price);

            if (point != pagePoint)
            {
                return new Tuple<bool, string>(false, "【" + skuDesc + "】这种规格的积分没有按照比例计算");
            }

            return new Tuple<bool, string>(true, string.Empty);
        }
        #endregion

        #region 计算规格积分
        /// <summary>
        /// 计算规格积分 - 根据传入的 需支付 金额
        /// </summary>
        /// <param name="productMoney">基础配置 金额转换值</param>
        /// <param name="productBonus">基础配置 积分转换值</param>
        /// <param name="sumPrice">总价</param>
        /// <param name="price">需支付</param>
        /// <returns>积分</returns>
        public static decimal GetPointByPrice(decimal productMoney, decimal productBonus, decimal sumPrice, decimal price)
        {
            //计算公式：（总价 - 需支付） / 每xx元 * 换算的xx积分，结果向上取整
            decimal point = ((sumPrice - price) / productMoney) * productBonus;
            point = Math.Ceiling(point);

            return point;
        }

        /// <summary>
        /// 计算积分价值 - 根据传入的金额，按照积分兑换比例获取到积分价值
        /// </summary>
        /// <param name="productMoney"></param>
        /// <param name="productBonus"></param>
        /// <param name="price"></param>
        /// <returns></returns>
        public static decimal GetPriceByPoint(decimal productMoney, decimal productBonus, decimal point)
        {
            if (point == 0) {
                return point;
            }
            decimal price = Math.Floor(point * productMoney * 100 / productBonus) / 100;
            //decimal price = (point / productBonus) * productMoney; 计算不精确
            //price = Math.Ceiling(price);

            return price;
        }

        /// <summary>
        /// 计算规格积分 - 根据传入的 需支付 金额比例
        /// </summary>
        /// <param name="productMoney">基础配置 金额转换值</param>
        /// <param name="productBonus">基础配置 积分转换值</param>
        /// <param name="sumPrice">总价</param>
        /// <param name="scale">需支付金额比例</param>
        /// <returns>Item2：按比例计算后的 需支付 金额，Item2：按比例计算后的 积分</returns>
        public static Tuple<decimal, decimal> GetPointByScale(decimal productMoney, decimal productBonus, decimal sumPrice, double scale)
        {
            decimal scaleDecimal = ((decimal)scale) / 100;
            decimal price = 0;
            if (scaleDecimal == 1)  //全积分支付
            {
                price = 0;
            }
            else if (scaleDecimal == 0)  //表示全金额支付
            {
                price = sumPrice;
            }

            else
            {
                if (sumPrice < 1)
                {
                    price = sumPrice;
                }
                else
                {
                    //获取需要计算积分的金额（保证必须是整数）
                    decimal pointPrice = sumPrice * scaleDecimal;
                    //防止要计算积分的金额有小数
                    decimal floorPointPrice = Math.Floor(pointPrice);
                    if (pointPrice != floorPointPrice)
                    {
                        pointPrice = floorPointPrice;
                    }
                    //表示 总价 大于0，但按照比例计算后的 积分金额 小于1，则直接将其置为 1 
                    if (pointPrice == 0)
                    {
                        pointPrice = 1;
                    }
                    price = sumPrice - pointPrice;
                }
            }
            decimal point = GetPointByPrice(productMoney, productBonus, sumPrice, price);

            return new Tuple<decimal, decimal>(price, point);
        }
        #endregion

        #region 获取该商品的默认sku的售价的中文描述
        /// <summary>
        /// 获取该商品的默认sku的售价的中文描述
        /// </summary>
        /// <param name="product">商品实体</param>
        /// <param name="specDescList">该商品拥有的所有sku</param>
        /// <param name="specExpenList">该商品拥有的所有sku的所有价格</param>
        /// <returns></returns>
        public static string GetPriceDesc(Product product, List<ProductSaleDesc> specDescList, List<ProductSpecExpenses> specExpenList)
        {
            string priceDesc = string.Empty;
            var specExten = GetDefault(product, specDescList, specExpenList);
            if (specExten == null) { return priceDesc; }
            priceDesc = GetPriceDesc(specExten.Price, specExten.Points);
            return priceDesc;
        }
        #endregion

        #region 获取该商品的默认sku的成本价

        /// <summary>
        /// 获取该商品的默认sku的成本价
        /// </summary>
        /// <param name="product"></param>
        /// <param name="specDescList"></param>
        /// <param name="specExpenList"></param>
        /// <returns></returns>
        public static string GetCostPriceDesc(Product product, List<ProductSaleDesc> specDescList, List<ProductSpecExpenses> specExpenList)
        {
            string costPriceDesc = "--";
            var specExten = GetDefault(product, specDescList, specExpenList);
            if (specExten == null) { return costPriceDesc; }

            costPriceDesc = specExten.CostPrice.ToString();
            return costPriceDesc;
        }

        #endregion

        #region 获取默认规格的售价
        /// <summary>
        /// 获取默认规格的售价
        /// </summary>
        /// <param name="specDescList">规格集合</param>
        /// <param name="specExpenList">规格对应的价格集合</param>
        /// <returns></returns>
        public static ProductSpecExpenses GetDefault(Product product, List<ProductSaleDesc> specDescList, List<ProductSpecExpenses> specExpenList)
        {
            if (product == null || specDescList == null || specDescList.Count == 0 || specExpenList == null || specExpenList.Count == 0)
            {
                return null;
            }
            var specDefault = specDescList.FirstOrDefault(x => x.IsDefault);
            if (specDefault == null)
            {
                specDefault = specDescList[0];
            }
            var specExten = specExpenList.FirstOrDefault(x => x.ProductID == product.ID && x.ProductSpecID == specDefault.ID);

            return specExten;
        }
        #endregion

        #region 获取对应的 价格中文描述

        /// <summary>
        /// 获取价格金额
        /// </summary>
        /// <param name="price"></param>
        /// <param name="et"></param>
        /// <returns></returns>
        public static string GetPriceCash(decimal price, ExpensesType et)
        {
            decimal _price = 0;
            int etInt = (int)et;
            if ((etInt & 1) == 1 || (etInt == 4))
            {
                _price = price;
            }
            return _price.ToString(); 
        }
        
        /// <summary>
        /// 获取价格积分
        /// </summary>
        /// <param name="points"></param>
        /// <param name="et"></param>
        /// <returns></returns>
        public static string GetPricePoint(decimal points, ExpensesType et)
        {
            decimal _points = 0;
            int etInt = (int)et;
            if ((etInt & 2) == 2 || (etInt == 4))
            {
                _points = points;
            }
            return _points.ToString();
        }

        /// <summary>
        /// 获取对应的 价格中文描述
        /// </summary>
        /// <param name="price">金额</param>
        /// <param name="points">积分</param>
        /// <param name="et">计费方式</param>
        /// <returns></returns>
        public static String GetPriceDesc(decimal price, decimal points, ExpensesType et)
        {
            decimal _price = 0;
            decimal _points = 0;
            int etInt = (int)et;
            if ((etInt & 1) == 1 || (etInt == 4))
            {
                _price = price;
            }
            if ((etInt & 2) == 2 || (etInt == 4))
            {
                _points = points;
            }
            return GetPriceDesc(_price, _points);
        }

        /// <summary>
        /// 获取对应的 价格中文描述
        /// </summary>
        /// <param name="price">金额</param>
        /// <param name="points">积分</param>
        /// <returns></returns>
        public static String GetPriceDesc(decimal price, decimal points)
        {
            price = Math.Round(price, 2);
            points = Math.Ceiling(points);
            string priceDesc = string.Empty;
            if (price > 0)
            {
                priceDesc += string.Format("{0}元", price);
            }
            if (price > 0 && points > 0)
            {
                priceDesc += "+";
            }
            if (points > 0)
            {
                priceDesc += string.Format("{0}积分", points);
            }
            if (string.IsNullOrEmpty(priceDesc))
            {
                priceDesc = "0";
            }
            return priceDesc;
        }

        /// <summary>
        /// 根据订单详情获取优惠信息
        /// </summary>
        /// <param name="promotionItems"></param>
        /// <param name="orderDetail"></param>
        /// <returns></returns>
        public static List<Tuple<PromotionCatetory, decimal, decimal,decimal>> GetPromotion(List<PromotionItem> promotionItems,OrderDetail orderDetail) {
            if (promotionItems == null && promotionItems.Count == 0) {
                return new List<Tuple<PromotionCatetory, decimal, decimal, decimal>> {
                    new Tuple<PromotionCatetory, decimal, decimal,decimal>(PromotionCatetory.Member,orderDetail.DiscountPrice*(orderDetail.Quantity-orderDetail.BackQuantity),orderDetail.DiscountPoints*(orderDetail.Quantity-orderDetail.BackQuantity),0)
                };
            }
            var list = new List<Tuple<PromotionCatetory, decimal, decimal, decimal>>();
            var query = from a in promotionItems
                        select new
                        {
                            type = GetPromotionType(a.Type),
                            price = a.SubPromotionPrice,
                            points = a.SubPromotionPoints,
                            scAmount=a.SubSCAmount,
                        };
           var query1 = (from a in query
                         group a by a.type into gp
                         select new
                         {
                             type = gp.Key,
                             price = gp.Sum(o => o.price),
                             points = gp.Sum(o => o.points),
                             scAmount=gp.Sum(o=>o.scAmount),
                         }).OrderBy(o=>o.type).ToList();
            foreach (var item in query1)
            {
                list.Add(new Tuple<PromotionCatetory, decimal, decimal,decimal>(item.type,item.price,item.points,item.scAmount));
            }
            return list;
        }
        /// <summary>
        /// 获取优惠分类
        /// </summary>
        /// <returns></returns>
        public static List<PromotionCatetory> GetPromotionCatetoryList() {
            var list = new List<PromotionCatetory>();
            foreach (int v in System.Enum.GetValues(typeof(PromotionCatetory)))
            {
                if (v != (int)PromotionCatetory.None && v!=(int)PromotionCatetory.AgentNone && v!=(int)PromotionCatetory.StaffNone) {
                    list.Add((PromotionCatetory)v);
                }
            }
            return list;
        }
        public static PromotionCatetory GetPromotionType(PromotionType type) {
            switch (type)
            {
                case PromotionType.Member:
                    return PromotionCatetory.Member;
                case PromotionType.Vouchers:
                case PromotionType.DiscountCoupon:
                    return PromotionCatetory.Promotion;
                case PromotionType.Seckill:
                    return PromotionCatetory.Seckill;
                case PromotionType.FullMoney:
                case PromotionType.FullQuantity:
                    return PromotionCatetory.MoneyOff;
                case PromotionType.Group:
                    return PromotionCatetory.Group;
                case PromotionType.Medal:
                    return PromotionCatetory.Medal;
                case PromotionType.TiktokAcitvityDiscount:
                    return PromotionCatetory.TiktokAcitvity;
                default:
                    return PromotionCatetory.None;
            }
        }

        public static string GetPromotionTypeDesc(PromotionCatetory promotionCatetory) {
            return promotionCatetory.GetDescription() + "优惠";
        }

        #endregion
    }
}
