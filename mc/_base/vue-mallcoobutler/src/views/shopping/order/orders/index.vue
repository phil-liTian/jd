<template>
  <div class="warp">
    <McPullrefresh :showFinishText="list?.length > 0" :on-refresh="refreshData" :on-load-more="loadMoreData">
      <van-tabs v-model:active="pages.orderStatus" @click-tab="refreshData">
        <van-tab v-for="item in tabs" :title="item.name" :name="item.id" :key="item.id"> </van-tab>
      </van-tabs>
      <mcSearch @input-callback="handleInput" placeholder="请输入订单号、商品名称"></mcSearch>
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
const use_Router = useRouter()
const list = ref([])
const pages = ref({ num: 1, size: 10, isOver: false, isLoading: false, showPage: false, orderStatus: 0 })
const keyword = ref('')
const timesArr = ref<any>([dayjs().subtract(6, 'month').format('YYYY-MM-DD HH:mm:ss'), dayjs().format('YYYY-MM-DD HH:mm:ss')])
const tabs = ref<any>([
  {
    name: '全部',
    id: 0,
  },
  { name: '待受理', id: 2 },
  { name: '待发货', id: 96 },
  { name: '已发货', id: 4 },
  { name: '交易成功', id: 8 },
  { name: '交易关闭', id: 10 },
])
const handleInput = (e: any) => {
  keyword.value = e.keyword
  timesArr.value = e.timesArr
  refreshData()
}
async function refreshData() {
  // 实现刷新数据的逻辑
  // 清空列表，重新加载数据
  list.value = []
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
    shopID: useUserStore().sid,
    ProductName: productname, //商品名称
    OrderNo: orderNo, //订单编号
    PageIndex: pages.value.num,
    PageSize: pages.value.size,
    Platform: 2,
    Status: pages.value.orderStatus,
    ReturnStatus: 4,
    StartTime: timesArr.value[0] || '',
    EndTime: timesArr.value[1] || '',
  }
  let res: any = ''
  let orderList = []

  res = await getShoppingOrderListApi(postData)
  orderList = res?.Data?.OrderRoots
  if (res?.Code == 1 && res?.Data && orderList?.length) {
    const result = res.Data
    result.orderTypes = 'order'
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
</script>
<style lang="scss" scoped>
.warp {
  height: 100%;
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
