<template>
  <div :class="['wrap', { wrappadding: !btmBtnObj.show }]" v-if="orderDetail?.Order">
    <div class="sectit">订单详情</div>
    <div class="orderinfo_hd">
      <div class="bar">订单编号：{{ orderDetail?.Order?.OrderNo }}</div>
      <div class="bar">
        订单状态：
        <span class="detail_orange">{{ orderDetail?.Order?.orderStatusDes }}</span>
        <span class="detailmark" @click="handleOrderMarks" v-if="orderDetail?.ReturnOrders[0]?.IsOffline && refundOrderId != ''">查看标记</span>
        <span class="detailmark" v-if="orderDetail.OrderOnlineDelivery.DeliveryStatusDesc" @click="handlebtmBtns"
          >({{ orderDetail.OrderOnlineDelivery.DeliveryStatusDesc }} {{ orderDetail.OrderOnlineDelivery.CanCancel ? '取消发货' : '' }})</span
        >
      </div>
      <div class="bar">创建时间：{{ orderDetail.Order.CreateTime }}</div>
      <div class="bar">付款时间：{{ orderDetail.Order.PayTime }}</div>
      <div class="bar">
        下单人：{{ orderDetail.Order.submitper }}
        <span class="detailmark" @click="handleCallPhone">联系下单人</span>
      </div>
      <div class="bar" v-if="orderDetail.LastPickUpTime">最后核销时间：{{ orderDetail.Order.LastPickUpTime }}</div>
      <div class="bar">配送方式：{{ orderDetail.Order.tranportTypeDesc }}</div>
      <template v-if="orderDetail.Order.OrderType == 3">
        <div class="bar" v-for="items in orderDetail.Order.waimaiObj" :key="items.name">{{ items.name }}：{{ items.value }}</div>
      </template>
      <div class="bar" v-if="orderDetail.Order.pickUpDes">提货状态：{{ orderDetail.Order.pickUpDes }}</div>
      <div class="bar" v-if="orderDetail.Order.ClientRemark">备注：{{ orderDetail.Order.ClientRemark }}</div>
      <div class="bar" v-if="orderDetail.Order.DeliverType === 2">
        物流信息：
        <div class="dinforbox">
          <div class="box_flex">
            <div class="name">{{ orderDetail.Order.Receiver }} {{ orderDetail.Order.ReceiverPhone }}</div>
            <div class="addr">{{ orderDetail.Order.transportInfo }}</div>
          </div>
          <span class="detailmark" @click="handleAddreCopy('delivery')">复制</span>
        </div>
      </div>
    </div>
    <div class="sectit">订单明细</div>
    <div class="pm-list orderlist" v-if="showOrderDetails?.length">
      <div class="pm-item">
        <div class="pmcon" v-for="(item, index) in showOrderDetails" :key="index">
          <div class="pm-con-inner">
            <div class="p-pic">
              <nut-image class="img" :src="item.image" alt=""></nut-image>
            </div>
            <div class="p-info">
              <div class="title font16">{{ item.ProductName }}</div>
              <div class="desc font14 f_color666">
                <span>{{ item.PropertyValueNames }}</span>
              </div>
              <div class="pnum font18">
                ×<span>{{ item.Quantity }}</span>
              </div>
            </div>
          </div>
          <div class="pm-infor">
            <div class="bar">
              <span>销售价：</span><span class="fr">{{ item.onsalePriceNew }}元</span>
            </div>
            <div class="bar">
              <span>应付金额：</span> <span class="fr">{{ item.newpriceDes }}</span>
            </div>
            <div class="bar" v-if="item.allpromotionDes != '0.00元'">
              <span> 合计优惠：</span> <span class="fr">{{ item.allpromotionDes }}</span>
            </div>
            <template v-if="item.promotionItems?.length">
              <div class="bar barindent" v-for="(promotionItem, indexs) in item.promotionItems" :key="indexs">
                <span> {{ promotionItem.PromotionName }}：</span>
                <span class="fr">{{ promotionItem.promotionItemDes }}</span>
              </div>
            </template>
            <div class="bar">
              <span>实付金额：</span> <span class="fr">{{ item.totalPDes }}</span>
            </div>
          </div>
        </div>
        <div class="pm-total" id="totalpay">
          <div class="postfee" v-if="totalObj.postFee > -1">合计运费：{{ totalObj.postFee }}元</div>
          <div>
            <div v-if="totalObj.count > 0">共计:{{ totalObj.count }}件</div>
            合计实付金额：{{ totalObj.total }}
          </div>
        </div>
      </div>
    </div>
    <div class="fixb_btn" v-if="btmBtnObj.show">
      <div class="button btn2" @click="handlebtmBtns">{{ btmBtnObj.name }}</div>
    </div>
  </div>
  <orderStatusHandles ref="orderstatusHanlesRef" @refreshdetails="getOrderDetail"> </orderStatusHandles>
  <van-dialog v-model:show="orderMarkObj.show" title="线下处理退款单" @confirm="orderMarkObj.show = false" confirmButtonText="关闭">
    <van-field input-align="right" rows="2" maxlength="100" type="textarea" center v-model="orderMarkObj.text" label="处理方式："></van-field>
    <van-field input-align="right" center v-model="orderMarkObj.time" label="处理时间："></van-field>
  </van-dialog>
</template>
<script lang="ts" setup>
import dayjs from 'dayjs'
import orderStatusHandles from '../../components/orderStatusHandles.vue'
import { callPhone } from '@/utils/appbridge'
import { showConfirmDialog } from 'vant'
import { showToast } from '@nutui/nutui'
import clipboard3 from 'vue-clipboard3'
const { toClipboard } = clipboard3()
const use_Router = useRouter()
const route = useRoute()
const orderId = ref(route.query.orderid || '')
const refundOrderId = ref(route.query.refundOrderId || '')
const orderDetail = ref<any>({})
const showOrderDetails = ref<any>([])
const totalObj = ref<any>({ count: 0, postFee: -1, total: '' })
const btmBtnObj = ref({ show: false, name: '' })
const orderstatusHanlesRef = ref()
const orderMarkObj = ref<any>({ show: false, text: '', time: '' })
const transportObj = ref<any>({
  1: '快递',
  2: 'EMS',
  3: '平邮',
  4: '京东速配',
  10: '堂食',
  11: '及时送',
  0: '到店自提',
})
onMounted(() => {
  getOrderDetail()
})
const getOrderDetail = async () => {
  const res: any = await getShoppingOrderDetailApi({
    orderID: route.query.orderid,
    source: 2,
    mallId: useUserStore().mid,
    shopId: useUserStore().sid || 0,
  })
  if (res?.Code === 1 && res?.Data) {
    const result = res.Data
    let orderStatusDes = ''
    let submitper = `${result.Order.UserName} ${result.Order.Mobile}`
    let tranportTypeDesc = ''
    let pickUpDes = ''
    // url 未传退单id 根据返回数据查询退单id ，目前问题暴露在消息推送时候未传退单id 导致订单明细无法展示
    // if (result.Order.IsAllRefund && isNullOrEmpty(refundOrderId.value) && result.ReturnOrders?.length) {
    //   refundOrderId.value = result.ReturnOrders[result.ReturnOrders?.length - 1]?.ID
    // }
    result.Order.transportInfo = `${result.Order.Province}${result.Order.City}${result.Order.District}${result.Order.ReceiveAddress}`
    //订单数据
    //新增优惠类型
    for (const detail in result.OrderDetails) {
      const detailitem = result.OrderDetails[detail]
      const promotionArray = []
      if (isNullOrEmpty(refundOrderId.value)) {
        for (const promotion in result.PromotionItems) {
          const promotionitem = result.PromotionItems[promotion]
          if (promotionitem && detailitem.ID == promotionitem.OrderDetailId) {
            promotionArray.push(promotionitem)
          }
        }
      } else {
        for (const promotion in result.ReturnPromotionItems) {
          const promotionitem = result.ReturnPromotionItems[promotion]
          if (promotionitem && refundOrderId.value == promotionitem.ReturnOrderId) {
            promotionArray.push(promotionitem)
          }
        }
      }
      detailitem.promotionItems = promotionArray
    }
    result.Order.IsShowStockup = result.IsShowStockup
    if (isNullOrEmpty(refundOrderId.value)) {
      var orderStatus = result.Order.OrderStatus
      switch (orderStatus) {
        case 1:
          orderStatusDes = '待支付'
          btmBtnObj.value.show = false
          break
        case 2:
          orderStatusDes = '待受理'
          if (result.Order.DeliverType == 2) {
            btmBtnObj.value = { show: true, name: '去受理' }
          } else if (result.Order.DeliverType == 1) {
            orderStatusDes = '待备货'
            btmBtnObj.value = { show: true, name: '备货' }
            if (!result.Order.IsShowStockup) {
              orderStatusDes = '待提货'
              btmBtnObj.value = { show: true, name: '确认提货' }
            }
          }
          break
        case 3:
          orderStatusDes = '已受理'
          if (result.Order.DeliverType == 2) {
            btmBtnObj.value = { show: true, name: '去发货' }
          } else if (result.Order.DeliverType == 1) {
            orderStatusDes = '待备货'
            btmBtnObj.value = { show: true, name: '确认提货' }
          }
          break
        case 4:
          orderStatusDes = '已发货'
          btmBtnObj.value = { show: true, name: '查看物流' }
          break
        case 8:
          orderStatusDes = '交易成功'
          if (result.Order.DeliverType == 2) {
            btmBtnObj.value = { show: true, name: '查看物流' }
          } else {
            btmBtnObj.value = { show: false, name: '' }
          }
          break
        case 10:
        case 12:
          orderStatusDes = '交易关闭'
          btmBtnObj.value = { show: false, name: '' }
          break
      }
      handleOrderPay(result)
    } else {
      //退单数据
      let orderDetailId = 0
      let ReturnOrders: any = []
      let orderDetails = result.OrderDetails
      result.ReturnOrders.forEach((returnOrder: any) => {
        if (returnOrder.ID == refundOrderId.value) {
          ReturnOrders.push(returnOrder)
          orderDetailId = returnOrder.ReturnOrderDetailID
        }
      })
      result.ReturnOrders = ReturnOrders
      let OrderDetails: any = []
      result.OrderDetails.forEach((orderDetail: any) => {
        if (orderDetail.ID == orderDetailId) {
          OrderDetails.push(orderDetail)
        }
      })
      result.OrderDetails = OrderDetails
      orderDetails = result.OrderDetails
      const refundOrder = result.ReturnOrders[0]
      const itemdata = result.OrderDetails[0]
      let needCountCount = itemdata.BackQuantity
      switch (refundOrder.ReturnOrderStatus) {
        case 1:
          orderStatusDes = '退款申请中'
          break
        case 2:
          orderStatusDes = '退款驳回'
          break
        case 3:
          orderStatusDes = '打款中'
          break
        case 4:
          orderStatusDes = refundOrder.IsOffline ? '退款完成（线下）' : '退款完成'
          break
        case 5:
          orderStatusDes = '退款失败'
          break
        case 6:
          orderStatusDes = '审核通过'
          break
        case 7:
          orderStatusDes = '退货中'
          break
        case 8:
          orderStatusDes = '取消退款'
          needCountCount = itemdata.Quantity
          break
      }
      result.Order.returnOrderIDA = refundOrder.ReturnOrderDetailID
      btmBtnObj.value = { show: true, name: '查看售后' }
      handleRefundpay(result)
    }
    if (result.Order.DeliverType == 1) {
      tranportTypeDesc = result.Order.OrderType === 3 ? transportObj.value[result.Order.TransportFormType] : '自提'
      pickUpDes = handlePickUpDes(result.orderDetailPickUps)?.pickUpDes
    } else if (result.Order.DeliverType == 2) {
      tranportTypeDesc = transportObj.value[result.Order.TransportFormType]
    }
    result.Order.hasReturn = !isNullOrEmpty(refundOrderId.value)
    result.Order.pickUpDes = pickUpDes
    result.Order.waimaiObj = handlePickUpDes(result.orderDetailPickUps)?.waimaiObj
    result.Order.tranportTypeDesc = tranportTypeDesc
    result.Order.submitper = submitper
    result.Order.orderStatusDes = orderStatusDes
    orderDetail.value = result
    if (result.OrderOnlineDelivery.CanCancel) {
      btmBtnObj.value = { show: false, name: '取消发货' }
    }
    if (useUserStore().utype == '2') {
      btmBtnObj.value = { show: false, name: '' }
    }
  }
}
// 处理订单数据
const handleOrderPay = (result: any) => {
  let paymoney = 0 //实付金额
  let orderdetailCount = 0
  let showOrderDetail = []
  const orderDetails = result.OrderDetails
  for (var i in orderDetails) {
    if (orderDetails[i].OrderMode == 2 || orderDetails[i].Status == -1) {
      continue
    }
    var newCount = orderDetails[i].Quantity - orderDetails[i].BackQuantity
    if (newCount == 0) {
      continue
    }

    var itemdata = orderDetails[i]
    itemdata.Quantity = newCount
    orderdetailCount += newCount
    // 商品原价
    itemdata.oringalPriceNew = (itemdata.MarketPrice * newCount).toFixed(2)
    //销售价格
    itemdata.onsalePriceNew = (itemdata.Price * newCount).toFixed(2)
    // 应付金额

    //商品实付
    //itemdata.salePriceNew = (itemdata.SalePrice * newCount).toFixed(2);

    //显示数量
    itemdata.Quantity = newCount

    //计算总优惠价格
    itemdata.detailTotalDiscountPrice = itemdata.priceNew - itemdata.salePriceNew
    //使用积分
    itemdata.SubTotalPoints2 = (itemdata.Points * newCount).toFixed(2)
    //商品实付
    // itemdata.SubTotalPrice2 = itemdata.salePriceNew;
    //计算总优惠
    var allpromotionPrice = 0
    var allpromotionPoints = 0 // util.isNullOrEmpty(itemdata.DiscountPoints)?
    if (itemdata.promotionItems && itemdata.promotionItems.length > 0) {
      for (var j in itemdata.promotionItems) {
        var pomotiondata = itemdata.promotionItems[j]
        if (itemdata.ID == pomotiondata.OrderDetailId) {
          pomotiondata.PromotionPrice = parseFloat(pomotiondata.PromotionPrice).toFixed(2)
          allpromotionPoints += pomotiondata.PromotionPoints
          allpromotionPrice += pomotiondata.PromotionPrice
        }
        pomotiondata.promotionItemDes = GetPriceDesc(pomotiondata.PromotionPrice, pomotiondata.PromotionPoints)
      }
      itemdata.allpromotionPoints = allpromotionPoints
      itemdata.allpromotionPrice = parseFloat(allpromotionPrice).toFixed(2)
    } else {
      itemdata.allpromotionPoints = itemdata.DiscountPoints * newCount
      itemdata.allpromotionPrice = parseFloat(itemdata.DiscountPrice * newCount).toFixed(2)
    }
    itemdata.allpromotionDes = GetPriceDesc(itemdata.allpromotionPrice, itemdata.allpromotionPoints)
    itemdata.salePriceNew = (itemdata.onsalePriceNew - itemdata.allpromotionPrice).toFixed(2)
    // 商品应付
    itemdata.priceNew = (parseFloat(itemdata.allpromotionPrice) + parseFloat(itemdata.SubTotalPrice)).toFixed(2)
    itemdata.pointsNew = (parseFloat(itemdata.allpromotionPoints) + parseFloat(itemdata.SubTotalPoints)).toFixed(2)
    itemdata.newpriceDes = GetPriceDesc(itemdata.priceNew, itemdata.pointsNew)
    itemdata.totalPDes = GetPriceDesc(itemdata.SubTotalPrice2, itemdata.SubTotalPoints2)
    //实际金额对应 SubTotalPrice2  积分 SubTotalPoints2
    var productid = itemdata.ProductID
    for (var m in result.PhotoUrls) {
      var imageitem = result.PhotoUrls[m]
      if (imageitem.RID == productid) {
        itemdata.image = formatImgUrl(imageitem.Url, 160, 160, 0, 100)
      }
    }
    showOrderDetail.push(itemdata)
  }
  //不能直接用orderDomain.Order.TotalPrice3，因为在退款时，里面的运费没有去掉
  let orderTotalPrice: any = result.Order.TotalPrice + result.Order.PostFee - paymoney - result.Order.BackTotalPrice
  let orderTotalPoints = result.Order.TotalPoints + result.Order.PostFeeToBonus - paymoney - result.Order.BackTotalPoints
  orderTotalPrice = parseFloat(orderTotalPrice).toFixed(2)
  showOrderDetails.value = showOrderDetail
  totalObj.value = {
    count: orderdetailCount,
    postFee: result.Order.DeliverType == 2 ? result.Order.PostFee : -1,
    total: GetPriceDesc(orderTotalPrice, orderTotalPoints),
  }
}
//处理退单数据
const handleRefundpay = (result: any) => {
  const refundOrder = result.ReturnOrders[0]
  const itemdata = result.OrderDetails[0]
  const needCountCount = itemdata.BackQuantity
  const showOrderDetail = []
  let orderdetailCount = 0
  let paymoney = 0 //实付金额
  // 商品原价
  itemdata.oringalPriceNew = (itemdata.MarketPrice * needCountCount).toFixed(2)
  // 商品应付
  itemdata.priceNew = (itemdata.Price * needCountCount).toFixed(2)
  const onsalestr = (isNullOrEmpty(itemdata.OrlSalePrice) ? itemdata.SalePrice : itemdata.OrlSalePrice) * needCountCount
  itemdata.onsalePrice = parseFloat(onsalestr).toFixed(2)
  //itemdata.onsalePriceNew = parseFloat((util.isNullOrEmpty(itemdata.OrlSalePrice) ? itemdata.SalePrice : itemdata.OrlSalePrice) * needCountCount).toFixed(2);
  //销售价格
  itemdata.onsalePriceNew = (itemdata.Price * needCountCount).toFixed(2)
  //商品实付
  itemdata.salePriceNew = (itemdata.SalePrice * needCountCount).toFixed(2)

  //显示数量
  itemdata.Quantity = needCountCount

  //计算总优惠价格
  itemdata.detailTotalDiscountPrice = itemdata.priceNew - itemdata.salePriceNew
  //实付积分
  itemdata.SubTotalPoints2 = itemdata.BackPoints //(itemdata.Points * needCountCount).toFixed(2);
  //实付金额
  // itemdata.SubTotalPrice2 = itemdata.BackPrice;

  //计算总优惠
  let allpromotionPrice = 0
  let allpromotionPoints = 0 // util.isNullOrEmpty(itemdata.DiscountPoints)?
  if (itemdata.promotionItems && itemdata.promotionItems.length > 0) {
    for (const j in itemdata.promotionItems) {
      const pomotiondata = itemdata.promotionItems[j]
      if (pomotiondata.ReturnOrderId == refundOrderId.value) {
        pomotiondata.PromotionPrice = parseFloat(pomotiondata.PromotionPrice).toFixed(2)
        allpromotionPoints += pomotiondata.PromotionPoints
        allpromotionPrice += pomotiondata.PromotionPrice
      }
      pomotiondata.promotionItemDes = GetPriceDesc(pomotiondata.PromotionPrice, pomotiondata.PromotionPoints)
    }
    itemdata.allpromotionPoints = allpromotionPoints.toFixed(2)
    itemdata.allpromotionPrice = parseFloat(allpromotionPrice).toFixed(2)
  } else {
    itemdata.allpromotionPoints = itemdata.DiscountPoints * needCountCount
    itemdata.allpromotionPrice = parseFloat(itemdata.DiscountPrice * needCountCount).toFixed(2)
  }
  itemdata.allpromotionDes = GetPriceDesc(itemdata.allpromotionPrice, itemdata.allpromotionPoints)
  itemdata.salePriceNew = (itemdata.onsalePriceNew - itemdata.allpromotionPrice).toFixed(2)
  // 商品应付
  itemdata.priceNew = parseFloat((itemdata.OrlSalePrice == null || itemdata.OrlSalePrice == 0 ? itemdata.SalePrice : itemdata.OrlSalePrice) * itemdata.BackQuantity).toFixed(2) //(parseFloat(itemdata.allpromotionPrice) + parseFloat(itemdata.SubTotalPrice2)).toFixed(2);
  itemdata.pointsNew = parseFloat((itemdata.OrlSalePoint == null || itemdata.OrlSalePrice == 0 ? itemdata.Points : itemdata.OrlSalePoint) * itemdata.BackQuantity) //(parseFloat(itemdata.allpromotionPoints) + parseFloat(itemdata.SubTotalPoints2)).toFixed(2);
  itemdata.newpriceDes = GetPriceDesc(itemdata.priceNew, itemdata.pointsNew)
  itemdata.totalPDes = GetPriceDesc(itemdata.priceNew - itemdata.allpromotionPrice, itemdata.pointsNew - itemdata.allpromotionPoints)
  //实际金额对应 SubTotalPrice2  积分 SubTotalPoints2
  var productid = itemdata.ProductID
  for (var m in result.PhotoUrls) {
    var imageitem = result.PhotoUrls[m]
    if (imageitem.RID == productid) {
      itemdata.image = formatImgUrl(imageitem.Url, 160, 160, 0, 100)
    }
  }
  showOrderDetail.push(itemdata)
  showOrderDetails.value = showOrderDetail
  const orderTotalPrice = parseFloat(refundOrder.ReturnAmount)
  const orderTotalPoints = parseFloat(refundOrder.ReturnBonus)
  totalObj.value = {
    count: 0,
    postFee: -1,
    total: GetPriceDesc(orderTotalPrice, orderTotalPoints),
  }
}

//处理提货状态
const handlePickUpDes = (orderDetailPickUps: any) => {
  let pickUpDes = ''
  let waimaiObj = {
    time: { name: '', value: '' },
    add: {
      name: '',
      value: '',
    },
  }
  const daysOfWeek = ['（周日）', '（周一）', '（周二）', '（周三）', '（周四）', '（周五）', '（周六）']
  orderDetailPickUps.forEach((item: any) => {
    if (item.PickUpStatus == 8 || item.PickUpStatus == 9 || item.PickUpStatus == 10) {
      pickUpDes = '部分提货'
    } else if (item.PickUpStatus == 2 || item.PickUpStatus == 3) {
      pickUpDes = '已超时'
    } else if (item.PickUpStatus == 1 || item.PickUpStatus == 7) {
      pickUpDes = '待提货'
    } else if (item.PickUpStatus == 4) {
      pickUpDes = '已提货'
    }
    if ([4, 5, 6, 7].includes(item.TimeType)) {
      //4,5及时送6.7到店
      waimaiObj = {
        time: {
          name: '用户期望时段',
          value: `${dayjs(item.PrePickUpDate).format('MM-DD')} ${daysOfWeek[dayjs(item.PrePickUpDate).day()]} ${item.PrePickUpStart}-${item.PrePickUpEnd}`,
        },
        add: {
          name: '提货地点',
          value: `${item.ProvinceName}${item.CityName}${item.DistrictName}${item.Address}`,
        },
      }
    } else if (item.TimeType == 8) {
      //堂食
      waimaiObj = {
        time: {
          name: '预计到店时间',
          value: `${dayjs(item.PrePickUpDate).format('MM-DD')} ${daysOfWeek[dayjs(item.PrePickUpDate).day()]} ${item.PrePickUpStart}-${item.PrePickUpEnd}`,
        },
        add: {
          name: '堂食地点',
          value: `${item.ProvinceName}${item.CityName}${item.DistrictName}${item.Address}`,
        },
      }
    }
  })
  return { pickUpDes, waimaiObj }
}
const handlebtmBtns = async () => {
  const btntext = btmBtnObj.value.name
  const datas = orderDetail.value.Order

  if (btntext === '查看售后') {
    const url = `${import.meta.env.VITE_m2Domain}/order/Aftersale_Service?orderid=${orderId.value}&returnOrderId=${refundOrderId.value}`
    openNewPage(url)
  } else if (btntext === '去受理' || btntext === '备货') {
    orderstatusHanlesRef.value.handleOrderAccept(datas)
  } else if (btntext === '确认提货') {
    orderstatusHanlesRef.value.handlePickupShow(datas)
  } else if (btntext === '去发货') {
    let deliveryType = 1
    if (datas.TransportFormType != 4) {
      //京东速配
      deliveryType = 2
    }
    handelDelivery(deliveryType === 1 ? 'online' : 'offline')
  } else if (btntext === '查看物流') {
    openNewPage(`${import.meta.env.VITE_m2Domain}#shopping/order/logistics?orderid=${orderId.value}`)
  } else if (btntext === '取消发货') {
    showConfirmDialog({
      title: '确定取消线上叫快递？',
      message: '若快递员已经线下揽件则可能取消失败',
    })
      .then(async () => {
        const res: any = await shoppingOnlineCancelDeliveryApi({ orderId: orderId.value })
        if (res.Code === 1) {
          showToast.success('取消成功')
          getOrderDetail()
        } else {
          showToast.fail(res?.Message || '取消失败，请重试')
        }
        // on confirm
      })
      .catch(() => {
        // on cancel
      })
  }
}
const handelDelivery = (type: string) => {
  const url = `${import.meta.env.VITE_local}/m/butler/shopping/order/delivery?deliveryType=${type === 'online' ? 1 : 2}&orderid=${orderId.value}`
  openNewPage(url)
}

const handleOrderMarks = async () => {
  const res: any = await shoppingOrderdetailCheckMarkApi({ returnOrderId: refundOrderId.value })
  if (res?.Code === 1 && res?.Data) {
    orderMarkObj.value = {
      show: true,
      text: res.Data?.DealMethod || '',
      time: res.Data?.DealTime || '',
    }
  } else {
    showToast.fail(res?.Message || '查看失败，请重试')
  }
}
const handleCallPhone = () => {
  const phoneNumber = orderDetail.value.Order.Mobile
  if (useUserStore().platform === '1' || useUserStore().platform === '2') {
    callPhone(phoneNumber, null)
  } else {
    window.location.href = 'tel:' + phoneNumber
  }
  // }
}
async function handleAddreCopy(type: any) {
  try {
    let copytext = `${orderDetail.value.Order.Receiver}${orderDetail.value.Order.ReceiverPhone}${orderDetail.value.Order.transportInfo}`
    // if (type === 'accept') {
    //   copytext = orderAcceptObj.value.copydata
    // }
    await toClipboard(copytext + '')
    showToast.success('复制成功')
  } catch {
    showToast.fail('复制失败')
  }
}
const GetPriceDesc = (price: any, points: any) => {
  price = parseFloat(price).toFixed(2)
  points = parseInt(points)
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
</script>
<style lang="scss" scoped>
.wrap {
  height: 100%;
  padding-bottom: 60px;

  &.wrappadding {
    padding-bottom: 0;
  }

  .sectit {
    height: 34px;
    line-height: 34px;
    font-size: 14px;
    margin: 0 12px;
  }

  .orderinfo_hd {
    background: #fff;
    padding: 12px;
    font-size: 14px;
    color: #999;
    margin: 0 12px;
    border-radius: 8px;

    .bar {
      line-height: 20px;
    }

    .detail_orange {
      color: #ff8500;
    }

    .detailmark {
      font-size: 12px;
      margin-left: 10px;
      color: #5aace2;
      white-space: nowrap;
    }
  }

  .pm-list {
    margin: 0 12px;
    padding-bottom: 64px;

    .pm-item {
      position: relative;
      background: #fff;
      border-radius: 8px;
      padding: 10px;

      &:not(:first-child) {
        margin-top: 10px;
      }

      .pmcon {
        border-bottom: 1px #f4f4f4 solid;
        border-radius: 8px 8px 0 0;

        .pm-con-inner {
          position: relative;
          display: flex;
          align-items: center;
          padding: 12px 0;
          background: #fff;

          .p-pic {
            margin-right: 13px;
            width: 80px;
            height: 80px;
            border-radius: 8px;
            overflow: hidden;

            .img {
              width: 80px;
              height: 80px;
            }
          }

          .p-info {
            flex: 1;
            min-width: 0;

            .title {
              line-height: 20px;
              max-height: 40px;
              text-overflow: ellipsis;
              display: -webkit-box;
              -webkit-line-clamp: 2;
              -webkit-box-orient: vertical;
              overflow: hidden;
              font-size: 16px;
            }

            .desc {
              margin-top: 10px;
              color: #666;
            }

            .pnum {
              color: #000;
              position: absolute;
              font-size: 18px;
              top: 50%;
              right: 10px;
              transform: translate(0, -50%);
            }
          }

          &:after {
            width: calc(100% - 20px);
            height: 1px;
            background: #f4f4f4;
            display: block;
            content: '';
            position: absolute;
            left: 10px;
            right: 10px;
            bottom: 0;
          }

          &:last-child:after {
            height: 0;
          }
        }

        .pm-infor {
          padding: 10px 0;
          font-size: 14px;
          color: #999;

          .bar {
            margin-bottom: 6px;
            display: flex;
            justify-content: space-between;
          }

          .barindent {
            text-indent: 14px;
          }
        }
      }

      .pm-total {
        color: #999;
        text-align: right;
        padding: 12px 0;
        font-size: 14px;
        line-height: 20px;
        display: flex;
        flex-direction: column;
        position: relative;

        &:before {
          content: '';
          position: absolute;
          left: 10px;
          right: 10px;
          top: 0;
          border-top: 1px #f4f4f4 solid;
        }
      }
    }
  }
}

.dinforbox {
  border-radius: 6px;
  background: #f8f8f8;
  padding: 10px 12px;
  margin-top: 12px;
  display: flex;
  align-items: center;
  justify-content: space-between;

  .name {
    font-size: 14px;
    color: #333;

    .fc_default {
      font-size: 12px;
      float: right;
    }
  }

  .addr {
    font-size: 12px;
    color: #999;
    margin-top: 4px;
    line-height: 16px;
  }

  .copybtn {
    margin-left: 10px;
    color: $theme-color;
    font-size: 14px;
  }
}
</style>
