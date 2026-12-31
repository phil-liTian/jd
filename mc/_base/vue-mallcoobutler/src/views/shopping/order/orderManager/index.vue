<template>
  <div class="warp">
    <McPullrefresh :showFinishText="list?.length > 0" :on-refresh="refreshData" :on-load-more="loadMoreData">
      <div class="om_manage_hd">
        <div class="bgtabbox">
          <div :class="['tabboxspan', { cur: tabs.first === 'order' }]" @click="handleTabs('first', 'order')">
            待处理订单
            <van-tag class="em" round type="primary">{{ countObj.order }}</van-tag>
          </div>
          <div :class="['tabboxspan', { cur: tabs.first === 'aftersale' }]" @click="handleTabs('first', 'aftersale')">
            售后订单<van-tag class="em" round type="primary">{{ countObj.aftersale }}</van-tag>
          </div>
        </div>
        <van-tabs v-model:active="tabs.second" v-if="tabs.first === 'order'" @click-tab="handleVantabs">
          <van-tab :title="`待受理(${countObj.orderAccept})`" name="2"></van-tab>
          <van-tab :title="`待发货(${countObj.orderDelivery})`" name="96"></van-tab>
        </van-tabs>
        <van-tabs v-model:active="tabs.second" v-else @click-tab="handleVantabs">
          <van-tab :title="`售后申请(${countObj.aftersaleApply})`" name="1"></van-tab>
          <van-tab :title="`处理中(${countObj.afterSaleIng})`" name="6"></van-tab>
        </van-tabs>
        <div class="thirdtabs" v-if="tabs.first === 'order' && tabs.second === '96'">
          <span :class="{ cur: tabs.third === '0' }" @click="handleTabs('third', '0')">全部</span>
          <span :class="{ cur: tabs.third === '2' }" @click="handleTabs('third', '2')">待发货</span>
          <span :class="{ cur: tabs.third === '1' }" @click="handleTabs('third', '1')">待提货</span>
        </div>
        <mcSearch @input-callback="handleInput" placeholder="请输入订单号、商品名称"></mcSearch>
      </div>
      <div class="list" v-if="list.length">
        <orderItems :itemdata="item" v-for="(item, index) in list" :key="index" @repullRefresh="refreshData"> </orderItems>
      </div>
      <div v-if="pages.showPage && list.length < 1" class="no-data-con">
        <nut-image class="no-data-img" src="https://i1.mallcoo.cn/sp_mall/6br4pe14-4775-4efe-8a42-0216eeec49c9.png"></nut-image>
        <span class="no-data-text">暂无数据</span>
      </div>
    </McPullrefresh>
    <van-floating-bubble axis="xy" magnetic="x" @click="handleFloatBtns">
      <template #default>
        <div class="fixed_hoverbtn">{{ tabs.first === 'order' ? '全部订单' : '售后记录' }}</div>
      </template>
    </van-floating-bubble>
  </div>
</template>
<script lang="ts" setup>
import dayjs from 'dayjs'
import mcSearch from '../../components/mcsearch.vue'
import orderItems from '../../components/orderItems.vue'
import { showLoadingToast } from 'vant'
import { handleorderList } from '../handleorderList'
const use_Router = useRouter()
const route = useRoute()
const list = ref([])
const pages = ref({ num: 1, size: 10, isOver: false, isLoading: false, showPage: false })
const keyword = ref('')
const timesArr = ref<any>([dayjs().subtract(6, 'month').format('YYYY-MM-DD HH:mm:ss'), dayjs().format('YYYY-MM-DD HH:mm:ss')])
const tabs = ref<any>({
  first: 'order' || 'aftersale', //订单以及退单
  second: '2' || '96' || '1' || '6', //分别对应订单的待处理，待发货，售后的申请，处理中，
  third: '0' || '2' || '1', //全部，待发货，待提货
})
const countObj = ref<any>({
  order: 0,
  aftersale: 0,
  orderAccept: 0,
  orderDelivery: 0,
  aftersaleApply: 0,
  afterSaleIng: 0,
})
const handleFloatBtns = () => {
  if (tabs.value.first === 'order') {
    //全部订单
    const url = `${config.local}/m/butler/shopping/order/orders`
    openNewPage(url)
  } else {
    //售后记录
  }
}
function handleTabs(type: any, type2: any) {
  if (tabs.value[type] === type2) {
    return
  }
  tabs.value[type] = type2
  if (type2 === 'order') {
    tabs.value.second = 2
  } else if (type2 === 'aftersale') {
    tabs.value.second = 1
  }
  refreshData()
}
const handleInput = (e: any) => {
  keyword.value = e.keyword
  timesArr.value = e.timesArr
  refreshData()
}
const handleVantabs = ({ name: any }) => {
  // tabs.value.second = name
  refreshData()
}
async function refreshData() {
  // 实现刷新数据的逻辑
  // 清空列表，重新加载数据
  list.value = []
  pages.value.showPage = false
  pages.value.num = 1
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
onMounted(() => {
  tabs.value.first = route.query.tabs || 'order' //订单退单
  // getlist({ num: 1, size: 10 })
  //获取售后订单数量
  getReturnCount(1)
  getReturnCount(6)
  //获取订单数量
  getOrderCountdata(2)
  getOrderCountdata(96)
  getOrderCountdata(97)
})

const getlist = async () => {
  showLoadingToast({
    message: '加载中...',
    forbidClick: true,
  })
  pages.value.isLoading = true

  let orderNo = ''
  let productname = ''
  if (!isNullOrEmpty(keyword.value)) {
    if (keyword.value.indexOf('smo') > -1) {
      orderNo = keyword.value
    } else {
      productname = keyword.value
    }
  }
  const postData: any = {
    mallId: useUserStore().mid,
    shopID: useUserStore().sid || 0,
    ProductName: productname, //商品名称
    OrderNo: orderNo, //订单编号
    PageIndex: pages.value.num,
    PageSize: pages.value.size,
    Platform: 2,
    StartTime: timesArr.value[0] || '',
    EndTime: timesArr.value[1] || '',
  }
  let res: any = ''
  let orderList = []
  if (tabs.value.first === 'order') {
    postData.Status = tabs.value.second
    postData.ReturnStatus = 4
    if (tabs.value.second == '96' && tabs.value.third != '0') {
      postData.DeliverType = tabs.value.third
    }
    res = await getShoppingOrderListApi(postData)
    orderList = res?.Data?.OrderRoots
  } else {
    postData.ReturnOrderStatus = tabs.value.second
    res = await getShoppingRefundOrderListApi(postData)
    orderList = res?.Data?.ReturnOrderRoot
  }
  if (res?.Code == 1 && res?.Data && orderList?.length) {
    const result = res.Data
    result.orderTypes = tabs.value.first
    list.value = handleorderList(result, list.value)
    pages.value.num += 1
    if (orderList.length < pages.value.size) {
      pages.value.isOver = true
    } else {
      pages.value.isOver = false
    }
    pages.value.isLoading = false
    pages.value.showPage = false
  } else {
    pages.value.showPage = true
  }
}

//获取退单数量
const getReturnCount = async (returnstatus: any) => {
  const postData = {
    mallId: useUserStore().mid,
    shopID: useUserStore().sid || 0,
    ProductName: '', //商品名称
    ReturnOrderStatus: returnstatus, //订单状态
    OrderNo: '', //订单编号,
    PageIndex: 1,
    PageSize: 10,
    Platform: 2,
  }
  const res: any = await getShoppingRefundOrderStatusCountApi(postData)
  if (res?.Code == 1 && res?.Data) {
    if (returnstatus == 1) {
      countObj.value.aftersaleApply = res?.Data
    } else {
      countObj.value.afterSaleIng = res?.Data
    }
    countObj.value.aftersale = countObj.value.aftersaleApply + countObj.value.afterSaleIng
  }
}
//获取订单数量
const getOrderCountdata = async (status: any) => {
  const postData: any = {
    mallId: useUserStore().mid,
    shopID: useUserStore().sid || 0,
    ProductName: '', //商品名称
    Status: status, //订单状态
    OrderNo: '', //订单编号
    PageIndex: 1,
    PageSize: 10,
    ReturnStatus: 4,
  }
  const res: any = await getShoppingOrderStatusCountApi(postData)
  if (res?.Code == 1 && res?.Data) {
    if (status == 97) {
      countObj.value.order = res?.Data
    } else if (status == 2) {
      countObj.value.orderAccept = res?.Data
    } else {
      countObj.value.orderDelivery = res?.Data
    }
  }
}
</script>
<style lang="scss" scoped>
.warp {
  height: 100%;

  .om_manage_hd {
    background: #fff;
    padding-top: 10px;
    overflow: hidden;

    .bgtabbox {
      display: flex;
      padding: 0 10px;

      .tabboxspan {
        flex: 1;
        border-radius: 18px;
        border: 1px solid #5aace2;
        text-align: center;
        padding: 8px 0;
        font-size: 12px;
        color: #5aace2;

        .em {
          border-radius: 20px;
          background: #f56c6c;
          color: #fff;
          padding: 1px 4px;
          margin-left: 3px;
          display: inline-block;
          min-width: 17px;
        }

        &:nth-child(1) {
          border-radius: 18px 0 0 18px;
        }

        &:nth-child(2) {
          border-radius: 0 18px 18px 0;
        }

        &.cur {
          background: #5aace2;
          color: #fff;
        }
      }
    }
  }

  .thirdtabs {
    margin: 10px 0;
    padding: 0 10px;

    span {
      background: #eee;
      border: 1px #ddd solid;
      border-radius: 20px;
      text-align: center;
      font-size: 12px;
      padding: 2px 10px 3px;
      margin-right: 10px;
      min-width: 58px;
      display: inline-block;

      &.cur {
        background: #5aace2;
        color: #fff;
        border-color: #5aace2;
      }
    }
  }

  .list {
    margin: 12px;
    border-radius: 6px;
  }
}

.fixed_hoverbtn {
  color: #fff;
  text-align: center;
  width: 32px;
  font-size: 12px;
  word-break: break-all;
}
</style>
