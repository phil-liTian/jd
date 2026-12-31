<template>
  <div class="page-body">
    <div class="order-search-control">
      <div class="search-inner" :class="{ 'search-inner-disabled': searchVal == '' }">
        <div class="search-box">
          <input
            class="input"
            type="text"
            v-model.trim="searchVal"
            placeholder="请输入商户名称"
            :focus="autofocus"
            @input="handleInput"
            @blur="handleBlur"
            @focus="handleFocus"
            @confirm="handleSearch"
          />
          <div class="search-clearbtn" :class="{ 'search-clearbtn--hide': !showClearBtn }" @click="handleClearInput">
            <span class="iconfont icon-clear"></span>
          </div>
        </div>
        <button class="search-btn" @click="handleSearch">搜索</button>
      </div>
      <div class="search-bottom">
        <template v-if="canEdit">
          <div v-if="!recheckLoading" class="check-btn" @click="handleReCheck">一键复查</div>
          <div v-else class="check-btn check-btn--loading">
            <div class="loading-icons">
              <div class="loading-icon" v-for="(item, index) in [0, 1, 2, 3, 4, 5, 6, 7]" :key="index">
                <span class="loading-icon-inner"></span>
              </div>
            </div>
            复查中
          </div>
        </template>
        <div class="guide-btn" @click="gotoGuide">使用须知></div>
      </div>
      <div class="search-tabs">
        <div
          class="search-tabs-item"
          :class="{ active: billCheckStatus === item.id }"
          @click="handleClickTabItem(item.id)"
          v-for="(item, index) in tabList"
          :key="index"
        >
          {{ item.name }}
          <template v-if="item.showCount"
            ><div class="search-tabs-item--count">
              {{ item.count }}
            </div></template
          >
        </div>
      </div>
    </div>
    <swiper ref="swiperRef" :style="swiperStyle" @slideChange="onSlideChange">
      <swiper-slide v-for="(item1, index1) in groupData" :key="index1">
        <div
          class="scroll-body"
          :style="swiperStyle"
          v-infinite-scroll="handleReachBottom"
          :infinite-scroll-disabled="item1.loading || item1.isOver"
          infinite-scroll-distance="10"
        >
          <div class="ai-shop-list">
            <div class="search-info">
              <div class="shop-count">
                共<span>{{ item1.totalCount }}</span
                >商户
              </div>
              <div class="filter-btn" @click="handleShowDialog">筛选查询<span class="select-icon"></span></div>
            </div>
            <div class="item" v-for="(item, index) in item1.list" :key="index" @click="gotoSetting(item)">
              <img class="img" :src="item.shopLogo" />
              <div class="content">
                <div class="name">{{ item.shopName }}</div>
                <template v-if="item.openAIIdentify && canEdit">
                  <div class="status status-1" v-if="item.billCheckStatus === 1">
                    待配置
                  </div>
                  <div class="status status-2" v-if="item.billCheckStatus === 2">
                    配置成功
                  </div>
                  <div class="status status-3" v-if="item.billCheckStatus === 3">
                    配置异常
                  </div>
                </template>
                <div class="status status-4" v-else>未开启AI票据识别</div>
              </div>
              <template v-if="item.openAIIdentify && canEdit">
                <div class="link fc_default" v-if="item.billCheckStatus === 1">去配置<span class="arrow-r"></span></div>
                <div v-if="item.billCheckStatus === 2 || item.billCheckStatus === 3" class="link">查看配置<span class="arrow-r"></span></div>
              </template>
            </div>
          </div>
          <div class="loading-text">
            {{ item1.isOver && !item1.list.length ? "暂无数据" : item1.isOver ? "以上为全部" : item1.loading ? "加载中..." : "" }}
          </div>
        </div>
      </swiper-slide>
    </swiper>

    <!-- 固底拍照按钮 -->
    <div id="bottombox" v-if="canEdit" class="fixed-bottom">
      <div class="bill-bottom-btns" @click="handleCamera(0, 0)">
        <button class="bill-bottom-btn bill-bottom-btn--primary font14">
          <span class="iconfont icon-camera2"></span>
          拍照配置
        </button>
      </div>
    </div>

    <!-- 筛选弹窗 -->
    <div @click="handleHideDialog" class="mask" v-if="showDialog" @touchmove.stop.prevent></div>
    <div class="picker-dialog" :class="{ in: showDialog }" @touchmove.stop.prevent>
      <div class="picker-dialog-inner">
        <div class="picker-dialog__header">
          <span class="picker-dialog__title">高级配置筛选</span>
        </div>
        <div class="picker-dialog__body">
          <div class="extra-filter">
            <div class="extra-filter-item" v-for="(item, index) in filterList" :key="index">
              <div class="extra-filter-item-name">{{ item.label }}</div>
              <div class="extra-filter-item-btns">
                <div
                  class="extra-filter-item-btn"
                  @click="handleClickFilterItem(index, 'open')"
                  :class="{
                    'extra-filter-item-btn--active': item.value1 === true,
                  }"
                >
                  已开启
                </div>
                <div
                  class="extra-filter-item-btn"
                  @click="handleClickFilterItem(index, 'close')"
                  :class="{
                    'extra-filter-item-btn--active': item.value1 === false,
                  }"
                >
                  未开启
                </div>
              </div>
            </div>
          </div>
        </div>
        <div class="bill-bottom-btns">
          <button
            class="bill-bottom-btn font14"
            :class="{
              'bill-bottom-btn--primary': isActive,
              'bill-bottom-btn--default': !isActive,
            }"
            @click="handleConfirmDialog"
          >
            确定
          </button>
        </div>
      </div>
    </div>

    <custom-modal ref="cModal">
      <div
        style="
          padding: 16px 18px 23px;
          font-size: 16px;
          color: #999;
          text-align: center;
        "
      >
        请拿出本商户消费票据进行拍照配置，如有疑问请查看
        <span class="fc_default" @click="gotoGuide">使用须知</span>
      </div>
    </custom-modal>

    <custom-modal ref="cModal1">
      <div
        style="
          padding: 16px 10px 23px;
          font-size: 16px;
          color: #999;
          text-align: center;
          white-space: nowrap;
        "
      >
        上次复查时间：<span style="color: #000">{{ lastRecheckTime }}</span>
      </div>
    </custom-modal>

    <!-- 使用须知 -->
    <div v-if="showGuideDialog" class="mask"></div>
    <div v-if="showGuideDialog" class="guide-modal">
      <div class="guide-modal-title">使用须知</div>
      <div class="guide-modal-body">
        <!-- 使用须知内嵌内容 -->
        <div class="guide-main">
          <div>
            1、请使用消费清单、结账单圈店，勿使用外卖单、签购单、翻拍屏幕照片、手写票据等异常票据圈店
          </div>
          <div>
            2、请使用商场名称、商户名称、消费时间、消费金额特征清晰的票据圈店，勿使用多张票据同时拍照圈店
          </div>
          <div>3、建议拍照姿势，票面平行于手机</div>
          <div>4、若票据不清晰或要素缺失，请协调商户更换票据后另行圈店</div>
        </div>
      </div>
      <div class="guide-modal-footer">
        <div class="bill-bottom-btns">
          <div class="bill-bottom-btn bill-bottom-btn--default" @click="cancelGuideModal">
            取消
          </div>
          <div class="bill-bottom-btn marl7" @click="confirmGuideModal">
            已知晓，下一步
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { Swiper, SwiperSlide } from "vue-awesome-swiper"
import CustomModal from "../components/custom-modal"
import { oneClickRecheck, getConfigList, getMallConfig, getOperateRecords, updateOperateRecords } from "@/api/bill"

export default {
  components: {
    "custom-modal": CustomModal,
    Swiper,
    SwiperSlide,
  },
  data() {
    return {
      searchVal: "",
      showClearBtn: false,
      autofocus: false,
      showDialog: false,
      recheckLoading: false,
      billCheckStatus: 0,
      billCheckStatus1: 0,
      queryData: {},
      groupData: [
        {
          pageIndex: 1,
          pageSize: 10,
          loading: false,
          isOver: false,
          totalCount: 0,
          scrollTop: -1,
          list: [],
        },
        {
          pageIndex: 1,
          pageSize: 10,
          loading: false,
          isOver: false,
          totalCount: 0,
          scrollTop: -1,
          list: [],
        },
        {
          pageIndex: 1,
          pageSize: 10,
          loading: false,
          isOver: false,
          totalCount: 0,
          scrollTop: -1,
          list: [],
        },
        {
          pageIndex: 1,
          pageSize: 10,
          loading: false,
          isOver: false,
          totalCount: 0,
          scrollTop: -1,
          list: [],
        },
        {
          pageIndex: 1,
          pageSize: 10,
          loading: false,
          isOver: false,
          totalCount: 0,
          scrollTop: -1,
          list: [],
        },
      ],
      tabList: [
        {
          id: 0,
          name: "全部",
        },
        {
          id: 1,
          name: "待配置",
        },
        {
          id: 2,
          name: "配置成功",
        },
        {
          id: 3,
          name: "配置异常",
          showCount: true,
          count: 0,
        },
        {
          id: 4,
          name: "未开启",
        },
      ],
      filterList: [
        {
          label: "真伪校验",
          key: "billTruthCheck",
          value1: "",
          value2: "",
        },
        {
          label: "商场校验",
          key: "currentMallCheck",
          value1: "",
          value2: "",
        },
        {
          label: "票类型校验",
          key: "billTypeCheck",
          value1: "",
          value2: "",
        },
      ],
      canEdit: false,
      swiperOptions: {
        delay: 300,
        autoplay: false,
        slidesPerView: 1,
        spaceBetween: 0,
        loop: false,
        navigation: null,
      },
      swiperStyle: "",
      lastRecheckTime: "",
      showGuideDialog: false,
    }
  },
  async created() {
    const { mallID, mallId } = this.$route.query
    this.queryData.mallId = mallID || mallId
    this.getList()
    this.getCount()
    this.getOperateRecords()
  },
  computed: {
    isActive() {
      return this.filterList.some(item => item.value1 === true || item.value1 === false)
    },
  },
  methods: {
    onSlideChange() {
      this.billCheckStatus = this.$refs.swiperRef.$swiper.activeIndex
      this.getList()
    },
    getSwiperStyle() {
      this.$nextTick(async () => {
        const res = await this.$common.querySelector("#bottombox")
        this.swiperStyle = `height:${window.innerHeight - res.height}px;`
      })
    },
    handleReachBottom() {
      this.getList(false)
    },
    gotoGuide() {
      this.$common.goRoutePage({
        url: "/m/bill/guide/index",
        query: {
          showRight: true,
          showError: true,
        },
      })
    },
    handleInput(e) {
      if (e.target.value === "") {
        this.showClearBtn = false
      } else {
        this.showClearBtn = true
      }
    },
    handleBlur() {
      if (this.searchVal === "") {
        this.showClearBtn = false
      }
    },
    handleFocus() {
      if (this.searchVal !== "") {
        this.showClearBtn = true
      }
    },
    handleClearInput() {
      this.searchVal = ""
      this.searchData = ""
      this.showClearBtn = false
      this.getList()
    },
    handleSearch() {
      this.getList()
    },
    handleShowDialog() {
      this.showDialog = true
    },
    handleHideDialog() {
      this.showDialog = false
      if (this.filterList.every(item => item.value1 === "") && this.filterList.some(item => item.value2 !== "")) {
        // 特殊场景: 如果用户点击项都为空,且上一次有选中项,关闭弹窗后,重新查询全部数据
        this.filterList.forEach(item => {
          item.value2 = ""
        })
        this.getList()
      } else {
        this.filterList.forEach(item => {
          item.value1 = item.value2
        })
      }
    },
    handleConfirmDialog() {
      this.showDialog = false
      this.filterList.forEach(item => {
        item.value2 = item.value1
      })
      this.getList()
    },
    handleClickFilterItem(index, type) {
      if (type === "open") {
        if (this.filterList[index].value1 !== "" && this.filterList[index].value1 !== false) {
          this.filterList[index].value1 = ""
        } else {
          this.filterList[index].value1 = true
        }
      } else if (type === "close") {
        if (this.filterList[index].value1 !== "" && this.filterList[index].value1 !== true) {
          this.filterList[index].value1 = ""
        } else {
          this.filterList[index].value1 = false
        }
      }
    },
    handleClickTabItem(id) {
      this.billCheckStatus = id
      this.$refs.swiperRef.$swiper.slideTo(id, 0)
      this.getList()
    },
    handleCamera(id, shopId) {
      this.$common.goRoutePage({
        url: "/m/bill/camera/index",
        query: {
          id,
          mallId: this.queryData.mallId,
          shopId,
        },
      })
    },
    handleReCheck() {
      this.getConfigMall()
      this.$refs.cModal1.showModal({
        title: "是否重新发起复查",
        confirmText: "确定复查",
        cancelText: "暂不复查",
        success: async res => {
          if (res.confirm) {
            this.recheckLoading = true
            try {
              const res1 = await oneClickRecheck({
                mallId: this.queryData.mallId,
              })
              this.recheckLoading = false

              if (res1.m === 1 && res1.d && res1.d.bizCode === 1) {
                this.getList()
              } else {
                this.$toast(res1.d?.msg || "操作失败")
              }
            } catch (e) {
              this.recheckLoading = false
            }
          }
        },
      })
    },
    gotoSetting(item) {
      const { openAIIdentify, id, shopId, billCheckStatus, detailUrl } = item
      if (!openAIIdentify || !this.canEdit) return
      if (billCheckStatus === 1) {
        this.$refs.cModal.showModal({
          title: "配置商户",
          confirmText: "拍照配置",
          cancelText: "返回",
          success: res => {
            if (res.confirm) {
              this.handleCamera(id, shopId)
            }
          },
        })
      } else if (billCheckStatus === 2 || billCheckStatus === 3) {
        this.$common.goRoutePage({
          url: detailUrl,
        })
      }
    },
    async getConfigMall() {
      const res = await getMallConfig({
        mallId: this.queryData.mallId,
      })
      if (res.m === 1 && res.d.bizCode === 1 && res.d.data) {
        this.lastRecheckTime = res.d.data.lastRecheckTime || ""
      }
    },
    async getCount() {
      try {
        const res = await getConfigList({
          mallId: this.queryData.mallId,
          pageIndex: 1,
          pageSize: 1,
          shopName: "",
          billCheckStatus: 3,
          openAIIdentify: true,
        })
        if (res.m === 1 && res?.d?.bizCode === 1 && res?.d?.data?.data) {
          this.tabList[3].count = res.d.data.totalCount
        }
      } catch (e) {}
    },
    async getList(first = true) {
      if (first) {
        this.groupData[this.billCheckStatus].isOver = false
        this.groupData[this.billCheckStatus].pageIndex = 1
        this.groupData[this.billCheckStatus].list = []
        this.groupData[this.billCheckStatus].totalCount = 0
        this.groupData[this.billCheckStatus].scrollTop = 0
        window.scrollTo({
          top: 0,
        })
      }

      if (this.groupData[this.billCheckStatus].loading || this.groupData[this.billCheckStatus].isOver) return
      this.groupData[this.billCheckStatus].loading = true

      // 高级筛选
      let filterObj = {}
      this.filterList.forEach(item => {
        if (item.value2 !== "") {
          filterObj[item.key] = item.value2
        }
      })

      if (this.billCheckStatus === 4) {
        filterObj.openAIIdentify = false
      } else if (this.billCheckStatus !== 0) {
        filterObj.openAIIdentify = true
        filterObj.billCheckStatus = this.billCheckStatus
      }

      const res = await getConfigList({
        mallId: this.queryData.mallId,
        pageIndex: this.groupData[this.billCheckStatus].pageIndex,
        pageSize: this.groupData[this.billCheckStatus].pageSize,
        shopName: this.searchVal,
        ...filterObj,
      })

      if (res?.m !== 1009 && res?.d?.data?.showConfig) {
        this.canEdit = true
      } else {
        this.canEdit = false
      }

      if (res.m === 1 && res?.d?.bizCode === 1 && res?.d?.data?.data) {
        this.groupData[this.billCheckStatus].totalCount = res.d.data.totalCount

        if (filterObj.billCheckStatus === 3) {
          this.tabList[3].count = res.d.data.totalCount
        }

        const result = res.d.data.data || []
        result.forEach(item => {
          item.shopLogo = this.$common.getShopLogoImage(item.shopLogo, 100, 100, 1, 100)
          item.detailUrl = `/m/bill/detail/index?id=${item.id}&mallId=${this.queryData.mallId}&shopId=${item.shopId}`
        })
        this.groupData[this.billCheckStatus].list = first ? result : this.groupData[this.billCheckStatus].list.concat(result)
        if (result.length < this.groupData[this.billCheckStatus].pageSize) {
          this.groupData[this.billCheckStatus].isOver = true
        } else {
          this.groupData[this.billCheckStatus].pageIndex++
        }
      } else {
        if (this.groupData[this.billCheckStatus].pageIndex === 1) {
          this.groupData[this.billCheckStatus].isOver = true
        }
      }
      this.groupData[this.billCheckStatus].loading = false
      this.getSwiperStyle()
    },
    confirmGuideModal() {
      this.updateOperateRecords()
    },
    cancelGuideModal() {
      this.showGuideDialog = false
      this.$common.goBack()
    },
    async getOperateRecords() {
      const res = await getOperateRecords({})
      if (res.m === 1 && res.d.bizCode === 1 && !res.d.data) {
        this.showGuideDialog = true
      } else {
        this.showGuideDialog = false
      }
    },
    async updateOperateRecords() {
      const res = await updateOperateRecords({})
      if (res.m === 1 && res.d.bizCode === 1) {
        this.showGuideDialog = false
      }
    },
  },
}
</script>

<style lang="scss" scoped>
.page-body {
  padding-bottom: 120px;
}
.marl7 {
  margin-left: 7px;
}
.scroll-body {
  overflow-y: auto;
}
.order-search-control {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  padding: 12px 16px 0;
  background: $bg_blue;
  z-index: 2;
  .search-inner {
    display: flex;
    align-items: center;
    border-radius: 18px;
    padding: 2px 3px;
    background: #fff;
    border: 1px solid transparent;
    .search-box {
      flex: 1;
      display: flex;
      align-items: center;
      .input {
        flex: 1;
        font-size: 13px;
        padding: 0 6px;
        border: 0;
      }
      .search-clearbtn {
        padding: 2px 6px 2px 4px;
        &--hide {
          visibility: hidden;
        }
        .iconfont {
          font-size: 18px;
          color: rgba(#000, 0.2);
        }
      }
    }
    .search-btn {
      border-radius: 18px;
      width: 55px;
      height: 27px;
      line-height: 27px;
      text-align: center;
      font-size: 12px;
      color: #fff;
      background: $bg_blue;
    }
    &-disabled {
      .search-btn {
        background: #d8d8d8;
      }
    }
  }
}

.search-info {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 10px 0;
  .shop-count {
    position: relative;
    padding-left: 11px;
    font-size: 12px;
    color: #000;
    font-weight: 500;
    &::after {
      content: "";
      position: absolute;
      top: 50%;
      transform: translateY(-50%);
      left: 0;
      width: 4px;
      height: 10px;
      background: $bg_blue;
      border-radius: 4px;
    }
  }
  .filter-btn {
    position: relative;
    display: flex;
    align-items: center;
    justify-content: center;
    margin-left: auto;
    font-size: 12px;
    color: #999;
    padding: 3px 0;
    .select-icon {
      width: 0;
      height: 0;
      border: 4px solid;
      border-color: #999 transparent transparent;
      margin-left: 4px;
      margin-top: 4px;
    }
  }
}

.search-bottom {
  display: flex;
  align-items: center;
  margin-top: 9px;
  margin-bottom: 8px;
  .check-btn {
    width: 68px;
    height: 22px;
    border-radius: 14px;
    background: #67c23a;
    border-radius: 14px;
    font-size: 12px;
    font-weight: bold;
    color: #fff;
    display: flex;
    align-items: center;
    justify-content: center;
  }
  .guide-btn {
    margin-left: auto;
    display: flex;
    align-items: center;
    font-size: 12px;
    color: #fff;
    font-weight: 500;
    padding: 3px 0;
  }
}

.search-tabs {
  white-space: nowrap;
  .search-tabs-item {
    display: inline-flex;
    align-items: center;
    position: relative;
    font-size: 14px;
    color: #fff;
    margin-right: 20px;
    padding: 8px 0;
    .search-tabs-item--count {
      display: inline-block;
      border-radius: 6px;
      color: #fff;
      font-size: 9px;
      font-weight: 600;
      background: #f56c6c;
      padding: 2px 3px;
      min-width: 16px;
      text-align: center;
      margin-left: 2px;
    }
    &.active {
      font-weight: bold;
      &::after {
        content: "";
        position: absolute;
        bottom: 0;
        left: 50%;
        transform: translateX(-50%);
        width: 12px;
        height: 3px;
        background: #ffffff;
      }
    }
  }
}

.picker-dialog {
  position: fixed;
  bottom: 0;
  left: 0;
  width: 100%;
  z-index: 100;
  background: #fff;
  border-radius: 8px 8px 0 0;
  overflow: hidden;
  transform: translate3d(0, 100%, 0);
  transition: transform 0.3s ease-out;
  &.in {
    transform: translate3d(0, 0, 0);
    transition: transform 0.3s ease-in-out;
  }
  &__header {
    padding: 20px 0 16px;
    text-align: center;
  }
  &__title {
    font-size: 16px;
  }
  &__body {
    max-height: 50vh;
    -webkit-overflow-scrolling: touch;
  }
}

.ai-shop-list {
  margin-top: 113px;
  padding: 0 16px;
  .item {
    background: #fff;
    border-radius: 8px;
    box-shadow: 0px 0px 20px 0px rgba(204, 204, 204, 0.3);
    display: flex;
    align-items: center;
    padding: 14px 13px;
    & + .item {
      margin-top: 10px;
    }
    .img {
      width: 40px;
      height: 40px;
      border-radius: 4px;
      margin-right: 10px;
    }
    .content {
      .name {
        font-size: 16px;
        color: #333;
      }
      .status {
        margin-top: 5px;
        &-1 {
          color: #38adff;
        }
        &-2 {
          color: #67c23a;
        }
        &-3 {
          color: #f56c6c;
        }
        &-4 {
          color: #999;
        }
      }
    }
    .link {
      margin-left: auto;
      font-size: 12px;
      color: #999;
      .arrow-r {
        display: inline-block;
        @include arrow("right", #999, 8px, 8px);
      }
    }
  }
}

.icon-camera2 {
  font-size: 18px;
}

.extra-filter {
  padding: 0 16px;
  .extra-filter-item {
    display: flex;
    align-items: center;
    & + .extra-filter-item {
      margin-top: 15px;
    }
    .extra-filter-item-name {
      font-size: 16px;
      color: #606266;
      letter-spacing: 0;
      font-weight: 400;
    }
    .extra-filter-item-btns {
      margin-left: auto;
      .extra-filter-item-btn {
        display: inline-block;
        font-size: 14px;
        color: #606266;
        height: 30px;
        line-height: 30px;
        border-radius: 15px;
        margin-bottom: 12px;
        background: #efefef;
        text-align: center;
        padding: 0 14px;
        &:not(:last-child) {
          margin-right: 10px;
        }
        &--active {
          color: #fff;
          background: $bg_blue;
        }
      }
    }
  }
}

.loading-icons {
  display: inline-block;
  position: relative;
  width: 14px;
  height: 14px;
  margin-right: 4px;
  .loading-icon {
    position: absolute;
    left: 0;
    top: 5px;
    width: 14px;
    height: 4px;
    &-inner {
      position: absolute;
      right: 0;
      top: 50%;
      transform: translateY(-50%);
      border-radius: 50%;
      background: #999;
    }
    @each $i in (1, 2, 3, 4, 5, 6, 7, 8) {
      &:nth-child(#{$i}) {
        transform: rotate(#{($i - 1) * (360 / 8)}deg);
      }
      &:nth-child(#{$i}) {
        .loading-icon-inner {
          animation: load 1.05s linear #{($i - 1) * 0.15 + "s"} infinite;
          @if $i < 6 {
            width: 2px;
            height: 2px;
          } @else {
            width: #{(4 / 8) * $i + "px"};
            height: #{(4 / 8) * $i + "px"};
          }
        }
      }
    }
  }
}

.guide-modal {
  position: fixed;
  left: 0;
  width: 100%;
  bottom: 0;
  background: #fff;
  border-radius: 11px 11px 0 0;
  z-index: 101;
  .guide-modal-title {
    padding: 16px 0;
    font-size: 16px;
    color: #444;
    letter-spacing: 0;
    text-align: center;
    font-weight: 500;
  }
  .guide-modal-body {
    height: 220px;
    overflow-y: auto;
    -webkit-overflow-scrolling: touch;
  }
}

.guide-main {
  padding: 10px 16px 20px;
  font-size: 14px;
  color: #444;
  font-weight: 400;
  line-height: 1.6;
  word-break: break-all;
}
</style>
