<template>
  <div class="warp" :style="pages.showPopover ? 'position:fixed' : ''">
    <McPullrefresh :showFinishText="list?.length > 0" :on-refresh="refreshData" :on-load-more="loadMoreData">
      <div class="navtab">
        <van-tabs v-model:active="pages.shopId" @click-tab="refreshData">
          <van-tab v-for="item in productChannels" :title="item.Name" :name="item.ID" :key="item.ID"> </van-tab>
        </van-tabs>
        <van-popover v-model:show="pages.showPopover" :overlay="true" :offset="[397, 10]" placement="bottom-end">
          <div class="popview">
            <mcSearch class="pop_search" :showfilter="false" @input-callback="handleInput($event, 'shop')" placeholder="请输入订单号、商品名称"></mcSearch>
            <van-list v-if="searchShopList.length">
              <van-cell v-for="item in searchShopList" :key="item.ID" :title="item.Name" @click="handleShopSelect(item.ID)" />
            </van-list>
            <div v-else class="no-data-con">
              <nut-image class="no-data-img" src="https://i1.mallcoo.cn/sp_mall/6br4pe14-4775-4efe-8a42-0216eeec49c9.png"></nut-image>
              <span class="no-data-text">暂无此类数据</span>
            </div>
          </div>
          <template #reference>
            <div class="more-nav">
              <i class="icon icon-classify"></i>
            </div>
          </template>
        </van-popover>
      </div>

      <div class="pm-scmenu">
        <div :class="['pm-scmenu-item', { pmmenuactive: item.cur }]" v-for="(item, index) in tabs" :key="item.id" @click="handletabsClick(index)">{{ item.name }}</div>
      </div>
      <mcSearch @input-callback="handleInput($event, 'order')" placeholder="请输入订单号、商品名称"></mcSearch>
      <div class="list" v-if="list.length">
        <orderItems :itemdata="item" v-for="(item, index) in list" :key="index" @repullRefresh="refreshData"> </orderItems>
      </div>
      <div v-if="pages.showPage && list.length < 1" class="no-data-con">
        <nut-image class="no-data-img" src="https://i1.mallcoo.cn/sp_mall/6br4pe14-4775-4efe-8a42-0216eeec49c9.png"></nut-image>
        <span class="no-data-text">暂无数据</span>
      </div>
    </McPullrefresh>
  </div>
</template>
<script lang="ts" setup>
import dayjs from 'dayjs'
import mcSearch from '../../components/mcsearch.vue'
import { isNullOrEmpty } from '@/utils/common'
import orderItems from '../../components/orderItems.vue'
import { showLoadingToast } from 'vant'
import { handleorderList } from '../handleorderList'
import { formatImgUrl } from '@/utils/img'
const use_Router = useRouter()
const list = ref([])
const searchShopList = ref<any>([])
const pages = ref({
  num: 1,
  size: 10,
  isOver: false,
  isLoading: false,
  showPage: false,
  orderStatus: 0,
  shopId: 0,
  showPopover: false,
  shopKeywords: '',
})
const keyword = ref('')
const timesArr = ref<any>([dayjs().subtract(6, 'month').format('YYYY-MM-DD HH:mm:ss'), dayjs().format('YYYY-MM-DD HH:mm:ss')])
const productChannels = ref<any>([])
const tabs = ref<any>([
  { name: '全部', id: 0, cur: true },
  { name: '待受理', id: 2, cur: false },
  { name: '待发货', id: 3, cur: false },
  { name: '待收货', id: 4, cur: false },
  { name: '售后', id: 97, cur: false },
])
const countObj = ref<any>({
  order: 0,
  aftersale: 0,
  orderAccept: 0,
  orderDelivery: 0,
  aftersaleApply: 0,
  afterSaleIng: 0,
})
onMounted(() => {
  getShopInfo()
  getAllCountFun()
})
const handleShopSelect = (id: any) => {
  pages.value.shopId = id
  pages.value.showPopover = false
  refreshData()
}
const handleInput = (e: any, stype: string) => {
  debugger
  if (stype === 'order') {
    keyword.value = e.keyword
    timesArr.value = e.timesArr
    refreshData()
  } else {
    pages.value.shopKeywords = e.keyword
    searchShopList.value = productChannels.value.filter((item: any) => item.Name?.indexOf(pages.value.shopKeywords) > -1)
  }
}
const handletabsClick = (index: number) => {
  tabs.value.forEach((item: any, indexs: number) => {
    item.cur = index === indexs
  })
  pages.value.orderStatus = tabs.value[index].id
  refreshData()
}
async function refreshData() {
  // 实现刷新数据的逻辑
  // 清空列表，重新加载数据
  list.value = []
  pages.value.num = 1
  // 假设这里是异步获取数据
  getAllCountFun()
  await getlist()
}
const getAllCountFun = () => {
  getOrderCountdata(4)
  getOrderCountdata(2)
  getOrderCountdata(3)
  getReturnCount(97)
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

// 订单状态{
//<option value="0">全部</option>
// <option value="1">未支付</option>
// <option value="2">已支付</option>
// <option value="3">已受理</option>
//<option value="4">已发货</option>
//<option value="8">成功交易订单</option>
// <option value="10">交易关闭</option>
// <option value="97">待处理订单状态</option>
//   }
// 退款状态
//<option value="0">全部</option>
//<option value="1">申请退款</option>
//<option value="2">退款驳回</option>
//<option value="3">打款中</option>
//<option value="4">退款完成</option>
//<option value="5">退款失败</option>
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
    shopID: pages.value.shopId,
    ProductName: productname, //商品名称
    OrderNo: orderNo, //订单编号
    PageIndex: pages.value.num,
    PageSize: pages.value.size,
    Platform: 2,
    ReturnStatus: 4,
    StartTime: timesArr.value[0] || '',
    EndTime: timesArr.value[1] || '',
  }
  let res: any = ''
  let orderList = []
  postData.Status = pages.value.orderStatus
  if (pages.value.orderStatus < 97) {
    if (postData.Status == 2) {
      postData.DeliverType = 2
    }
    if (postData.Status == 2 || postData.Status == 3) {
      postData.ReturnStatus = 4
    } else {
      postData.ReturnStatus = 3
    }
    res = await getShoppingOrderListApi(postData)
    orderList = res?.Data?.OrderRoots
  } else {
    //售后订单
    postData.ReturnOrderStatus = 0
    res = await getShoppingRefundOrderListApi(postData)
    orderList = res?.Data?.ReturnOrderRoot
  }
  if (res?.Code == 1 && res?.Data && orderList?.length) {
    const result = res.Data
    //区分是订单部分还是退单部分
    result.orderTypes = pages.value.orderStatus < 97 ? 'order' : 'aftersale'
    //区分是商场订单还是 商户订单
    result.isMallOrder = true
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
const getShopInfo = async () => {
  const res: any = await getShoppingMallProductShopListApi({ id: useUserStore().mid })
  if (res?.Data?.length) {
    const result = res.Data
    result.forEach((item: any) => {
      if (!isNullOrEmpty(item.Logo)) {
        item.Logo = formatImgUrl(item.Logo, 80, 80, 0, 100)
      }
    })
    searchShopList.value = result
    productChannels.value = [{ ID: 0, Name: '全部' }, ...result]
  }
}
//获取退单数量
const getReturnCount = async (returnstatus: any) => {
  const postData = {
    mallId: useUserStore().mid,
    shopID: pages.value.shopId,
    ProductName: '', //商品名称
    ReturnOrderStatus: returnstatus, //订单状态
    OrderNo: '', //订单编号,
    PageIndex: 1,
    PageSize: 10,
    Platform: 2,
  }
  const res: any = await getShoppingRefundOrderStatusCountApi(postData)
  if (res?.Code == 1 && res?.Data) {
    if (returnstatus == 97) {
      tabs.value[4].name = `售后${res.Data}`
    }
  }
}
//获取订单数量
const getOrderCountdata = async (status: any) => {
  const postData: any = {
    mallId: useUserStore().mid,
    shopID: pages.value.shopId,
    ProductName: '', //商品名称
    Status: status, //订单状态
    OrderNo: '', //订单编号
    PageIndex: 1,
    PageSize: 10,
    ReturnStatus: 4,
    Platform: 2,
  }
  if (status == 2) {
    postData.DeliverType = 2
  }
  const res: any = await getShoppingOrderStatusCountApi(postData)
  if (res?.Code == 1 && res?.Data) {
    if (status == 2) {
      tabs.value[1].name = `待受理${res.Data}`
    } else if (status == 3) {
      tabs.value[2].name = `待发货${res.Data}`
    } else {
      tabs.value[3].name = `待收货${res.Data}`
    }
  }
}
</script>
<style lang="scss" scoped>
.warp {
  height: 100%;

  .navtab {
    position: relative;
    background: #fff;
    border-bottom: 1px solid #f4f4f4;

    .more-nav {
      position: absolute;
      top: 0;
      right: 0;
      width: 42px;
      height: 40px;
      display: flex;
      align-items: center;
      justify-content: center;
      background-image: linear-gradient(90deg, rgba(255, 255, 255, 0.59) 0%, #ffffff 100%);
      z-index: 2;

      .icon {
        font-size: 20px;
        color: #5aace2;
      }
    }
  }

  .pm-scmenu {
    padding: 12px 10px;
    overflow-x: auto;
    white-space: nowrap;
    -webkit-overflow-scrolling: touch;
    font-size: 12px;
    background: #fff;

    &::-webkit-scrollbar {
      display: none;
    }

    .pm-scmenu-item {
      display: inline-block;
      border-radius: 16px;
      height: 28px;
      line-height: 28px;
      padding: 0 16px;
      color: #999;
      background-color: #eee;

      &:not(:last-child) {
        margin-right: 10px;
      }
    }

    .pmmenuactive {
      color: #fff;
      background-color: #5aace2;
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

.popview {
  position: relative;
  width: 380px;
  height: 640px;
  overflow-y: scroll;

  .pop_search {
    position: sticky;
    top: 0;
    left: 0;
    width: 100%;
    z-index: 1;
  }
}
</style>
