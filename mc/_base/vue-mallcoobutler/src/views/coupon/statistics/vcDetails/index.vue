<template>
  <div class="wrap">
    <McPullrefresh :showFinishText="pages.showList" :on-refresh="refreshData" :on-load-more="loadMoreData">
      <van-cell-group inset :title="keys" v-for="(item, keys) in list" :key="keys">
        <van-cell center v-for="items in item" :key="items.CouponID" @click="itemClickHandler(items)">
          <template #title>
            <div :class="'ticket-icon tit_dis ' + 'tuan' + items.Type">
              <i class="ticket-tuan"></i>
              <div class="sub_dis">
                <div>{{ items.Name }}</div>
                <div class="subt">{{ items.SubTitle }}</div>
              </div>
            </div>
          </template>
          <template #right-icon>
            <div class="tickt-con">
              <div>{{ items.time }}</div>
              <div class="tickt-con_sub">{{ items.OperatorName }}</div>
            </div>
          </template>
        </van-cell>
      </van-cell-group>
      <van-cell-group inset v-if="pages.showNodataPage && !pages.showList">
        <div class="no-data-con">
          <nut-image class="no-data-img" src="https://i1.mallcoo.cn/sp_mall/6br4pe14-4775-4efe-8a42-0216eeec49c9.png"></nut-image>
          <span class="no-data-text">哎呀，暂时没有数据哦！</span>
        </div>
      </van-cell-group>
    </McPullrefresh>
  </div>
</template>
<script lang="ts" setup>
import dayjs from 'dayjs'
const use_Router = useRouter()
const route = useRoute()
const list = ref<any>({})
const pages = ref({ num: 1, size: 20, isOver: false, isLoading: false, showNodataPage: false, showList: false })
const queryObj = ref<any>({ start: isNullOrEmpty(route.query.ds) ? '' : `${route.query.ds} 00:00:00` || '', end: isNullOrEmpty(route.query.de) ? '' : `${route.query.de} 23:59:59` || '', id: route.query.id || '' })
async function refreshData() {
  // 实现刷新数据的逻辑
  // 清空列表，重新加载数据
  list.value = []
  pages.value.showNodataPage = false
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
  pages.value.isLoading = true
  const res: any = await verifyStatisticsGetVerifyDetalListAPI({
    PageIndex: pages.value.num,
    pageSize: pages.value.size,
    CVRID: route.query.id || '',
    EndTime: queryObj.value.end,
    StartTime: queryObj.value.start,
  })
  if (res?.m == 1 && res?.d?.GetUseDetailOutList?.length) {
    const result = res.d.GetUseDetailOutList
    result.forEach((item: any) => {
      item.date = dayjs(item.VeriTime).format('YYYY-MM-DD')
      item.time = dayjs(item.VeriTime).format('HH:mm')
      item.SubTitle = item.VCode?.replace(/(.{4})(?!$)/g, '$1 ')
    })
    let newresult = result.reduce((acc: any, item: any) => {
      // 如果对象中还没有这个键，则创建一个空数组
      if (!acc[item.date]) {
        acc[item.date] = []
      }
      // 将当前项推入对应的数组中
      acc[item.date].push(item)
      return acc
    }, {})
    list.value = { ...list.value, ...newresult }
    pages.value.num += 1
    pages.value.showList = true
    if (res.d.length < pages.value.size) {
      pages.value.isOver = true
    } else {
      pages.value.isOver = false
    }
    pages.value.isLoading = false
    pages.value.showNodataPage = false
  } else {
    pages.value.showNodataPage = true
  }
}
const itemClickHandler = (item: any) => {
  openNewPage(`${config.local}/m/butler/coupon/statistics/verifyDetails?vcode=${item.VCode}`)
}
</script>
<style lang="scss" scoped>
.wrap {
  // margin-top: 12px;

  .tit_dis {
    display: flex;
    align-items: center;
    min-width: 200px;

    .sub_dis {
      display: flex;
      flex-direction: column;
      margin-left: 8px;

      .subt {
        color: #999;
        font-size: 12px;
      }
    }
  }

  .tickt-con {
    padding: 0 15px;
    text-align: right;
    color: #999;
    font-size: 12px;
  }
}
</style>
