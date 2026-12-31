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
import mcSearch from '../../../components/mcsearch.vue'
import { isNullOrEmpty } from '@/utils/common'
import orderItems from '../../../components/orderItems.vue'
import { showLoadingToast } from 'vant'
import { handleorderList } from '../../handleorderList'
const use_Router = useRouter()
const list = ref([])
const pages = ref({ num: 1, size: 10, isOver: false, isLoading: false, showPage: false, orderStatus: 0 })
const keyword = ref('')
const tabs = ref<any>([
  {
    name: '全部',
    id: 0,
  },
  { name: '退款驳回', id: 2 },
  { name: '退款完成', id: 4 },
  { name: '退款失败', id: 5 },
])
const handleInput = (e: any) => {
  keyword.value = e.value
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
    shopID: useUserStore().sid,
    ProductName: productname, //商品名称
    OrderNo: orderNo, //订单编号
    PageIndex: pages.value.num,
    PageSize: pages.value.size,
    Platform: 2,
    ReturnOrderStatus: pages.value.orderStatus,
  }
  let res: any = ''
  let orderList = []

  res = await getShoppingRefundOrderListApi(postData)
  orderList = res?.Data?.ReturnOrderRoot
  if (res?.Code == 1 && res?.Data && orderList?.length) {
    const result = res.Data
    result.orderTypes = 'aftersale'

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
