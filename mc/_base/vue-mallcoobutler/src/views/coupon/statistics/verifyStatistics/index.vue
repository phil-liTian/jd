<template>
  <div class="wrap">
    <van-tabs v-model:active="curTab" @click-tab="clickTabHandler">
      <van-tab :title="item.title" :name="item.value" v-for="(item, index) in tabsArr" :key="index"> </van-tab>
    </van-tabs>
    <van-cell-group class="martp12" inset v-if="curTab !== 'verify'">
      <van-search v-model="inputkey" show-action left-icon="" :placeholder="curTab === 'detail' ? '请输入券码查询' : '请输入券名称查询'">
        <template #action>
          <div class="searchbtn" @click="searchHandler"><van-icon name="search" /></div>
        </template>
      </van-search>
    </van-cell-group>
    <McPullrefresh ref="refreshRef" :showFinishText="pages.showList && pages.isOver" :on-refresh="refreshData" :on-load-more="loadMoreData">
      <van-cell-group class="martp12" inset v-if="curTab === 'list' && pages.showList">
        <van-cell enter v-for="(item, index) in list" :key="index">
          <template #title>
            <div :class="'ticket-icon tit_dis ' + 'tuan' + item.Type">
              <i class="ticket-tuan"></i>
              <div class="sub_dis">
                <div>{{ item.Name }}</div>
                <div class="subt">{{ item.SubTitle }}</div>
              </div>
            </div>
          </template>
          <template #right-icon>
            <van-space :size="10">
              <van-button plain size="mini" @click="itemClickHandler(item, 'statislist')" type="primary">统计</van-button>
              <van-button plain size="mini" @click="itemClickHandler(item, 'statisdetail')" type="primary">明细</van-button>
            </van-space>
          </template>
        </van-cell>
      </van-cell-group>
      <van-cell-group inset v-if="curTab !== 'list' && pages.showList" :title="keys" v-for="(item, keys) in list" :key="keys">
        <van-cell center v-for="items in item" :key="items.CVIID" @click="itemClickHandler(items, 'detail')">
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
    </McPullrefresh>
    <van-cell-group class="martp12" inset v-if="pages.showPage && !pages.showList">
      <div class="no-data-con">
        <nut-image class="no-data-img" src="https://i1.mallcoo.cn/sp_mall/6br4pe14-4775-4efe-8a42-0216eeec49c9.png"></nut-image>
        <span class="no-data-text">哎呀，暂时没有数据哦！</span>
      </div>
    </van-cell-group>
    <van-floating-bubble v-if="curTab === 'detail'" axis="xy" magnetic="x" @click="handleFloatBtns">
      <template #default>
        <div class="fixed_hoverbtn">核销记录导出</div>
      </template>
    </van-floating-bubble>
    <van-popup v-model:show="exportPopObj.show" :round="true" class="martp12">
      <van-cell-group inset class="exportpopup">
        <van-row justify="center"> 核销记录导出 </van-row>
        <van-field class="martp12" label-width="60" is-link readonly name="datePicker" placeholder="点击选择日期范围" @click="exportPopObj.showCanlendar = true" v-model="exportPopObj.date" label="时间范围"></van-field>
        <van-field label-width="60" v-model="exportPopObj.email" label="邮箱" placeholder="请填写接收邮箱"></van-field>
        <van-button style="border: 0; font-size: 12px; color: #999" plain>确认导出后，预计会在2小时内发送至填写邮箱 </van-button>
        <van-row justify="center">
          <van-button style="width: 260px" type="primary" @click="exportHanlder" round>确认发送</van-button>
        </van-row>
        <van-row justify="center" class="martp12">
          <van-button style="width: 260px" type="default" @click="exportPopObj.show = false" round>关闭</van-button>
        </van-row>
      </van-cell-group>
    </van-popup>
    <van-calendar :default-date="exportPopObj.defaultDate" :max-date="exportPopObj.maxDate" :min-date="exportPopObj.minDate" type="range" v-model:show="exportPopObj.showCanlendar" @confirm="canlendarConfirm" />
  </div>
</template>
<script lang="ts" setup>
import { showToast, showDialog } from '@nutui/nutui'
import dayjs from 'dayjs'
const use_Router = useRouter()
const route = useRoute()
const refreshRef = ref<any>()
const inputkey = ref('')
const list = ref<any>([])
const pages = ref({ num: 1, size: 20, isOver: false, isLoading: false, showPage: false, showList: false })
const tabsArr = ref([
  { title: '核销明细', value: 'detail' },
  { title: '券列表', value: 'list' },
  { title: '撤销记录', value: 'verify' },
])
const exportPopObj = ref<any>({
  show: false,
  showCanlendar: false,
  date: `${dayjs().startOf('month').format('YYYY-MM-DD')}至${dayjs().endOf('month').format('YYYY-MM-DD')}`,
  datePost: [dayjs().startOf('month').format('YYYY-MM-DD'), dayjs().endOf('month').format('YYYY-MM-DD')],
  email: '',
  minDate: new Date(2010, 0, 1),
  maxDate: dayjs().toDate(),
  defaultDate: [dayjs().startOf('month').toDate(), dayjs().endOf('month').toDate()],
})
const curTab = ref('detail')
onMounted(() => {
  // getlist()
})
async function refreshData() {
  // 实现刷新数据的逻辑
  // 清空列表，重新加载数据
  list.value = curTab.value === 'list' ? [] : {}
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
  const showlistToast = showLoadingToast({
    message: '加载中...',
    forbidClick: true,
  })
  pages.value.isLoading = true
  let res: any = null
  if (curTab.value === 'detail') {
    res = await verifyStatisticsGetVerifyDetalListAPI({ pageIndex: pages.value.num, pageSize: pages.value.size, VCode: inputkey.value })
    res.data = res.d?.GetUseDetailOutList || []
  } else if (curTab.value === 'list') {
    res = await verifyStatisticsGetVerifyStatisticsListAPI({ pageIndex: pages.value.num, pageSize: pages.value.size, Name: inputkey.value })
    res.data = res.d?.GetUseStatisticsOutList || []
  } else {
    res = await verifyStatisticsGetVerifyCancelListAPI({ pageIndex: pages.value.num, pageSize: pages.value.size })
    res.data = res.d?.GetCancelUseOutList || []
  }
  showlistToast.close()
  if (res?.m == 1 && res?.data?.length) {
    const result = res.data
    if (curTab.value === 'detail') {
      result.forEach((item: any) => {
        item.date = dayjs(item.VeriTime).format('YYYY-MM-DD')
        item.time = dayjs(item.VeriTime).format('HH:mm')
        item.SubTitle = item.VCode?.replace(/(.{4})(?!$)/g, '$1 ')
      })
      let newresult = result.reduce((acc: any, item: any) => {
        if (list.value[item.date]?.length > 0) {
          list.value[item.date].push(item)
        } else {
          // 如果对象中还没有这个键，则创建一个空数组
          if (!acc[item.date]) {
            acc[item.date] = []
          }
          // 将当前项推入对应的数组中
          acc[item.date].push(item)
        }
        return acc
      }, {})
      list.value = { ...list.value, ...newresult }
    } else if (curTab.value === 'list') {
      list.value = list.value.concat(result)
    } else {
      result.forEach((item: any) => {
        item.date = dayjs(item.ChangeTime).format('YYYY-MM-DD')
        item.time = dayjs(item.ChangeTime).format('HH:mm')
      })
      let newresult = result.reduce((acc: any, item: any) => {
        if (list.value[item.date]?.length > 0) {
          list.value[item.date].push(item)
        } else {
          // 如果对象中还没有这个键，则创建一个空数组
          if (!acc[item.date]) {
            acc[item.date] = []
          }
          // 将当前项推入对应的数组中
          acc[item.date].push(item)
        }
        return acc
      }, {})
      list.value = { ...list.value, ...newresult }
    }
    pages.value.num += 1
    if (res.data.length < pages.value.size) {
      pages.value.isOver = true
      refreshRef.value.finished = true
    } else {
      pages.value.isOver = false
    }
    pages.value.isLoading = false
    pages.value.showList = true
    pages.value.showPage = true
  } else {
    pages.value.showPage = true
    if (pages.value.num === 1) {
      //第一页且没有数据的时候
      pages.value.showList = false
    } else {
      //后面页数没有数据的时候/或者接口报错的时候后 res.m !=1
      pages.value.showList = true
      pages.value.isOver = true
    }
  }
}
// 搜索
const searchHandler = () => {
  refreshData()
}
//tab 切换
const clickTabHandler = () => {
  refreshRef.value.finished = false
  pages.value = { num: 1, size: 20, isOver: false, isLoading: false, showList: false, showPage: false }

  refreshData()
}
//item点击
const itemClickHandler = (item: any, type: string) => {
  if (type === 'detail') {
    if (curTab.value === 'detail') {
      openNewPage(`${config.local}/m/butler/coupon/statistics/verifyDetails?vcode=${item.VCode}`)
    }
    //核销明细点击item
  } else if (type === 'statislist') {
    //统计列表
    openNewPage(`${config.local}/m/butler/coupon/statistics/verifyCouponStatistics?id=${item.CVRID}`)
  } else if (type === 'statisdetail') {
    //统计明细
    openNewPage(`${config.local}/m/butler/coupon/statistics/vcDetails?id=${item.CVRID}`)
  }
}
//处理导出按钮
const handleFloatBtns = () => {
  exportPopObj.value.show = true
}
//确认导出
const exportHanlder = async () => {
  if (isNullOrEmpty(exportPopObj.value.email)) {
    showToast.fail('请输入接收邮箱')
    return
  }
  const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
  if (!emailRegex.test(exportPopObj.value.email)) {
    showToast.fail('请输入正确的接收邮箱')
    return
  }
  const res: any = await verifyStatisticsGetVerifyDetailExportAPI({
    MallID: useUserStore().mid,
    ShopID: useUserStore().sid,
    OperatorTimeBegin: `${exportPopObj.value.datePost[0]}`,
    OperatorTimeEnd: `${exportPopObj.value.datePost[1]}`,
    Email: exportPopObj.value.email,
  })
  if (res.m === 1) {
    showToast.fail('发送成功')
    exportPopObj.value.show = false
  } else {
    showToast.fail(res?.e || '发送失败，请重试！')
  }
}
//日历选择
const canlendarConfirm = (values: any) => {
  exportPopObj.value.showCanlendar = false
  exportPopObj.value.datePost = [dayjs(values[0]).format('YYYY-MM-DD 00:00:00'), dayjs(values[1]).format('YYYY-MM-DD 23:59:59')]
  exportPopObj.value.date = `${dayjs(values[0]).format('YYYY-MM-DD')}至${dayjs(values[1]).format('YYYY-MM-DD')}`
}
</script>
<style lang="scss" scoped>
.wrap {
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

.fixed_hoverbtn {
  color: #fff;
  text-align: center;
  width: 38px;
  font-size: 12px;
  word-break: break-all;
}

.tickt-con {
  padding: 0 15px;
  text-align: right;
  color: #999;
  font-size: 12px;
}

.exportpopup {
  margin: 24px 0;
  min-width: 320px;
}

.ticket-tuan {
  display: inline-block;
  width: 40px;
  height: 40px;
  background: url('https://i1.mallcoo.cn/sp_mall/69rcn49f-68d1-42d3-a6dc-6b689be4f050.png') 0 0 no-repeat;
  background-size: 40px auto;
}
.tuan1 .ticket-tuan {
  background-position: 0 -50px !important;
} /*代*/
.tuan2 .ticket-tuan {
  background-position: 0 -200px !important;
} /*折*/
.tuan3 .ticket-tuan {
  background-position: 0 -100px !important;
} /*兑*/
.tuan4 .ticket-tuan {
  background-position: 0 -150px !important;
} /*惠*/
.tuan5 .ticket-tuan {
  background-position: 0 -250px !important;
} /*停*/
.tuan6 .ticket-tuan {
  background-position: 0 0 !important;
} /*团*/
.tuan7 .ticket-tuan {
  background-position: 0 -300px !important;
} /*入*/
</style>
