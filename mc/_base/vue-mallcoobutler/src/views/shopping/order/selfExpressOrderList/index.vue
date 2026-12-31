<template>
  <div class="warp">
    <van-tabs v-model:active="pages.activeTabs">
      <van-tab v-for="item in tabs" :title="item.name" :name="item.id" :key="item.id"> </van-tab>
    </van-tabs>
    <McPullrefresh :showFinishText="list?.length > 0" :on-refresh="refreshData" :on-load-more="loadMoreData" v-if="list?.length">
      <div class="list" v-for="(items, index) in list" :key="index">
        <template v-if="pages.activeTabs === 'UnPickUpList'">
          <van-checkbox-group v-model="selectedAddresses[index]" @change="handleAddressChange(index)">
            <van-checkbox v-if="!!items.PickUpAddress && pages.activeTabs === 'UnPickUpList'" :name="items.addressID" class="checktit">自提点：{{ items.PickUpAddress }}</van-checkbox>
            <van-checkbox-group v-model="selectedProducts[index]" @change="handleProductChange(index)">
              <van-cell-group>
                <van-cell center v-for="(item, indexs) in items.orderDetailList" clickable :key="item.ID">
                  <template #title>
                    <div class="dis_flex">
                      <van-checkbox :name="item.ID" />
                      <van-card :price="item.priceStr" :desc="`规格：${item.PropertyValueNames}`" :title="item.ProductName" :thumb="item.Photo">
                        <template #price>
                          <div class="sale-price">{{ item.priceStr }}</div>
                        </template>
                      </van-card>
                    </div>
                  </template>
                  <template #label>
                    <div class="dis_flex">
                      <div class="counttime counttime1 dis_flex" v-if="item.timeDes === ''">
                        {{ item.TimeShowType === 1 ? '提货时间未到，请于' : '提货剩余时间：' }}
                        <van-count-down class="counttime" :time="item.time" format="DD 天 HH 时 mm 分 ss 秒" @finish="handleTimeFinish(item)" />
                        {{ item.TimeShowType === 1 ? '后提货' : '' }}
                      </div>
                      <div class="counttime" v-else>{{ item.timeDes }}</div>
                    </div>
                  </template>
                  <template #right-icon v-if="item.Quantity > 0">
                    <van-stepper v-model="item.verifyQuntity" integer @click.stop :min="1" :max="item.max" />
                  </template>
                </van-cell>
              </van-cell-group>
            </van-checkbox-group>
          </van-checkbox-group>
        </template>
        <template v-else>
          <!-- <van-button v-if="!!items.PickUpAddress" class="checktit" plain>自提点：{{ items.PickUpAddress }}</van-button> -->
          <van-cell-group>
            <van-cell center v-for="(item, indexs) in items.orderDetailList" clickable :key="item.ID">
              <template #title>
                <div class="dis_flex">
                  <van-card :price="item.priceStr" :desc="`规格：${item.PropertyValueNames}`" :title="item.ProductName" :thumb="item.Photo">
                    <template #price>
                      <div class="sale-price">{{ item.priceStr }}</div>
                    </template>
                  </van-card>
                </div>
              </template>
              <template #label>
                <div class="dis_flex">
                  <div class="counttime" v-if="item.timeDes !== ''">{{ item.timeDes }}</div>
                  <div class="counttime counttime_green" v-if="item.refundStr !== ''">{{ item.refundStr }}</div>
                </div>
              </template>
              <template #right-icon v-if="item.verifyQuntity > 0 && item.Quantity > 0">
                <span>x {{ item.verifyQuntity }}</span>
              </template>
            </van-cell>
          </van-cell-group>
        </template>
      </div>
      <div class="fixb_btn" v-if="pages.activeTabs === 'UnPickUpList'">
        <van-checkbox @change="toggleSelectAll" v-model="selectAll">全选</van-checkbox>
        <div class="button btn2" @click="handleVerifySure">确认提货{{ selectIds?.length > 0 ? `(${selectIds?.length})` : '' }}</div>
      </div>
    </McPullrefresh>
    <div v-if="pages.showPage && list.length < 1" class="no-data-con">
      <nut-image class="no-data-img" src="https://i1.mallcoo.cn/sp_mall/6br4pe14-4775-4efe-8a42-0216eeec49c9.png"></nut-image>
      <span class="no-data-text">暂无数据</span>
    </div>
  </div>
  <van-dialog v-model:show="showVerifyDia" title="" show-cancel-button confirmButtonText="查看订单详情" cancelButtonText="继续核销" @confirm="handleGoDetail" @cancel="showVerifyDia = false">
    <div class="diadiv">
      <van-image class="diadiv_img" src="https://res.mallcoo.net/mobile/css/1.0.0/images/handlesuc-v3.png" />
      <van-button> 核销成功</van-button>
    </div>
  </van-dialog>
</template>
<script lang="ts" setup>
import { formatImgUrl } from '@/utils/img'
import { showToast } from '@nutui/nutui'
import dayjs from 'dayjs'
import { showConfirmDialog, showLoadingToast } from 'vant'
const use_Router = useRouter()
const route = useRoute()
const pages = ref<any>({ resultdata: {}, show: false, activeTabs: route.query.pickUpType || 'UnPickUpCount', isLoading: false, isOver: true, showPage: false })
const list = ref<any>([])
const showVerifyDia = ref(false)
const selectIds = ref<any>([])
const selectedAddresses = ref([[], []])
const selectedProducts = ref([[], []])
const selectAll = ref(false)
let isAddressChangeTriggered = false
let isProductChangeTriggered = false

const tabs = ref<any>([
  {
    name: '未提货',
    id: 'UnPickUpList',
  },
  { name: '已提货', id: 'PickUpList' },
  { name: '提货超时', id: 'ExpireList' },
])
watch(
  () => pages.value.activeTabs,
  newvalue => {
    list.value = pages.value.resultdata[newvalue]
  }
)
onMounted(() => {
  getlist()
})
async function refreshData() {
  // 实现刷新数据的逻辑
  // 清空列表，重新加载数据
  list.value = []
  // 假设这里是异步获取数据
  await getlist()
}
async function loadMoreData() {
  // 实现加载更多数据的逻辑
  if (pages.value.isLoading) {
    return
  }
  await getlist()
  // 如果数据已全部加载完毕，返回true
  return pages.value.isOver
}
const getlist = async () => {
  showLoadingToast({
    message: '加载中...',
    forbidClick: true,
  })
  pages.value.isLoading = true
  const postData: any = {
    mallId: useUserStore().mid,
    shopID: useUserStore().sid,
    sVcode: route.query.sVcode,
  }

  const res: any = await shoppingDeliveryCouponVerifyQueryAPI(postData)
  if (res?.Code == 1 && res?.Data) {
    const result = res.Data
    result.orderTypes = 'order'
    pages.value.resultdata = result
    tabs.value = [
      {
        name: `未提货(${result.UnPickUpCount})`,
        id: 'UnPickUpList',
      },
      { name: `已提货(${result.PickUpCount})`, id: 'PickUpList' },
      { name: `提货超时(${result.ExpireCount})`, id: 'ExpireList' },
    ]
    list.value = result[pages.value.activeTabs]
    list.value.forEach((item: any, index: number) => {
      item.checkedLis = []
      item.addressID = `${index + 1}0`
      item.orderDetailList.forEach((items: any) => {
        items.timeDes = ''
        items.refundStr = ''
        items.priceStr = GetPriceDesc(items.SalePrice, items.Points)
        const quantity = pages.value.activeTabs === 'PickUpList' ? items.PickUpQuantity : items.Quantity - items.PickUpQuantity
        items.verifyQuntity = quantity
        items.max = quantity
        items.Photo = formatImgUrl(items.Photo, 160, 160, 0, 100)
        if (!isNullOrEmpty(items.PickUpExpireDate) && pages.value.activeTabs === 'UnPickUpList') {
          const times = items.TimeShowType === 1 ? dayjs(items.PickUpStartDate).valueOf() : dayjs(items.PickUpExpireDate).valueOf()
          items.time = times - dayjs(items.serverTime).valueOf()
        } else {
          //超时自动完成 pickupstatus == 2  ==3 超时自动退款 5 正在完成中
          if ([2, 5, 10].includes(items.PickUpStatus)) {
            items.timeDes = '已达送货时间，已自动完成交易'
          }
          if ([3, 9].includes(items.PickUpStatus)) {
            items.refundStr = '退款成功' + GetPriceDesc(items.SalePrice * items.BackQuantity, items.Points * items.BackQuantity)
          }
        }
      })
    })
    pages.value.isLoading = false
  }
  pages.value.showPage = true
}
//确认核销
const handleVerifySure = () => {
  if (selectIds.value?.length < 1) {
    showToast.fail('请选择要核销商品')
    return
  }
  showConfirmDialog({
    title: '核销确认提示',
    message: '确认核销？',
  })
    .then(() => {
      // on confirm
      handleVerify()
    })
    .catch(() => {
      // on cancel
    })
}
const handleVerify = async () => {
  const verifyArr = list.value
    .flatMap((group: any) => group.orderDetailList)
    .filter((item: any) => selectIds.value?.includes(item.ID))
    ?.map((item: any) => {
      return { OrderDetailId: item.ID, Quantity: item.verifyQuntity }
    })
  const postData = {
    VerifyProducts: verifyArr,
    OrderId: list.value[0].orderDetailList[0].OrderID,
    SVCode: route.query.sVcode,
    MallID: useUserStore().mid,
    ShopID: useUserStore().sid,
    sVcode: route.query.sVcode,
  }
  const res: any = await shoppingCouponVerifyCofirmAPI(postData)
  if (res?.Code == 1 && res?.Data?.length) {
    refreshData()
    showVerifyDia.value = true
  } else {
    showToast.fail(res?.Message || '提货失败，请重试')
  }
}
//订单详情页
const handleGoDetail = () => {
  showVerifyDia.value = false
  const oid = list.value[0].orderDetailList[0].OrderID
  const url = `${config.local}/m/butler/shopping/order/detail?orderid=${oid}&refundOrderId=`
  openNewPage(url)
}

//倒计时结束时候处理
const handleTimeFinish = (item: any) => {
  refreshData()
}
//以下所有均为处理checkbox
watch(selectAll, val => {
  if (val) {
    selectedProducts.value = list.value.map((group: any) => group.orderDetailList.map((item: any) => item.ID))
    selectedAddresses.value = list.value.map((group: any) => [group.addressID])
  } else {
    selectedProducts.value = list.value.map((items: any) => items.orderDetailList.filter((item: any) => item.isProSelected)?.map((item: any) => item.ID))
    selectedAddresses.value = list.value.map((items: any) => (items.isSelected ? [items.addressID] : []))
  }
  selectIds.value = selectedProducts.value.flatMap((item: any) => item)
})
const toggleSelectAll = (val: any) => {
  if (selectedAddresses.value.every((item: any) => item?.length === 1)) {
    list.value.forEach((item: any) => {
      item.isSelected = val
      item.orderDetailList.forEach((items: any) => {
        items.isProSelected = val
      })
    })
  }
  selectAll.value = val
}

const handleProductChange = (index: any) => {
  if (!isProductChangeTriggered) {
    if (selectedProducts.value[index].length === list.value[index].orderDetailList.length) {
      if (selectedAddresses.value[index].length === 0) {
        isAddressChangeTriggered = true
        selectedAddresses.value[index] = [list.value[index].addressID]
        //全部选中
        handleDataChecked(index, true, true)
      }
    } else {
      if (selectedAddresses.value[index].length === 1) {
        isAddressChangeTriggered = true
        selectedAddresses.value[index] = []
        handleDataChecked(index, false, false)
      }
    }
    selectAll.value = selectedAddresses.value.every((addresses, index) => addresses.length === 1)
  }
  isProductChangeTriggered = false
  selectIds.value = selectedProducts.value.flatMap((item: any) => item)
}

const handleAddressChange = (index: number) => {
  if (!isAddressChangeTriggered) {
    if (selectedAddresses.value[index].length === 1) {
      isProductChangeTriggered = true
      selectedProducts.value[index] = list.value[index].orderDetailList.map((item: any) => item.ID)
      handleDataChecked(index, true, true)
    } else {
      isProductChangeTriggered = true
      selectedProducts.value[index] = []
      handleDataChecked(index, false, false)
    }
    selectAll.value = selectedAddresses.value.every((addresses, index) => addresses.length === 1)
  }
  isAddressChangeTriggered = false
}

const handleDataChecked = (index: number, isSelected: boolean, isProSelected: boolean) => {
  list.value[index].isSelected = isSelected
  list.value[index].orderDetailList.forEach((item: any, indexs: number) => {
    item.isProSelected = selectedProducts.value[index]?.includes(item.ID)
  })
}
const GetPriceDesc = (price: any, point: any) => {
  price = parseFloat(price).toFixed(2)
  const points = parseInt(point)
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
.warp {
  height: 100%;
  .list {
    margin: 12px;
    border-radius: 6px;
    background: #fff;
    .checktit {
      padding: 14px;
    }
    .sale-price {
      color: #e6a23b;
      font-size: 16px;
    }
    .pro-title {
      font-size: 16px;
      width: 100px;
      @include ellipsis(2);
    }
    .counttime {
      color: #f56c6c;
      font-size: 12px;
      &.counttime1 {
        margin-left: 35px;
      }
      &_green {
        color: rgba(#67c239, 0.1);
      }
    }
  }
}

.van-card {
  background: #fff;
}
.fixb_btn {
  .btn2 {
    margin-left: 100px;
  }
}
.dis_flex {
  display: flex;
  align-items: center;
}
.diadiv {
  display: flex;
  flex-direction: column;
  align-items: center;
  &_img {
    width: 60px;
    height: 60px;
    margin: 20px 0;
  }
}
</style>
