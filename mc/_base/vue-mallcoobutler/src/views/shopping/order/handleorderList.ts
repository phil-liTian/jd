import { isNullOrEmpty } from '@/utils/common'
import { formatImgUrl } from '@/utils/img'
export function handleorderList(result: any, list: any) {
  const nlist = list
  const orderList = result.orderTypes === 'order' ? result?.OrderRoots : result.ReturnOrderRoot
  orderList.forEach((item: any) => {
    const orderdetails = item.OrderDetails
    let orderdetailCount = 0
    let orderTotalPrice = item.Order.TotalPrice2 + item.Order.PostFee
    let orderTotalPoints = item.Order.TotalPoints2 + item.Order.PostFeeToBonus
    let detailTotalDiscountPriceAll = 0 //总优惠金额
    let detailTotalDiscountPointsAll = 0 //总优惠积分
    let showcount = 0
    let TotalPrice = 0
    let showQuantity = 0
    item.Order.isMallOrder = result.isMallOrder || false
    item.Order.isShopOrder = result.isShopOrder || false
    orderdetails.forEach((itemdata: any) => {
      let img = result?.PhotoUrls.find((imgitem: any) => imgitem.RID == itemdata.ProductID)?.Url
      if (img) {
        itemdata.image = formatImgUrl(img, 160, 160, 0, 100)
      }
      if (itemdata.Quantity - itemdata.BackQuantity > 0) {
        showcount += 1
      }
      if (result.orderTypes === 'aftersale') {
        showQuantity = result.isMallOrder ? itemdata.Quantity : itemdata.BackQuantity
        //退款订单
        orderdetailCount += result.isMallOrder ? itemdata.BackQuantity : itemdata.Quantity
        if (item.PromotionItems != null && item.PromotionItems.length > 0) {
          for (var m in item.PromotionItems) {
            var promotionItem = item.PromotionItems[m]
            if (promotionItem.OrderDetailId == itemdata.ID) {
              detailTotalDiscountPointsAll += promotionItem.PromotionPoints
              detailTotalDiscountPriceAll += parseFloat(promotionItem.PromotionPrice)
            }
          }
        } else {
          detailTotalDiscountPointsAll = itemdata.DiscountPoints * itemdata.BackQuantity
          detailTotalDiscountPriceAll = parseFloat(itemdata.DiscountPrice * itemdata.BackQuantity).toFixed(2)
        }
        var salePriceNew = itemdata.SalePrice
        TotalPrice += itemdata.SalePrice * itemdata.BackQuantity
        if (result.isMallOrder) {
          //商场订单
          itemdata.Quantity = itemdata.BackQuantity
          itemdata.returnOrderId = item.ReturnOrder.ID
        }
      } else {
        orderdetailCount += result.isMallOrder ? itemdata.Quantity : itemdata.Quantity - itemdata.BackQuantity
        // 商品原价
        var oringalPriceNew = itemdata.MarketPrice * (itemdata.Quantity - itemdata.BackQuantity)
        // 商品应付
        let salePriceNew = itemdata.Price * (itemdata.Quantity - itemdata.BackQuantity)
        //salePriceNewALL += salePriceNew;
        detailTotalDiscountPriceAll += salePriceNew - itemdata.SubTotalPrice2 //总优惠金额
        showQuantity = itemdata.Quantity - itemdata.BackQuantity
      }
      itemdata.showQuantity = showQuantity
    })

    item.Order.returnStatusNew = ''
    if (result.orderTypes === 'aftersale') {
      //处理退单
      item.Order.returnStatusNew = item.ReturnOrder.ReturnOrderStatus
      orderTotalPrice = item.Order.TotalPrice - item.Order.BackTotalPrice
      item.Order.TotalPrice = TotalPrice
      item.Order.detailTotalDiscountPriceAll = parseFloat(detailTotalDiscountPriceAll).toFixed(2)
      item.Order.detailTotalDiscountPointsAll = detailTotalDiscountPointsAll
      item.Order.detailTotalDiscountDes = getPriceDesc(detailTotalDiscountPriceAll, detailTotalDiscountPointsAll)
      item.ReturnOrder.payNewDes = getPriceDesc(item.ReturnOrder.ReturnAmount, item.ReturnOrder.ReturnBonus)
      item.Order.orderdetailCount = orderdetailCount
      item.Order.orderTotalPrice = orderTotalPrice
      item.Order.orderTotalPrice = orderTotalPrice
      item.Order.orderStatusDesc = handleOrderStatusDesc(item)
    } else {
      //处理订单
      item.Order.invoceData = null
      item.Order.invoceDataClass = ''
      item.Order.OrderOnlineDelivery = item.OrderOnlineDelivery
      if (!!result.Invoices && result.Invoices.length > 0) {
        result.Invoices.forEach((items: any) => {
          if (items.OrderTradeID == item.Order.OrderTradeID) {
            item.Order.invoceData = items
            item.Order.invoceDataClass = 'justify-content: space-between;'
          }
        })
      }
      item.Order.showcount = showcount
      item.Order.orderdetailCount = orderdetailCount
      item.Order.orderTotalPrice = orderTotalPrice.toFixed(2)
      item.Order.orderTotalPoints = orderTotalPoints
      item.Order.orderTotalDes = getPriceDesc(item.Order.orderTotalPrice, item.Order.orderTotalPoints)
      item.Order.detailTotalDiscountPriceAll = detailTotalDiscountPriceAll.toFixed(2)
      item.Order.detailTotalDiscountPriceAll = detailTotalDiscountPriceAll.toFixed(2)
      item.Order.IsShowStockup = item.IsShowStockup
      let orderStatusGoStr = ''
      let orderStatusDesc = ''
      let orderTimes = ''
      let orderStatusClass = ''
      let orderdealClass = ''
      if (item.Order.OrderStatus == 2) {
        orderStatusClass = 'f_color_red'
        if (item.Order.DeliverType == 1) {
          orderStatusGoStr = '备货'
          orderStatusDesc = '待备货'
          orderdealClass = 'icon-zitihexiao'
          if (!item.Order.IsShowStockup) {
            orderStatusDesc = '待提货'
            orderStatusGoStr = '确认提货'
          }
        } else if (item.Order.DeliverType == 2) {
          orderStatusDesc = '待受理'
          orderStatusGoStr = '去受理'
          orderdealClass = 'icon-order'
        }
        orderTimes = isNullOrEmpty(item.Order.PayTime) ? '' : `付款时间:${item.Order.PayTime}`
      } else if (item.Order.OrderStatus == 3) {
        orderdealClass = 'icon-sipping'
        orderStatusClass = 'f_color_red'
        if (item.Order.DeliverType == 1) {
          orderStatusDesc = '待提货'
          orderStatusGoStr = '确认提货'
        } else if (item.Order.DeliverType == 2) {
          if (item.Order.OrderOnlineDelivery.CanCancel) {
            orderStatusDesc = item.Order.OrderOnlineDelivery.DeliveryStatusDesc
            orderStatusGoStr = '取消发货'
          } else {
            orderStatusDesc = '待发货'
            orderStatusGoStr = '去发货'
          }
        }
      } else if (item.Order.OrderStatus == 4) {
        orderdealClass = 'icon-carriage'
        orderStatusClass = 'f_color_org'
        orderStatusDesc = '已发货'
        orderStatusGoStr = '查看物流'
        if (item.Order.TransportFormType != 4) {
          orderTimes = isNullOrEmpty(item.Order.ShipTime) ? '' : `发货时间:${item.Order.ShipTime}`
        }
      } else if (item.Order.OrderStatus == 8) {
        //交易成功
        // orderStatusGoStr = '交易成功'
        orderStatusDesc = '交易成功'
        orderdealClass = ''
        orderStatusClass = 'f_color_green'
      } else if (item.Order.OrderStatus == 10 || item.Order.OrderStatus == 12) {
        //交易关闭
        orderStatusDesc = '交易关闭'
        orderdealClass = ''
        orderStatusClass = ''
      }
      item.Order.orderTimes = orderTimes
      item.Order.orderdealClass = orderdealClass
      item.Order.orderStatusClass = orderStatusClass
      item.Order.orderStatusDesc = orderStatusDesc
      item.Order.orderStatusGoStr = result.isMallOrder ? (item.Order.returnStatusNew = '' ? orderStatusGoStr : '') : orderStatusGoStr
      item.Order.detailTotalDiscountDes = getPriceDesc(item.Order.TotalDiscountPrice, item.Order.TotalDiscountPoints)
    }
    result.Shops?.forEach((itemshop: any) => {
      if (item.Order.ShopID === itemshop.ShopID) {
        if (!isNullOrEmpty(itemshop.Logo)) {
          item.Order.shopLogo = itemshop.Logo
          item.Order.isHaveShopLogo = true
        } else {
          item.Order.isHaveShopLogo = false
        }
        item.Order.shopName = itemshop.ShopName
      }
    })
    item.showOrdetType = result.orderTypes
    nlist.push(item)
  })
  return nlist
}
const handleOrderStatusDesc = (item: any) => {
  const returnItem = item.ReturnOrder
  if (item.Order.isMallOrder || item.Order.isShopOrder) {
    //商场售后订单
    const returnstatusObj: any = {
      1: {
        name: '退款申请中',
        info: '',
        showIcon: '',
        color: 'f_color_red',
        btms: '',
        btmicon: '',
      },
      2: { name: '退款驳回', info: '', showIcon: false, color: 'f_color_red', btms: '去审核', btmicon: 'icon-audit' },
      3: { name: '退款中', info: '', showIcon: false, color: 'f_color_org', btms: '查看售后', btmicon: 'icon-refund' },
      4: { name: '退款完成', info: '', showIcon: false, color: 'f_color_green', btms: '查看售后', btmicon: 'icon-refund' },
      5: { name: '退款失败', info: returnItem.ReturnFailReason, showIcon: isNullOrEmpty(returnItem.ReturnFailReason), color: 'f_color_red', btms: '查看售后', btmicon: 'icon-refund' },
      6: { name: '审核通过', info: '', showIcon: false, color: 'f_color_green', btms: '查看售后', btmicon: 'icon-refund' },
      7: { name: '退货中', info: '', showIcon: false, color: 'f_color_green', btms: '查看售后', btmicon: 'icon-refund' },
      8: { name: '取消退款', info: '', showIcon: false, color: 'f_color_green', btms: '查看售后', btmicon: 'icon-refund' },
      12: { name: '退款驳回', info: '', showIcon: false, color: 'f_color_red' },
    }
    if (returnItem.ReturnOrderStatus == 6) {
      if (item.Order.OrderStatus == 8) {
        return { name: '售后中', info: '', showIcon: false, color: 'f_color_org' }
      } else {
        return { name: '退款中', info: '', showIcon: false, color: 'f_color_org' }
      }
    } else {
      return returnstatusObj[`${returnItem.ReturnOrderStatus}`]?.name ? returnstatusObj[`${returnItem.ReturnOrderStatus}`] : { name: '', showIcon: false, info: '' }
    }
  } else {
    //商户售后订单
    const returnstatusObj: any = {
      1: { name: '', info: '', showIcon: false, color: '', btms: '去审核', btmicon: 'icon-audit' },
      5: {
        name: '退款失败',
        info: returnItem.ReturnFailReason,
        showIcon: !isNullOrEmpty(returnItem.ReturnFailReason),
        color: 'f_color_red',
      },
      7: { name: '退货中', info: '', showIcon: false, color: 'f_color_green' },
      12: { name: '退款驳回', info: '', showIcon: false, color: 'f_color_red' },
    }
    if (returnItem.ReturnOrderStatus == 6) {
      if (item.Order.OrderStatus == 8) {
        return { name: '售后中', info: '', showIcon: false, color: 'f_color_org', btms: '同意退款', btmicon: 'icon-refund' }
      } else {
        return { name: '退款中', info: '', showIcon: false, color: 'f_color_org', btms: '同意退款', btmicon: 'icon-refund' }
      }
    } else {
      return returnstatusObj[`${returnItem.ReturnOrderStatus}`]?.name ? returnstatusObj[`${returnItem.ReturnOrderStatus}`] : { name: '', showIcon: false, info: '' }
    }
  }
}
function getPriceDesc(price: any, point: any) {
  price = parseFloat(price).toFixed(2)
  let points = parseInt(point)
  var priceDesc = ''
  if (price > 0) {
    priceDesc += price + '元'
  }
  if (price > 0 && points > 0) {
    priceDesc += '+'
  }
  if (points > 0) {
    priceDesc += points + '积分'
  }
  if (isNullOrEmpty(priceDesc)) {
    priceDesc = '0.00元'
  }
  return priceDesc
}
