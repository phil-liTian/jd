<template>
  <div class="wrap">
    <search style="padding: 12px" :inputVlaue="searchObj.keywords" :pliaceholder="searchObj.placeholder" @makesure="handleSearchInput"></search>
    <van-row justify="end" style="padding: 12px">
      <div @click="opbtnHandler" class="opclass">{{ actionObj.actions[actionObj.curIndex]?.name }}<van-icon :name="actionObj.show ? 'arrow-up' : 'arrow-down'" /></div>
    </van-row>
    <McPullrefresh :showFinishText="list?.length > 0" :on-refresh="refreshData" :on-load-more="loadMoreData">
      <template v-if="pages.showPage && list.length > 0">
        <van-cell-group inset v-for="(item, index) in list" :key="index" class="martp12">
          <van-cell is-link>
            <template #title
              ><div class="dgname" style="">{{ item.dgName }}</div></template
            >
            <template #value>
              <div @click="goDetailHandler(item)" style="color: #38adff">查看详情</div>
            </template>
          </van-cell>
          <van-cell title="主订单号" :value="item.mtOrderId"></van-cell>
          <van-cell title="券码" :value="item.code"></van-cell>
          <van-cell title="核销/撤销时间" :value="item.createTime"></van-cell>
          <van-cell v-if="item.showDesc">
            <template #title>
              <div style="color: #38adff">{{ item.mobile }}</div>
            </template>
            <template #right-icon>
              <van-row>
                <div :class="[{ vthemecolor: item.changeType == 2 || item.changeType == 3 }]">已核销</div>
                /
                <div :class="[{ vthemecolor: item.changeType == 3 }]">已撤销核销</div>
              </van-row>
            </template>
          </van-cell>
        </van-cell-group>
      </template>
      <div v-if="pages.showPage && list.length < 1" class="no-data-con">
        <van-image class="no-data-img" src="https://i1.mallcoo.cn/sp_mall/6br4pe14-4775-4efe-8a42-0216eeec49c9.png"></van-image>
        <span class="no-data-text">暂无数据</span>
      </div>
    </McPullrefresh>
    <van-action-sheet cancel-text="取消" v-model:show="actionObj.show" :actions="actionObj.actions" @select="onSelect" />
  </div>
</template>
<script lang="ts" setup>
import { showToast } from '@nutui/nutui'
const route = useRoute()
const use_Router = useRouter()
const searchObj = ref<any>({
  placeholder: '  请输入用户手机号或券码或美团点评订单号',
  keywords: route.query.keywords || '',
})
const actionObj = ref<any>({
  show: false,
  curIndex: 0,
  actions: [{ name: '全部' }, { name: '已撤销核销' }, { name: '已核销' }],
})
const list = ref<any>([])
const pages = ref({ num: 1, size: 10, isOver: false, isLoading: false, showPage: false, LastFreezeCatOptID: getCookie('last_freeze-id') || '', maxSendCouponCount: 50 })
const onSelect = (e, index) => {
  console.log('onSelect, e', e, index)
  actionObj.value.show = false
  actionObj.value.curIndex = index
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
  getlist()
})
const changeTypeObj = ref<any>({
  0: [2, 3],
  1: [3],
  2: [2],
})
const getlist = async () => {
  pages.value.isLoading = true
  const { curIndex } = actionObj.value
  const res: any = await mtGetCouponLifePageAPI({
    pageIndex: pages.value.num,
    pageSize: pages.value.size,
    combine: searchObj.value.keywords,
    mallId: useUserStore().mid,
    shopId: useUserStore().sid,
    changeTypes: changeTypeObj.value[curIndex],
  })
  if (res?.d?.bizCode == 1 && res?.d?.data?.length) {
    const result = res.d.data
    result.forEach((item: any) => {
      item.showDesc = item.changeType == 2 || item.changeType === 3 // ? '已核销' : item.changeTypes == 3 ? '已撤销核销' : ''
    })
    list.value = list.value.concat(result)
    pages.value.num += 1
    if (res.d.data.length < pages.value.size) {
      pages.value.isOver = true
    } else {
      pages.value.isOver = false
    }
    pages.value.isLoading = false
    // pages.value.showPage = false
  }
  pages.value.showPage = true
}
const goDetailHandler = (data: any) => {
  const url = `${config.local}/m/butler/meituan/couponDetail?couponId=${data.couponInfoId}`
  openNewPage(url)
}
const handleSearchInput = (e: any) => {
  searchObj.value.keywords = e
  refreshData()
}
const opbtnHandler = () => {
  actionObj.value.show = !actionObj.value.show
}
</script>
<style lang="scss" scoped>
.wrap {
  .opclass {
  }
  .dgname {
    font-weight: 500;
    font-size: 24px;
    width: 220px;
    @include ellipsis(1);
  }
}
.vthemecolor {
  color: $theme-color;
}
.icon-copy {
  font-size: 12px;
}
</style>
