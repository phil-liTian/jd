<template>
  <div class="wrap">
    <van-cell-group inset>
      <template #title>
        <div v-if="isBatch">请修改发放券数量后点击发券</div>
        <div class="tit_dis" v-else>点击卡片直接单张发放，或<van-button size="small" type="primary" @click="isBatch = true" plain>批量发券</van-button></div>
      </template>
    </van-cell-group>
    <McPullrefresh :showFinishText="list?.length > 0" :on-refresh="refreshData" :on-load-more="loadMoreData">
      <van-cell-group inset>
        <div class="ticket-list" v-if="list?.length">
          <div
            class="ticket-item"
            :class="{
              disabled: item.PutCouponStatus != 1 || item.CouponDisabled || item.OptNumber < 1,
            }"
            v-for="(item, index) in list"
            :key="index"
            @click.stop="handleClickQuanItem(index)"
          >
            <i class="ticket-tag" v-if="item.LastSelected"></i>
            <div class="ticket-infor">
              <div :class="'ticket-icon ' + 'tuan' + item.Type">
                <i class="ticket-tuan"></i>
              </div>
              <div class="ticket-inner">
                <div class="ticket-tit">{{ item.CVRName }}</div>
                <div class="ticket-subtit" v-if="item.SubTitle">
                  {{ item.SubTitle }}
                </div>
                <div class="ticket-time">
                  有效期：<span>{{ item.CVRValidity }}</span>
                </div>
              </div>

              <div class="ticket-count" v-if="item.PutCouponStatus == 1">
                <div class="extra">
                  剩余：<span>{{ item.StoreOverCount }}</span
                  >张
                </div>
                <div class="mc_count clearfixed" v-if="isBatch">
                  <van-stepper :min="0" :max="item.StoreOverCount" v-model="item.OptNumber" theme="round" button-size="18" />
                </div>
              </div>
              <!-- 已发完 -->
              <div class="ticket-count" v-else-if="item.PutCouponStatus == 2">
                <i class="ticketrule-state state2"></i>
              </div>
              <!-- 已过期 -->
              <div class="ticket-count" v-else-if="item.PutCouponStatus == 3">
                <i class="ticketrule-state state1"></i>
              </div>
            </div>
          </div>
        </div>
        <div class="no-data-con" v-if="pages.showPage && list.length < 1">
          <nut-image class="no-data-img" src="https://i1.mallcoo.cn/sp_mall/6br4pe14-4775-4efe-8a42-0216eeec49c9.png"></nut-image>
          <span class="no-data-text">哎呀，暂时没有可以发放的券哦！</span>
        </div>
      </van-cell-group>
    </McPullrefresh>
  </div>
  <div class="fixb_btn" v-if="isBatch">
    <div :class="['button btn2', { disabled: selectData?.length < 1 }]" @click="handlebtmBtns">发券</div>
  </div>
</template>
<script lang="ts" setup>
import { showToast } from 'vant'
const use_Router = useRouter()
const route = useRoute()
const isBatch = ref(false)
const remarksText = ref(route.query.remarksText || '')
const list = ref<any>([])
const pages = ref({ num: 1, size: 10, isOver: false, isLoading: false, showPage: false, LastFreezeCatOptID: getCookie('last_freeze-id') || '', maxSendCouponCount: 50 })
const selectData = computed(() => {
  return list.value
    .filter((item: any) => item.OptNumber > 0)
    .map((item: any) => {
      return { CVRID: item.CVRID, CVRName: item.CVRName, ID: item.ID, MallID: useUserStore().mid, OptNumber: item.OptNumber, PICMID: item.PICMID, SubTitle: item.SubTitle }
    })
})
const handleClickQuanItem = (index: number) => {
  if (isBatch.value || list.value[index].PutCouponStatus != 1) return
  handlebtmBtns()
}
const handlebtmBtns = async () => {
  if (selectData.value?.length < 1) return
  const totalCount = selectData.value.reduce((prev: any, current: any) => {
    return prev + current.OptNumber
  }, 0)
  if (totalCount > pages.value.maxSendCouponCount) {
    showToast(`每次最多发放${pages.value.maxSendCouponCount}张券`)
    return
  }
  const res: any = await getCouponDoFrozenStockAPI({ IsLTQrCode: false, Minutes: 10, OptCouponList: selectData.value, SendRemark: remarksText.value })
  if (res?.m == 1) {
    let { ID, QrString, CouponRecordList } = res.d
    let number = 0
    let title = ''
    let subTitle = ''
    let type = 0

    if (CouponRecordList.length) {
      number = CouponRecordList.reduce((prev, current) => {
        return +current.PutCount + prev
      }, 0)
    }

    if (number == 1) {
      let { CVRName, SubTitle } = selectData.value[0]
      let { Type } = CouponRecordList[0]
      title = CVRName
      subTitle = SubTitle || ''
      type = Type
    }
    setCookie('last_freeze-id', ID)
    let query = `id=${ID}&qrString=${encodeURIComponent(QrString)}&number=${number}&title=${encodeURIComponent(title)}&subtitle=${encodeURIComponent(subTitle)}&couponType=${type}&remarksText=${encodeURIComponent(remarksText.value)}`
    openNewPage(`${config.local}/m/butler/coupon/sendCouponQR?${query}`)
  }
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
const getlist = async () => {
  pages.value.isLoading = true
  const res: any = await getCouponSendRuleListDataAPI({ pageIndex: pages.value.num, pageSize: pages.value.size, LastFreezeCatOptID: pages.value.LastFreezeCatOptID })
  if (res?.m == 1 && res?.d?.CouponList.length) {
    const result = res.d.CouponList
    //投放券状态(1:正常券、2:无库存券、3:过期券)
    result.forEach((item: any) => {
      item.OptNumber = 0
      item.CouponDisabled = !isBatch.value ? false : true
      item.OptNumber = 1
      item.ItemShow = false
    })
    list.value = list.value.concat(result)
    pages.value.num += 1
    if (res.d.CouponList.length < pages.value.size) {
      pages.value.isOver = true
    } else {
      pages.value.isOver = false
    }
    pages.value.isLoading = false
    // pages.value.showPage = false
  }
  pages.value.showPage = true
}
</script>
<style lang="scss" scoped>
.wrap {
  .tit_dis {
    display: flex;
    align-items: center;
  }
  .ticket-list {
    .ticket-item {
      position: relative;
      &.disabled {
        .ticket-tuan {
          filter: grayscale(100%);
        }
      }
      &:not(:first-child) {
        margin-top: 10px;
      }
      .ticket-tag {
        position: absolute;
        left: 0;
        top: 0;
        border: 8px solid;
        border-color: #56b9f2 transparent transparent #56b9f2;
        z-index: 2;
      }
      .ticket-infor {
        position: relative;
        display: flex;
        z-index: 1;
        align-items: center;
        padding: 10px;
        background-color: #fff;
        .ticket-tit {
          font-size: 14px;
          color: #000;
        }
        .ticket-subtit,
        .ticket-time {
          padding-top: 5px;
          font-size: 12px;
          color: #666;
          @include ellipsis(1);
        }
      }
      .ticket-inner {
        flex: 1;
        min-width: 0;
      }
      .ticket-icon {
        margin-right: 10px;
      }
      .ticket-count .extra {
        transform: scale(0.8);
        text-align: right;
        white-space: nowrap;
        font-size: 14px;
        color: #666;
      }
    }
  }
}
</style>
