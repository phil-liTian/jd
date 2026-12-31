<template>
  <div class="wrap">
    <van-cell-group inset>
      <van-search v-model="inputkey" show-action left-icon="" placeholder="请输入券名称查询">
        <template #action>
          <div class="searchbtn" @click="searchHandler"><van-icon name="search" /></div>
        </template>
      </van-search>
    </van-cell-group>
    <McPullrefresh :showFinishText="list?.length > 0" :on-refresh="refreshData" :on-load-more="loadMoreData">
      <van-cell-group inset class="martp12">
        <van-cell center v-for="(item, index) in list" :key="index">
          <template #title>
            <div :class="'ticket-icon tit_dis ' + 'tuan' + item.Type">
              <i class="ticket-tuan"></i>
              <div class="sub_dis">
                <div>{{ item.Name }}</div>
              </div>
            </div>
          </template>
          <template #right-icon>
            <van-space :size="10">
              <van-button plain size="mini" type="primary">统计</van-button>
              <van-button plain size="mini" type="primary">明细</van-button>
            </van-space>
          </template>
        </van-cell>
        <div class="no-data-con" v-if="pages.showNodataPage && list.length < 1">
          <nut-image class="no-data-img" src="https://i1.mallcoo.cn/sp_mall/6br4pe14-4775-4efe-8a42-0216eeec49c9.png"></nut-image>
          <span class="no-data-text">哎呀，暂时没有数据哦！</span>
        </div>
      </van-cell-group>
    </McPullrefresh>
  </div>
</template>
<script lang="ts" setup>
const use_Router = useRouter()
const route = useRoute()
const inputkey = ref('')
const list = ref<any>([])
const pages = ref({ num: 1, size: 10, isOver: false, isLoading: false, showNodataPage: false })

const searchHandler = () => {
  refreshData()
}
onMounted(() => {
  // getlist()
})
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
  const res: any = await SendCouponStatisticsgetSendCouponStatisticsListAPI({ PageIndex: pages.value.num, pageSize: pages.value.size, Name: inputkey.value })
  if (res?.m == 1 && res?.d?.GetSendStatisticsOutList?.length) {
    const result = res.d.GetSendStatisticsOutList
    list.value = list.value.concat(result)
    pages.value.num += 1
    if (res.d.GetSendStatisticsOutList.length < pages.value.size) {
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
</script>
<style lang="scss" scoped>
.wrap {
  margin-top: 12px;
  .searchbtn {
    background: #4b9cff;
    color: #fff;
    size: 24px;
    padding: 0 12px;
  }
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
}
</style>
