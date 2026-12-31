<template>
  <div class="warp">
    <div class="list">
      <van-cell-group inset>
        <van-cell center v-for="item in detailData.OrderDetails" :key="item.ID">
          <template #title>
            <van-card style="background: #fff" :price="item.Price" :desc="`规格：${item.PropertyValueNames}`" :title="item.ProductName" :thumb="item.image">
              <template #price>
                <div class="sale-price">¥{{ item.Price }}</div>
              </template>
            </van-card>
          </template>
          <template #right-icon>
            <span>x {{ item.newBackQuantity }}</span>
          </template>
        </van-cell>
      </van-cell-group>
      <van-cell-group title="售后申请信息" inset>
        <van-field center :label="items.label" label-align="right" v-model="items.value" readonly :label-width="items.labelWidth || 70" v-for="items in detailData.info">
          <template #button>
            <van-button @click="handleInfoBtn('copy', items.Mobile)" v-if="items.showCopy" size="mini" type="primary" plain>复制</van-button>
            <van-button @click="handleInfoBtn('concat', items.ReceiverPhone)" v-if="items.showConcat" size="mini" type="primary" plain>联系下单人</van-button>
          </template>
        </van-field>
      </van-cell-group>
      <van-cell-group title="此订单历史退款驳回申请" inset>
        <van-steps direction="vertical" :active="0">
          <van-step v-for="(items, index) in detailData.stepArr" :key="index">
            <h3>{{ items.title }}</h3>
            <p>{{ items.sub }}</p>
            <p>{{ items.time }}</p>
          </van-step>
        </van-steps>
      </van-cell-group>
    </div>
    <van-action-bar v-if="detailData.showCancelBtn || detailData.showAggreenBtn">
      <template v-if="detailData.showCancelBtn">
        <van-action-bar-button @click="handleInfoBtn('reject', '')" color="#ee0a24" type="danger" text="驳回申请" />
        <van-action-bar-button @click="handleInfoBtn('pass', '')" color="#1989fa" type="primary" text="审核通过" />
      </template>
      <van-action-bar-button @click="handleInfoBtn('agreen', '')" v-if="detailData.showAggreenBtn" color="#1989fa" type="primary" text="同意退款" />
    </van-action-bar>
  </div>
</template>
<script lang="ts" setup>
import dayjs from 'dayjs'
import clipboard3 from 'vue-clipboard3'
const { toClipboard } = clipboard3()
import { showToast, showDialog } from '@nutui/nutui'
const use_Router = useRouter()
const route = useRoute()
const detailData = ref<any>({})
onMounted(() => {
  getData()
})
const getData = async () => {
  const res: any = await getShoppingOrderDetailApi({ mallID: useUserStore().mid, shopID: useUserStore().sid, orderID: route.query.orderId, source: 2 })
  if (res?.Code === 1 && res?.Data) {
    const result = res.Data
    detailData.value = res.Data
    let orderDetailId = 0
    result.ReturnOrders = result.ReturnOrders.filter((item: any) => item.ID === Number(route.query.returnOrderId))
    orderDetailId = result.ReturnOrders[0].ReturnOrderDetailID
    const refundOrder = result.ReturnOrders[0]
    result.OrderDetails = result.OrderDetails.filter((item: any) => item.ID === orderDetailId && orderDetailId != 0).map((itemdata: any) => {
      itemdata.newBackQuantity = itemdata.BackQuantity
      if (result.ReturnOrders[0].ReturnOrderStatus == 8) {
        itemdata.newBackQuantity = itemdata.Quantity
      }
      // 商品原价
      itemdata.oringalPriceNew = (itemdata.MarketPrice * itemdata.newBackQuantity).toFixed(2)
      // 商品应付
      itemdata.priceNew = (itemdata.Price * itemdata.newBackQuantity).toFixed(2)
      //商品实付
      itemdata.salePriceNew = (itemdata.SalePrice * itemdata.newBackQuantity).toFixed(2)

      //显示数量
      itemdata.Quantity = itemdata.newBackQuantity

      //计算总优惠价格
      itemdata.detailTotalDiscountPrice = itemdata.priceNew - itemdata.salePriceNew
      //使用积分
      itemdata.SubTotalPoints2 = (itemdata.Points * itemdata.newBackQuantity).toFixed(2)
      //商品实付
      itemdata.SubTotalPrice2 = itemdata.salePriceNew
      const imgurl = result.PhotoUrls.find(itemimg => itemimg.RID == itemdata.ProductID)?.Url
      itemdata.image = formatImgUrl(imgurl, 160, 160, 0, 100)
      //计算总优惠
      let allpromotionPrice: any = 0
      let allpromotionPoints: any = 0
      if (result.ReturnPromotionItems?.length) {
        result.ReturnPromotionItems.forEach((proitem: any) => {
          if (proitem.ReturnOrderId == route.query.returnOrderId) {
            proitem.PromotionPrice = parseFloat(proitem.PromotionPrice).toFixed(2)
            allpromotionPoints += proitem.PromotionPoints
            allpromotionPrice += proitem.PromotionPrice
            proitem.promotionDes = GetPriceDesc(proitem.PromotionPrice, proitem.PromotionPoints)
          }
        })
        itemdata.allpromotionPoints = parseFloat(allpromotionPoints).toFixed(2)
        itemdata.allpromotionPrice = parseFloat(allpromotionPrice).toFixed(2)

        itemdata.allpromotionPoints = parseFloat(allpromotionPoints).toFixed(2)
        itemdata.allpromotionPrice = parseFloat(allpromotionPrice).toFixed(2)
      } else {
        itemdata.allpromotionPoints = parseFloat(itemdata.DiscountPoints * itemdata.newBackQuantity).toFixed(2)
        itemdata.allpromotionPrice = parseFloat(itemdata.DiscountPrice * itemdata.newBackQuantity).toFixed(2)
      }

      var orderTotalPrice = parseFloat(refundOrder.ReturnAmount).toFixed(2)
      var orderTotalPoints = refundOrder.ReturnBonus
      itemdata.salePriceNew = GetPriceDesc(orderTotalPrice, orderTotalPoints)

      itemdata.allpromotionDes = GetPriceDesc(itemdata.allpromotionPrice, itemdata.allpromotionPoints)
      return { ...itemdata }
    })
    const detailInfo = [
      { label: '订单编号：', value: result.Order.OrderNo, showCopy: true, showConcat: false },
      { label: '退款原因：', value: result.ReturnOrders[0].ReturnReason, showCopy: false, showConcat: false },
      { label: '退款说明：', value: result.ReturnOrders[0].ReturnNote || '无', showCopy: false, showConcat: false },
      { label: '申请时间：', value: result.ReturnOrders[0].CreateTime, showCopy: false, showConcat: false },
      { label: '下单人：', value: `${result.Order.UserName} ${result.Order.Mobile}`, showCopy: false, showConcat: true },
      { label: '收货人：', value: `${result.Order.Receiver} ${result.Order.ReceiverPhone}`, showCopy: false, showConcat: true },
    ]
    if (result.ReturnOrders?.length) {
      detailInfo.splice(
        1,
        0,
        { label: '退款金额：', value: result.OrderDetails[0].salePriceNew, showCopy: false, showConcat: false },
        { label: '待退优惠：', value: result.OrderDetails[0].allpromotionDes, showCopy: false, showConcat: false }
      )
      result.ReturnPromotionItems.forEach((item: any) => {
        if (item.ReturnOrderId === Number(route.query.returnOrderId)) {
          detailInfo.splice(3, 0, { label: `${item.PromotionName}：`, value: item.promotionDes, showCopy: false, showConcat: false, labelWidth: 90 })
        }
      })
    }
    result.info = detailInfo
    const stepArr = [
      {
        title: `买家（${result.Order.UserName})：发起退款申请`,
        sub: `退款原因：(${result.ReturnOrders[0].ReturnReason || ''})`,
        time: `申请时间：${dayjs(result.Order.CreateTime).format('YYYY-MM-DD HH:mm:ss')})`,
      },
    ]
    const retrunStatus = result.ReturnOrders[0].ReturnOrderStatus
    if (retrunStatus == 2) {
      stepArr.splice(0, 0, {
        title: `卖家（${result.ReturnOrders[0].Updator})：驳回退款申请`,
        sub: `驳回原因：(${result.ReturnOrders[0].RejectReason || ''})`,
        time: `审核时间：${dayjs(result.ReturnOrders[0].UpdateTime).format('YYYY-MM-DD HH:mm:ss')}`,
      })
    } else if (retrunStatus == 8) {
      stepArr.splice(0, 0, {
        title: '买家（' + result.ReturnOrders[0].Updator + '）取消了退款申请',
        sub: '',
        time: `取消时间：${dayjs(result.ReturnOrders[0].UpdateTime).format('YYYY-MM-DD HH:mm:ss')}`,
      })
    } else if ([3, 4, 5, 6, 7].includes(retrunStatus)) {
      stepArr.splice(0, 0, {
        title: `卖家同意了退款申请`,
        sub: '',
        time: `审批时间${dayjs(result.ReturnOrders[0].UpdateTime).format('YYYY-MM-DD HH:mm:ss')}`,
      })
    }
    result.showCancelBtn = result.ReturnOrders[0].ReturnOrderStatus == 1 //展示驳回以及通过
    result.showAggreenBtn = [6, 8].includes(result.ReturnOrders[0].ReturnOrderStatus) //只展示同意退款
    result.stepArr = stepArr //stepArr.reverse()
    detailData.value = result

    // const orders = res.Data.Orde
    // const address = `${orders.Province}${orders.City}${orders.District}${orders.ReceiveAddress}`
    // addressObj.value.gets = {
    //   receiver: orders.Receiver,
    //   receiverPhone: orders.ReceiverPhone,
    //   address,
    //   copydata: `${orders.Receiver}${orders.ReceiverPhone}${address}`,
    // }
  }
}
const handleInfoBtn = async (type: string, copytext: string) => {
  if (type === 'copy') {
    try {
      await toClipboard(copytext + '')
      showToast.success('复制成功')
    } catch {
      showToast.fail('复制失败')
    }
  } else if (type === 'concat') {
    if (useUserStore().platform === '1' || useUserStore().platform === '2') {
      callPhone(copytext, null)
    } else {
      window.location.href = 'tel:' + copytext
    }
  } else if (type === 'reject') {
    //驳回申请
    //查看售后
    const url = `${config.local}/m/butler/shopping/order/aftersale/processResult?orderId=${route.query.orderId}&returnOrderId=${route.query.returnOrderId}`
    openNewPage(url)
  } else if (type === 'pass') {
    //审核通过
    if (detailData.value?.PromotionItems.some((item: any) => item.PromotionType == 200)) {
      showDialog({
        title: '确认要审核通过吗？',
        content: '友情提示：退款后会同步撤销核销优惠券，券撤销核销后依然会触发发券业务（如团购）的过期自动退，请知悉。',
        onOk: () => {
          approveFun()
        },
      })
    } else {
      approveFun()
    }
  } else if (type === 'agreen') {
    //同意退款
    showDialog({
      title: '确认退款',
      content: '',
      onOk: () => {
        handleRefund()
      },
    })
  }
}
const handleRefund = async () => {
  const res: any = await shoppingApplyRefundAgreeApi({ ReturnOrderId: route.query.returnOrderId, mallID: useUserStore().mid })
  if (res?.Code == 1) {
    getData()
  } else {
    showToast.fail(res?.Message || '操作失败')
  }
}
const approveFun = async () => {
  const res: any = await shoppingReturnOrderApproveAPI({ id: route.query.returnOrderId })
  if (res?.Code == 1) {
    showDialog({
      title: '审核通过',
      content: '',
      onOk: () => {
        //跳转推单列表
        const url = `${config.local}/m/butler/shopping/order/orderManager`
        openNewPage(url)
      },
    })
  } else {
    showToast.fail(res?.Message || '审核失败')
  }
}
const GetPriceDesc = (price: any, point: any) => {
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
  if (priceDesc == '') {
    priceDesc = '0.00元'
  }
  return priceDesc
}
</script>
<style lang="scss" scoped>
.warp {
  height: 100%;
  .list {
    padding: 12px 0 74px 0;
    .sale-price {
      color: #e6a23b;
      font-size: 16px;
    }
  }
}
.van-card {
  padding-left: 0;
}
</style>
