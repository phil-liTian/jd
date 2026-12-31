<template>
  <div class="wrap">
    <van-cell-group inset>
      <van-cell center>
        <template #title>
          <div :class="'ticket-icon tit_dis ' + 'tuan' + coupondata.Type">
            <i class="ticket-tuan"></i>
            <div class="sub_dis">
              <div>{{ coupondata.Name }}</div>
            </div>
          </div>
        </template>
        <template #right-icon>
          <div class="tickt-con">
            <div>累计发券</div>
            <div class="tickt-con_sub">
              <span class="tickt-con_sub_inner">{{ coupondata.TotalCount }}</span
              >张
            </div>
          </div>
        </template>
      </van-cell>
    </van-cell-group>
    <McPullrefresh :showFinishText="list?.length > 0" :on-refresh="refreshData" :on-load-more="loadMoreData">
      <van-cell-group inset class="martp12">
        <template #title>
          <van-cell title="发券量">
            <template #right-icon>
              <van-popover placement="left" v-model:show="showPopover" :actions="actions" @select="handleSelectAction">
                <template #reference>
                  <van-button plain type="default" size="small" icon="arrow-down" icon-position="right">{{ comObj.text }}</van-button>
                </template>
              </van-popover>
            </template>
          </van-cell>
        </template>
        <van-cell center v-for="(item, index) in list" :key="index" @click="itemClickHandler(item)">
          <template #title>
            <van-row>
              <van-col :span="7">{{ item.DateString }}</van-col>
              <van-col :span="16">
                <van-progress style="margin-top: 8px" v-if="item.sendCouponPercent > 0" stroke-width="8" :show-pivot="false" :percentage="item.sendCouponPercent"></van-progress>
              </van-col>
            </van-row>
          </template>
          <template #right-icon>
            <div class="item-count">{{ item.SendCount }}</div>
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
import dayjs from 'dayjs'
const use_Router = useRouter()
const route = useRoute()
const pages = ref({ num: 1, size: 20, isOver: false, isLoading: false, showNodataPage: false })
const list = ref<any>([])
const coupondata = ref<any>({ sendCouponmaxCountTemple: 0, VerifyCouponmaxCountTemple: 0 })
const comObj = ref<any>({ text: '每日发券量', type: '1' }) //数据方式 1:每日 2:每月
const showPopover = ref(false)
const actions = ref([
  { text: '每日发券量', type: '1', icon: comObj.value.type === '1' ? 'success' : '' },
  { text: '每月发券量', type: '2', icon: comObj.value.type === '2' ? 'success' : '' },
])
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
  const res: any = await statisticsGetCountSendStatisticsListAPI({ PageIndex: pages.value.num, pageSize: pages.value.size, Type: comObj.value.type, CVRID: route.query.id || '' })
  if (res?.m == 1 && res?.d?.GetCountSendStatisticsOutList?.length) {
    const result = res.d.GetCountSendStatisticsOutList

    // 分别找出发券最大值和核销的最大值
    result.forEach((item: any) => {
      if (item.SendCount > coupondata.value.sendCouponmaxCountTemple) {
        coupondata.value.sendCouponmaxCountTemple = item.SendCount
      }
      if (item.VeriCount > coupondata.value.VerifyCouponmaxCountTemple) {
        coupondata.value.VerifyCouponmaxCountTemple = item.VeriCount
      }
    })
    list.value = list.value.concat(result)
    list.value.forEach((item: any) => {
      item.sendCouponPercent = dealFloatToPercent(item.SendCount / coupondata.value.sendCouponmaxCountTemple)
      item.verifyCouponPercent = dealFloatToPercent(item.VeriCount / coupondata.value.VerifyCouponmaxCountTemple)
    })
    coupondata.value = { ...res.d, ...coupondata.value }
    pages.value.num += 1
    if (res.d.GetCountSendStatisticsOutList.length < pages.value.size) {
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
const handleSelectAction = (e: any) => {
  comObj.value = e
  actions.value = [
    { text: '每日发券量', type: '1', icon: comObj.value.type === '1' ? 'success' : '' },
    { text: '每月发券量', type: '2', icon: comObj.value.type === '2' ? 'success' : '' },
  ]
  refreshData()
}
const itemClickHandler = (item: any) => {
  // 没有数据的时候不能点击
  if (item.sendCouponPercent == 0 && item.verifyCouponPercent == 0) {
    return
  }
  let startDate = dayjs(item.DateString).format('YYYY-MM-DD 00:00:00')
  let endDate = dayjs(item.DateString).format('YYYY-MM-DD 23:59:59')
  if (comObj.value.type === '2') {
    // 每月的第一天和最后一天
    startDate = dayjs(item.DateString).startOf('month').format('YYYY-MM-DD 00:00:00')
    endDate = dayjs(item.DateString).endOf('month').format('YYYY-MM-DD 23:59:59')
  }
  openNewPage(`${config.local}/m/butler/coupon/statistics/sendCouponStatisticsDetails?id=${coupondata.value.CVRID}&dateStartString=${startDate}&dateEndString=${endDate}`)
}
//把小数处理为百分数 保留两位小数
const dealFloatToPercent = (dealData: any) => {
  if (dealData && dealData != null) {
    if (dealData > 0 && dealData < 1) {
      return dealData.toFixed(4).slice(2, 4) + '.' + dealData.toFixed(4).slice(4, 6)
    } else if (dealData == 1) {
      return '100'
    } else {
      return '0'
    }
  } else {
    return '0'
  }
}
</script>
<style lang="scss" scoped>
.wrap {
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
    border-left: 1px #edeff7 solid;
    padding: 0 15px;
    text-align: center;
    color: #999;
    font-size: 12px;

    .tickt-con_sub {
      color: #ff8500;

      &_inner {
        font-size: 22px;
      }
    }
  }

  .item-count {
    font-size: 12px;
    color: #56b9f2;
    border-left: 1px solid #edeff7;
    padding-left: 12px;
  }
}
</style>
