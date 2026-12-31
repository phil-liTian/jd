<template>
  <div class="pm-item">
    <div class="pm-title">
      <div class="p-no">
        <div class="p-logo" v-if="itemdata.Order.isHaveShopLogo">
          <van-image radius="4" :src="itemdata.Order.shopLogo"></van-image>
        </div>
        <div style="width: 100%">
          <div class="p-no-text shopname" v-if="itemdata.Order.isMallOrder">{{ itemdata.Order.shopName }}</div>
          <div class="p-no-text">
            <span>订单号：{{ itemdata.Order.OrderNo }}</span>
            <!-- 订单数据 -->
            <template v-if="itemdata.showOrdetType === 'order' && itemdata.Order.orderStatusDesc != ''">
              <span :class="['p-no-ri', itemdata.Order.orderStatusClass]">{{ itemdata.Order.orderStatusDesc }}</span>
            </template>
            <!-- 退单数据 -->
            <template v-if="itemdata.showOrdetType === 'aftersale' && itemdata.Order.orderStatusDesc?.name != ''">
              <span :class="['p-no-ri', itemdata.Order.orderStatusDesc?.color]" @click="handleReason(itemdata.Order.orderStatusDesc)"
                >{{ itemdata.Order.orderStatusDesc?.name }}
                <i v-if="itemdata.Order.orderStatusDesc?.showIcon" class="icon refund_fail_icon icon-warning"></i>
              </span>
            </template>
          </div>
          <div class="p-no-text" v-if="!itemdata.Order.isMallOrder && itemdata.Order.orderTimes">{{ itemdata.Order.orderTimes }}</div>
        </div>
      </div>
    </div>
    <div :class="['pmcon', { pmconmaxheight: !isShowMore }]" data-id="{{itemdata.Order.ID}}" @click="handleGopage('detail', itemdata)">
      <template v-for="detailItems in itemdata.OrderDetails" :key="detailItems.ID">
        <div class="pm-con-inner" v-if="(itemdata.showOrdetType === 'order' && detailItems.Quantity - detailItems.BackQuantity > 0) || itemdata.showOrdetType === 'aftersale'">
          <div class="p-pic">
            <div class="tips" v-if="detailItems.DAID > 0 && !!detailItems.DistributionNo && itemdata.showOrdetType === 'order'">
              <div class="tipstext">分销</div>
            </div>
            <nut-image class="img" :src="detailItems.image" alt=""></nut-image>
          </div>
          <div class="p-info">
            <div class="title">{{ detailItems.ProductName }}</div>
            <div class="desc">
              <span>{{ detailItems.PropertyValueNames }}</span>
            </div>
            <div class="pnum" v-if="itemdata.Order.orderdetailCount > 0">
              ×<span>{{ itemdata.Order.orderdetailCount }}</span>
            </div>
          </div>
        </div>
      </template>
    </div>
    <div class="getmorelist" v-if="itemdata.Order.showcount >= 3 && !isShowMore" @click="isShowMore = true">查看更多<i class="arrow-up"></i></div>
    <div class="pm-total" :style="itemdata.Order.invoceDataClass">
      <div class="invoiceget" @click="handleOrderBtns('invoice', itemdata)" v-if="itemdata.Order.invoceData"><i class="icon icon-gantanhao_icon"></i>用户索要发票</div>
      <template v-if="itemdata.Order.detailTotalDiscountDes != '0.00元'"> 合计优惠：{{ itemdata.Order.detailTotalDiscountDes }}<br /> </template>
      <template v-if="itemdata.showOrdetType === 'order'"> 共计{{ itemdata.Order.orderdetailCount }}件 实付金额：{{ itemdata.Order.orderTotalDes }} </template>
      <template v-else>共计{{ itemdata.Order.orderdetailCount }}件 实付金额：{{ itemdata.ReturnOrder.payNewDes }} </template>
    </div>
    <div class="pm-handle-row" v-if="itemdata.showOrdetType === 'order'">
      <!--客户预约提货-->
      <div class="pm-handle-col" v-if="itemdata.ShowPrePickUpBtn && !itemdata.Order.isMallOrder" @click="handleOrderBtns('prepickup', itemdata)">客户预约提货</div>
      <template v-if="itemdata.Order.orderStatusGoStr != ''">
        <div class="pm-handle-col" @click="handleOrderBtns(itemdata.Order.orderStatusGoStr, itemdata)"><i :class="['icon', itemdata.Order.orderdealClass]"></i>{{ itemdata.Order.orderStatusGoStr }}</div>
      </template>
    </div>
    <!-- 商户退单 -->
    <div class="pm-handle-row" v-else-if="!itemdata.isMallOrder">
      <div class="pm-handle-col" v-if="itemdata.ReturnOrder.ReturnOrderStatus == 1" @click="handleReturnBtns('review', itemdata)"><i class="icon icon-audit"></i>去审核</div>
      <div class="pm-handle-col" v-if="itemdata.ReturnOrder.ReturnOrderStatus == 6" @click="handleReturnBtns('refund', itemdata)"><i class="icon icon-refund"></i>同意退款</div>
      <template v-if="itemdata.ReturnOrder.ReturnOrderStatus == 5 && !itemdata.isMallOrder">
        <div class="pm-handle-col" @click="handleReturnBtns('retry', itemdata)"><i class="icon icon-refund"></i>重试</div>
        <div class="pm-handle-col" @click="handleReturnBtns('remark', itemdata)"><i class="icon icon-audit"></i>标记</div>
      </template>
      <div class="pm-handle-col" v-if="[3, 4, 6, 7, 8].includes(itemdata.ReturnOrder.ReturnOrderStatus)" @click="handleReturnBtns('aftersale', itemdata)"><i class="icon icon-refund"></i>查看售后</div>
    </div>
    <!-- 商场退单 -->
    <div class="pm-handle-row" v-else>
      <div class="pm-handle-col" v-if="itemdata.ReturnOrder.ReturnOrderStatus == 1" @click="handleReturnBtns('review', itemdata)"><i class="icon icon-audit"></i>去审核</div>
      <div class="pm-handle-col" v-if="itemdata.ReturnOrder.ReturnOrderStatus == 6" @click="handleReturnBtns('refund', itemdata)"><i class="icon icon-refund"></i>同意退款</div>
      <template v-if="itemdata.ReturnOrder.ReturnOrderStatus == 5 && !itemdata.isMallOrder">
        <div class="pm-handle-col" @click="handleReturnBtns('retry', itemdata)"><i class="icon icon-refund"></i>重试</div>
        <div class="pm-handle-col" @click="handleReturnBtns('remark', itemdata)"><i class="icon icon-audit"></i>标记</div>
      </template>
    </div>
  </div>
  <!-- 退款标记 -->
  <nut-popup title="线下处理退款" round v-model:visible="remarkObj.show" style="width: 360px; padding: 10px">
    <nut-cell title="处理方式:" desc-text-align="left">
      <template #link>
        <nut-textarea
          v-model="remarkObj.content"
          :max-length="100"
          limit-show
          rows="8"
          style="border: 1px solid #444"
          placeholder="请输入该笔退款单线下处理方式：退款渠道（微信，支付宝，银行等），买家账号，退款账号等信息，以便于后期对账，限100个字"
          type="text"
        />
      </template>
    </nut-cell>
    <nut-cell desc-text-align="left" title="处理时间:" :desc="remarkObj.showDesc ? remarkObj.time : '请选择处理时间'" @click="remarkObj.timeShow = true"></nut-cell>
    <p style="color: 14px; color: #999; margin-top: 4px">需尽量与线下打款时间保持一致，以便后续对账</p>
    <div class="btn_fix">
      <nut-button class="btns" type="primary" @click="handleReturnBtns('remarkpop', remarkObj.itemdata)">线下退款完成</nut-button>
      <nut-button class="btns" type="default" @click="remarkObj.show = false">关闭</nut-button>
    </div>
  </nut-popup>
  <nut-popup v-model:visible="remarkObj.timeShow" position="bottom">
    <nut-date-picker
      v-model="remarkObj.time"
      type="datetime"
      @formate="formatter"
      :min-date="remarkObj.min"
      :max-date="remarkObj.max"
      :three-dimensional="false"
      @confirm="timePickerConfirm"
      @cancel="remarkObj.timeShow = false"
    ></nut-date-picker>
  </nut-popup>
  <!-- 发票信息 -->
  <nut-popup v-model:visible="invoiceObj.show" round>
    <div class="invoicepop">
      <div class="tit">发票信息详情</div>
      <div class="subtit">可根据自身情况为用户邮寄发票或纸质发票</div>
      <nut-cell title="发票抬头" :sub-title="invoiceObj.Title">
        <template #link>
          <nut-button type="info" plain @click="handleCapyData(invoiceObj.Title)">复制</nut-button>
        </template>
      </nut-cell>
      <nut-cell title="税号" :sub-title="invoiceObj.TaxNO">
        <template #link>
          <nut-button type="info" plain @click="handleCapyData(invoiceObj.TaxNO)">复制</nut-button>
        </template></nut-cell
      >
      <nut-cell title="Email" :sub-title="invoiceObj.Email">
        <template #link>
          <nut-button type="info" plain @click="handleCapyData(invoiceObj.Email)">复制</nut-button>
        </template></nut-cell
      >
      <nut-cell title="邮寄地址" :sub-title="invoiceObj.Address">
        <template #link>
          <nut-button type="info" plain @click="handleCapyData(invoiceObj.Address)">复制</nut-button>
        </template></nut-cell
      >
      <div class="btn_fix">
        <nut-button class="btns_long" type="default" @click="invoiceObj.show = false">关闭</nut-button>
      </div>
    </div>
  </nut-popup>
  <!-- 预约提货商品 -->
  <nut-popup round :noCancelBtn="true" v-model:visible="pickUpObj.show" position="bottom">
    <div class="invoicepop prepickupop">
      <div class="tit">预约提货商品信息</div>
      <div class="prepick_item">
        <div class="pm-item" v-for="item in pickUpObj.data" :key="item.ID">
          <div class="pmcon">
            <div class="pm-con-inner">
              <div class="p-pic">
                <nut-image class="img" :src="item.Photo" alt=""></nut-image>
              </div>
              <div class="p-info">
                <div class="title">{{ item.ProductName }}</div>
                <div class="desc">
                  <span>{{ item.PropertyValueNames }}</span>
                </div>
                <div class="pnum">
                  ×<span>{{ item.Quantity }}</span>
                </div>
              </div>
            </div>
            <van-field :label="item.PrePickUpDateNameDesc" :label-width="100" :model-value="item.PrePickUpDateDesc"></van-field>
            <van-field :label="item.PrePickUpAddressNameDesc" :label-width="100" rows="2" maxlength="50" type="textarea" autosize v-model="item.PrePickUpAddress"></van-field>
          </div>
        </div>
      </div>
      <div class="btn_fix pre_btn">
        <nut-button class="btns_long" type="primary" @click="pickUpObj.show = false">知道了</nut-button>
      </div>
    </div>
  </nut-popup>
  <!-- 底部按钮功能 订单受理/确认提货 -->
  <orderStatusHandles ref="orderstatusHanlesRef" @refreshdetails="emit('repullRefresh')"> </orderStatusHandles>
</template>
<script lang="ts" setup>
import orderStatusHandles from './orderStatusHandles.vue'
import clipboard3 from 'vue-clipboard3'
const { toClipboard } = clipboard3()
import dayjs from 'dayjs'
import { showToast, showDialog } from '@nutui/nutui'
import { formatImgUrl } from '@/utils/img'
const use_Router = useRouter()
const isShowMore = ref(false)
const emit = defineEmits(['repullRefresh'])
const orderstatusHanlesRef = ref()
const props = defineProps({
  itemdata: {
    type: Object,
    default() {},
  },
})
const remarkObj = ref<any>({
  show: false,
  content: '',
  showDesc: false,
  time: dayjs().add(1, 'minute').format('YYYY-MM-DD HH:mm'),
  timeShow: false,
  min: dayjs().add(1, 'minute').toDate(),
  max: dayjs().add(10, 'year').toDate(),
  itemdata: {},
})
const invoiceObj = ref<any>({
  show: false,
  Title: '',
  TaxNO: '',
  Email: '',
  Address: '',
})
const pickUpObj = ref<any>({
  show: false,
})
async function handleCapyData(copytext: any) {
  try {
    await toClipboard(copytext + '')
    showToast.success('复制成功')
  } catch {
    showToast.fail('复制失败')
  }
}
const timePickerConfirm = ({ selectedValue }) => {
  const dateString = `${selectedValue[0]}-${selectedValue[1]}-${selectedValue[2]} ${selectedValue[3]}:${selectedValue[4]}`
  remarkObj.value.time = dateString
  remarkObj.value.timeShow = false
  remarkObj.value.showDesc = true
}
const handleReason = (descItem: any) => {
  if (descItem.showIcon) {
    showToast.fail(descItem.info)
  }
}
const handleOrderBtns = async (type: string, params: any) => {
  if (type === 'invoice') {
    invoiceObj.value = {
      show: true,
      ...params.Order.invoceData,
    }
  } else if (type === 'prepickup') {
    getpickupData(params.Order.ID)
  } else if (type === '订单受理' || type === '备货' || type === '去受理') {
    orderstatusHanlesRef.value?.handleOrderAccept(params.Order)
  } else if (type === '确认提货') {
    orderstatusHanlesRef.value?.handlePickupShow()
  } else if (type === '取消发货') {
    showDialog({
      title: '确定取消线上叫快递？',
      content: '若快递员已经线下揽件则可能取消失败',
      onCancel: () => {},
      onOk: async () => {
        const res: any = await shoppingOnlineCancelDeliveryApi({ orderId: params.Order.ID })
        if (res.Code === 1) {
          showToast.success('取消成功')
          emit('repullRefresh')
        } else {
          showToast.fail(res?.Message || '取消失败，请重试')
        }
      },
    })
  } else if (type === '去发货') {
    let deliveryType = 1
    if (params.Order.TransportFormType != 4) {
      //京东速配
      deliveryType = 2
    }
    handelDelivery(deliveryType === 1 ? 'online' : 'offline')
  } else if (type === '查看物流') {
    const url = `${config.local}/m/butler/shopping/order/logistics?orderid=${params.Order.ID}`
    openNewPage(url)
  }
}
const handelDelivery = (type: string) => {
  const url = `${config.local}/m/butler/shopping/order/delivery?deliveryType=${type === 'online' ? 1 : 2}&orderid=${props.itemdata.Order.ID}`
  openNewPage(url)
}
//获取提货信息
const getpickupData = async (id: any) => {
  const res: any = await getShoppingOrderPickupDetailApi({ mallId: useUserStore().mid, OrderId: id })
  if (res?.Code === 1 && res?.Data?.length) {
    let result = res.Data
    result.forEach((item: any) => {
      item.Photo = formatImgUrl(item.Photo, 160, 160, 0, 100)
      item.PrePickUpDateDesc = `${item.PrePickUpDate} ${item.PrePickUpPeriod}`
      if (item.TransportFormType == 10) {
        item.PrePickUpDateNameDesc = `就餐时间：`
        item.PrePickUpAddressNameDesc = `就餐地点：`
      } else {
        item.PrePickUpDateNameDesc = `预约提货时间：`
        item.PrePickUpAddressNameDesc = `预约提货地点:`
      }
    })
    // result.splice(2, 0, result[0],result[0],result[0])
    pickUpObj.value.data = result
    pickUpObj.value.show = true
  } else {
    showToast.fail(res?.Message || '获取失败，稍后重试。')
  }
}
//处理退单按钮功能
const handleReturnBtns = async (type: string, params: any) => {
  if (type === 'review') {
    //去审核
    const url = `${config.local}/m/butler/shopping/order/aftersale/service?orderId=${params.Order.ID}&returnOrderId=${params.ReturnOrder.ID}`
    openNewPage(url)
  } else if (type === 'refund') {
    //同意退款
    showDialog({
      title: '确认退款',
      content: '',
      onCancel: () => {},
      onOk: async () => {
        const res: any = await shoppingApplyRefundAgreeApi({ ReturnOrderId: params.ReturnOrder.ID, mallID: useUserStore().mid })
        if (res?.Code === 1) {
          showToast.success('退款成功')
          emit('repullRefresh')
        } else {
          showToast.fail(res?.Message || '退款失败')
        }
      },
    })
  } else if (type === 'retry') {
    //退款重试
    showDialog({
      content: '确定重新尝试为用户发起退款操作么？',
      title: '',
      onCancel: () => {},
      onOk: async () => {
        const res: any = await shoppingApplyRefundRetryApi({ ReturnOrderId: params.ReturnOrder.ID, mallID: useUserStore().mid })
        if (res?.Code === 1) {
          showToast.success('重试成功')
          emit('repullRefresh')
        } else {
          showToast.fail(res?.Message || '重试失败')
        }
      },
    })
  } else if (type === 'remark') {
    //订单标记
    remarkObj.value.show = true
    remarkObj.value.itemdata = params
  } else if (type === 'remarkpop') {
    if (isNullOrEmpty(remarkObj.value.content)) {
      showToast.fail('请填写处理方式')
      return
    }
    if (isNullOrEmpty(remarkObj.value.time)) {
      showToast.fail('请选择处理时间')
      return
    }
    const res: any = await shoppingAftersaleOrdersRemarkApi({ ReturnOrderId: params.ReturnOrder.ID, mallID: useUserStore().mid, DealMethod: remarkObj.value.content, DealTime: remarkObj.value.time })
    if (res?.Code === 1) {
      showToast.success('标记成功')
      emit('repullRefresh')
    } else {
      showToast.fail(res?.Message || '标记失败')
    }
  } else if (type === 'aftersale') {
    //查看售后
    const url = `${config.local}/m/butler/shopping/order/aftersale/service?orderid=${params.Order.ID}&returnOrderId=${params.ReturnOrder.ID}`
    openNewPage(url)
  }
}
//跳转详情页
const handleGopage = (type: string, params: any) => {
  if (type === 'detail') {
    const returnOrderId = params.showOrdetType === 'order' ? '' : params.ReturnOrder.ID
    const url = `${config.local}/m/butler/shopping/order/detail?orderid=${params.Order.ID}&refundOrderId=${returnOrderId}`
    openNewPage(url)
  }
}
//日期格式化
const formatter = (type: any, option: any) => {
  switch (type) {
    case 'year':
      option.text += '年'
      break
    case 'month':
      option.text += '月'
      break
    case 'day':
      option.text += '日'
      break
    case 'hour':
      option.text += '时'
      break
    case 'minute':
      option.text += '分'
      break
    default:
      option.text += ''
  }
  return option
}
</script>
<style lang="scss" scoped>
.pm-list {
  width: 320px !important;
}

.pm-item {
  position: relative;
  background: #fff;
  border-radius: 6px;

  &:not(:first-child) {
    margin-top: 10px;
  }

  .pm-title {
    position: relative;
    display: flex;
    align-items: center;
    padding: 13px 10px;
    font-size: 12px;

    &::after {
      content: '';
      position: absolute;
      left: 10px;
      right: 10px;
      bottom: 0;
      border-top: 1px solid #f4f4f4;
    }

    .p-no {
      flex: 1;
      color: #999;
      display: flex;
      align-items: center;

      .p-logo {
        width: 40px;
        height: 40px;
        border: 1px solid rgba(#979797, 0.11);
        border-radius: 4px;
        margin-right: 6px;
      }

      .p-no-text {
        display: flex;
        justify-content: space-between;
        align-items: center;

        &.shopname {
          color: #333;
          @include ellipsis(1);
        }

        .p-no-ri {
          color: #ff8500;
          display: flex;
        }

        .f_color_green {
          color: #67c239;
        }

        .f_color_red {
          color: #f56c6c;
        }

        .f_color_org {
          color: #e6a23b;
        }

        .icon {
          font-size: 12px;
        }

        .refund_fail_icon {
          color: #666;
          font-size: 14px;
          margin-left: 5px;
        }
      }
    }

    .p-stu {
      &.p-stu-0 {
        color: #e6a23b;
      }

      &.p-stu-1 {
        color: #67c239;
      }

      &.p-stu-2 {
        color: #999999;
      }
    }
  }

  .pmcon {
    border-bottom: 1px #f4f4f4 solid;
  }

  .pmconmaxheight {
    max-height: 206px;
    overflow: hidden;
  }

  .pm-con-inner {
    display: flex;
    padding: 12px 10px;
    background: #fff;
    position: relative;
    align-items: center;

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

    .p-pic {
      margin-right: 13px;
      width: 80px;
      height: 80px;
      border-radius: 8px;
      overflow: hidden;

      .tips {
        width: 28px;
        height: 17px;
        position: absolute;
        background: #f56c6c;
        border-radius: 16rpx 4rpx 16rpx 4rpx;
        line-height: 10px;
        font-size: 10px;
        color: #fff;

        .tipstext {
          padding: 4px;
        }
      }

      .img {
        width: 80px;
        height: 80px;
        border-radius: 8px;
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
        width: 80%;
      }

      .p-stu-0 {
        color: #e6a23b;
      }

      .desc {
        margin-top: 10px;
        font-size: 14px;
        color: #999;
      }

      .amount {
        position: absolute;
        padding-top: 120px;
      }
    }

    .title {
      width: 80%;
      font-size: 18px;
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

  .getmorelist {
    text-align: center;
    color: #999;
    font-size: 12px;
    padding: 8px 0 10px;

    .arrow-up {
      width: 6px;
      height: 6px;
      border: 1px #999 solid;
      border-width: 0 1px 1px 0;
      display: inline-block;
      transform: rotate(45deg);
      margin-left: 4px;
      margin-top: -3px;
      vertical-align: middle;
    }
  }

  .pm-total {
    color: #666;
    text-align: right;
    padding: 12px 10px;
    font-size: 12px;
    line-height: 16px;
    height: 57px;
    display: flex;
    justify-content: flex-end;
    align-items: center;
    position: relative;

    &:before {
      content: '';
      position: absolute;
      left: 10px;
      right: 10px;
      top: 0;
      border-top: 1px #f4f4f4 solid;
    }

    .invoiceget {
      font-size: 12px;
      color: #f4a700;
      letter-spacing: 0;
      text-align: right;
      display: flex;
      align-items: center;

      .icon {
        font-size: 12px;
        margin-right: 10px;
      }
    }
  }

  .pm-handle-row {
    display: flex;
    position: relative;
    color: #5aace2;
    font-size: 14px;

    &::before {
      content: '';
      position: absolute;
      left: 10px;
      right: 10px;
      top: 0;
      border-top: 1px solid #f4f4f4;
    }

    .pm-handle-col {
      position: relative;
      flex: 1;
      height: 52px;
      line-height: 52px;
      text-align: center;
      cursor: pointer;

      &:not(:first-child)::before {
        content: '';
        position: absolute;
        top: 50%;
        left: 0;
        width: 1px;
        height: 30px;
        background: #f4f4f4;
        transform: translateY(-50%);
      }

      .icon {
        margin-right: 4px;
      }

      .icon-zitihexiao {
        font-size: 14px;
        vertical-align: top;
        margin-top: 1px;
        display: inline-block;
      }
    }
  }
}

.btn_fix {
  display: flex;
  align-items: center;
  justify-content: center;
  margin-bottom: 12px;

  .btns {
    width: 160px;

    &_long {
      width: 320px;
      margin-top: 12px;
    }

    &:first-child {
      margin-right: 10px;
    }
  }
}

.invoicepop {
  width: 340px;
  padding: 24px;

  .tit {
    text-align: center;
    font-size: 16px;
    margin-bottom: 6px;
  }

  .subtit {
    font-size: 12px;
    text-align: center;
  }
}

.prepickupop {
  .prepick_item {
    height: 420px;
    padding-bottom: 32px;
    overflow-y: scroll;
  }

  .pre_btn {
    position: fixed;
    bottom: 0;
    left: 32px;
  }
}
</style>
