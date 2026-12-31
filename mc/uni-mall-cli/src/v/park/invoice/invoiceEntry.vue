<template>
  <view class="invoice-entry" :style="wrapStyle">
    <mc-head :title="headTitle"></mc-head>
    <view class="invoice-entry__body">
      <!-- 固定头部：商场选择器 + Tab -->
      <view class="invoice-entry__fixed-header">
        <!-- 商场选择器 -->
        <view class="invoice-entry__mall-selector" @click="showMallPicker = true">
          <text class="invoice-entry__mall-selector-name">{{ currentMallName || '选择商场' }}</text>
          <text class="uiconfont uicon-arrow invoice-entry__mall-selector-arrow"></text>
        </view>

        <!-- 统一双Tab -->
        <view class="invoice-entry__tab-list">
          <view class="invoice-entry__tab-item" :class="{ 'invoice-entry__tab-item--active': activeName === index + 1 }" v-for="(item, index) in tabList" :key="index" @click="handleClickTab(index)">{{ item.label }}</view>
        </view>
      </view>

      <!-- 商场选择弹窗 -->
      <view class="invoice-entry__mall-picker-mask" v-if="showMallPicker" @click="showMallPicker = false">
        <view class="invoice-entry__mall-picker" @click.stop>
          <view class="invoice-entry__mall-picker-header">
            <text class="invoice-entry__mall-picker-title">选择开票商场</text>
            <text class="uiconfont uicon-close invoice-entry__mall-picker-close" @click="showMallPicker = false"></text>
          </view>
          <scroll-view scroll-y class="invoice-entry__mall-picker-list">
            <view
              v-for="(mall, idx) in mallList"
              :key="idx"
              class="invoice-entry__mall-picker-item"
              :class="{ 'invoice-entry__mall-picker-item--active': mall.MallID == selectedMallID, 'invoice-entry__mall-picker-item--disabled': mall.InvoiceType == 0 }"
              @click="onSelectMall(mall)"
            >
              <text class="invoice-entry__mall-picker-item-name">{{ mall.MallName }}<text v-if="mall.InvoiceType == 0" class="invoice-entry__mall-picker-item-tip">（暂不支持线上开票）</text></text>
              <text class="invoice-entry__mall-picker-item-addr">{{ mall.Address }}</text>
              <view v-if="mall.MallID == selectedMallID" class="invoice-entry__mall-picker-item-check"></view>
            </view>
          </scroll-view>
        </view>
      </view>

      <!-- ========== Tab1 可开票 ========== -->
      <template v-if="activeName === 1">
        <!-- 客服台可开票 -->
        <template v-if="invoiceType !== 1">
          <scroll-view class="invoice-entry__scroll invoice-entry__scroll--tab1" scroll-y :style="'height:' + scrollViewHeight + 'px;'" @scrolltolower="loadMore">
            <view class="invoice-entry__ticket-list">
              <view class="invoice-entry__ticket-item" :class="{ 'invoice-entry__ticket-item--selected cur': selectDataIDs.includes(item.OrderID) }" v-for="(item, index) in state1.list" :key="index">
                <view class="invoice-entry__checkbar checkbar" @click="toggleCheckOne(item)"></view>
                <view class="invoice-entry__ticket-content">
                  <view class="invoice-entry__ticket-header">
                    <view class="invoice-entry__ticket-name">{{ item.ParkName }}</view>
                    <view class="invoice-entry__ticket-status">交易成功</view>
                  </view>
                  <view class="invoice-entry__ticket-body">
                    <view class="invoice-entry__ticket-body-left">
                      <view class="invoice-entry__ticket-body-cell"
                        ><text class="invoice-entry__ticket-label">停车项目</text><text class="invoice-entry__ticket-value">{{ item.MallName || '--' }}</text></view
                      >
                      <view class="invoice-entry__ticket-body-cell"
                        ><text class="invoice-entry__ticket-label">停车时长</text><text class="invoice-entry__ticket-value">{{ convertMinutesToDHM(item.ParkingMinutes) }}</text></view
                      >
                      <view class="invoice-entry__ticket-body-cell"
                        ><text class="invoice-entry__ticket-label">支付时间</text><text class="invoice-entry__ticket-value">{{ item.PayTime }}</text></view
                      >
                    </view>
                    <view class="invoice-entry__ticket-body-right">
                      <view class="invoice-entry__fee-amount">
                        <text class="invoice-entry__fee-unit">¥</text>
                        <text class="invoice-entry__fee-value">{{ convertPriceToYuan(item.NeedPayAmount) }}</text>
                      </view>
                    </view>
                  </view>
                </view>
              </view>
            </view>
            <view class="invoice-entry__loading-end" v-if="state1.isOver && state1.list.length">以上都是全部</view>
            <view class="invoice-entry__loading-text" v-else-if="state1.isLoading">加载中...</view>
            <view v-if="!state1.isLoading && state1.isOver && !state1.list.length" class="invoice-entry__nodata">
              <image class="invoice-entry__nodata-img" src="/@sources_i1/mc/6476ta30-a78d-444f-a531-ff2dfe9d2274.png"></image>
              <view class="invoice-entry__nodata-text">暂无记录</view>
            </view>
          </scroll-view>
        </template>
        <!-- 在线开票可开票 -->
        <template v-else>
          <scroll-view class="invoice-entry__scroll invoice-entry__scroll--tab1" scroll-y :style="'height:' + scrollViewHeight + 'px;'" @scrolltolower="loadMore">
            <view class="invoice-entry__online-list">
              <view v-for="(item, index) in state1.list" :key="index" :class="'invoice-entry__order-item ' + (item.disabled ? 'disabled' : '') + ' ' + (item.isChecked ? 'active' : '')" @click="checkOne" :data-id="item.OrderID">
                <view class="checkbar bar"></view>
                <view class="invoice-entry__order-title">
                  <view class="invoice-entry__plate" v-if="item.PlateNo != ''"
                    ><text>{{ item.PlateNo | getPlateNoSplite(0) }}</text> <text class="black_point df-ic">·</text><text>{{ item.PlateNo | getPlateNoSplite(1) }}</text></view
                  >
                  <view v-else class="invoice-entry__plate">{{ item.Barcode }}</view>
                  <text class="invoice-entry__order-state" v-if="item.ParkOrderStatus == 3"></text>
                </view>
                <view class="invoice-entry__order-content">
                  <view class="invoice-entry__order-content-l">
                    <view class="content_l_block"
                      ><text class="tit font12">停车项目</text><text class="con font12">{{ item.MallName || '--' }}</text></view
                    >
                    <view class="content_l_block"
                      ><text class="tit font12">停车场</text><text class="con font12">{{ item.ParkName || '--' }}</text></view
                    >
                    <view class="content_l_block"
                      ><text class="tit font12">停车时长</text><text class="con font12">{{ item.ParkingMinutes }}分钟</text></view
                    >
                    <view class="content_l_block"
                      ><text class="tit font12">支付时间</text><text class="con font12">{{ item.PayTime }}</text></view
                    >
                  </view>
                  <view class="invoice-entry__order-content-r">
                    <view class="invoice-entry__price-info"
                      ><text class="price">{{ item.NeedPayAmount }}</text
                      ><text class="yuan font12">元</text></view
                    >
                    <text class="dedu" v-if="item.FreeAmount > 0"></text>
                  </view>
                </view>
              </view>
            </view>
            <view class="invoice-entry__loading-end" v-if="state1.isOver && state1.list.length">以上都是全部</view>
            <view class="invoice-entry__loading-text" v-else-if="state1.isLoading">加载中...</view>
            <view v-if="!state1.isLoading && state1.isOver && !state1.list.length" class="invoice-entry__nodata">
              <image class="invoice-entry__nodata-img" src="/@sources_i1/mc/6476ta30-a78d-444f-a531-ff2dfe9d2274.png"></image>
              <view class="invoice-entry__nodata-text">暂无记录</view>
            </view>
          </scroll-view>
        </template>
      </template>

      <!-- ========== Tab2 已开票 ========== -->
      <template v-if="activeName === 2">
        <!-- 客服台已开票 -->
        <template v-if="invoiceType !== 1">
          <scroll-view class="invoice-entry__scroll" scroll-y :style="'height:' + scrollViewHeight + 'px;'" @scrolltolower="loadMore">
            <view class="invoice-entry__ticket-list">
              <view class="invoice-entry__ticket-item" v-for="(item, index) in state2.list" :key="index" @click="gotoPage" :data-url="'/v/park/invoice/csdDetails?orderNo=' + item.InvoiceOrderNo">
                <view class="invoice-entry__ticket-content">
                  <view class="invoice-entry__ticket-header">
                    <view class="invoice-entry__ticket-name">{{ item.ParkName }}</view>
                    <view class="invoice-entry__ticket-status">已开票</view>
                  </view>
                  <view class="invoice-entry__ticket-body">
                    <view class="invoice-entry__ticket-body-left">
                      <view class="invoice-entry__ticket-body-cell"
                        ><text class="invoice-entry__ticket-label">停车项目</text><text class="invoice-entry__ticket-value">{{ item.MallName || '--' }}</text></view
                      >
                      <view class="invoice-entry__ticket-body-cell"
                        ><text class="invoice-entry__ticket-label">停车时长</text><text class="invoice-entry__ticket-value">{{ convertMinutesToDHM(item.ParkingMinutes) }}</text></view
                      >
                      <view class="invoice-entry__ticket-body-cell"
                        ><text class="invoice-entry__ticket-label">支付时间</text><text class="invoice-entry__ticket-value">{{ item.PayTime }}</text></view
                      >
                    </view>
                    <view class="invoice-entry__ticket-body-right">
                      <view class="invoice-entry__fee-amount">
                        <text class="invoice-entry__fee-unit">¥</text>
                        <text class="invoice-entry__fee-value">{{ convertPriceToYuan(item.NeedPayAmount) }}</text>
                      </view>
                    </view>
                  </view>
                </view>
              </view>
            </view>
            <view class="invoice-entry__loading-end" v-if="state2.isOver && state2.list.length">以上都是全部</view>
            <view class="invoice-entry__loading-text" v-else-if="state2.isLoading">加载中...</view>
            <view v-if="!state2.isLoading && state2.isOver && !state2.list.length" class="invoice-entry__nodata">
              <image class="invoice-entry__nodata-img" src="/@sources_i1/mc/6476ta30-a78d-444f-a531-ff2dfe9d2274.png"></image>
              <view class="invoice-entry__nodata-text">暂无记录</view>
            </view>
          </scroll-view>
        </template>

        <!-- 在线开票已开票 -->
        <template v-else>
          <scroll-view class="invoice-entry__scroll" scroll-y :style="'height:' + scrollViewHeight + 'px;'" @scrolltolower="loadMore">
            <view class="invoice-entry__ticket-list">
              <view class="invoice-entry__ticket-item" v-for="(item, index) in state2.list" :key="index" @click="gotoPage" :data-url="item.detailUrl">
                <view class="invoice-entry__ticket-content">
                  <view class="invoice-entry__ticket-header">
                    <view class="invoice-entry__ticket-name">{{ item.BusinessType_S }}</view>
                    <text :class="'invoice-entry__ticket-status ' + item.filterClass">{{ item.filterStatusText }}</text>
                  </view>
                  <view class="invoice-entry__ticket-body">
                    <view class="invoice-entry__ticket-body-left">
                      <view class="invoice-entry__ticket-body-cell"
                        ><text class="invoice-entry__ticket-label">付款方</text><text class="invoice-entry__ticket-value">{{ item.BuyerTaxName || '--' }}</text></view
                      >
                      <view class="invoice-entry__ticket-body-cell"
                        ><text class="invoice-entry__ticket-label">申请日期</text><text class="invoice-entry__ticket-value">{{ item.CreateTime }}</text></view
                      >
                    </view>
                    <view class="invoice-entry__ticket-body-right">
                      <view class="invoice-entry__fee-amount">
                        <text class="invoice-entry__fee-unit">¥</text>
                        <text class="invoice-entry__fee-value">{{ item.InvoiceAmount_S }}</text>
                      </view>
                    </view>
                  </view>
                </view>
              </view>
            </view>
            <view class="invoice-entry__loading-end" v-if="state2.isOver && state2.list.length">以上都是全部</view>
            <view class="invoice-entry__loading-text" v-else-if="state2.isLoading">加载中...</view>
            <view v-if="!state2.isLoading && state2.isOver && !state2.list.length" class="invoice-entry__nodata">
              <image class="invoice-entry__nodata-img" src="/@sources_i1/mc/6476ta30-a78d-444f-a531-ff2dfe9d2274.png"></image>
              <view class="invoice-entry__nodata-text">暂无记录</view>
            </view>
          </scroll-view>
        </template>
      </template>

      <!-- ========== 底部操作栏（仅可开票tab显示） ========== -->
      <!-- 客服台底部 -->
      <view class="invoice-entry__footer-csd" v-if="activeName === 1 && invoiceType !== 1">
        <view :class="{ 'invoice-entry__footer-csd--selected cur': selectAll }">
          <view class="invoice-entry__footer-csd-checkbar checkbar" @click="toggleCheckAll"></view>
        </view>
        <view class="invoice-entry__footer-csd-content">
          <view class="invoice-entry__footer-csd-all">全选</view>
          <view v-if="selectData.length" class="invoice-entry__footer-csd-desc"
            >已选择<text class="invoice-entry__footer-csd-count">{{ selectData.length }}张</text>发票 共<view class="invoice-entry__footer-csd-amount"
              ><text class="invoice-entry__footer-csd-unit">¥</text><text class="invoice-entry__footer-csd-value">{{ csdTotalAmount }}</text></view
            ></view
          >
        </view>
        <view class="invoice-entry__footer-csd-btn" :class="{ 'invoice-entry__footer-csd-btn--disabled': !selectData.length }" @click="handleCsdApply">申请开票</view>
      </view>

      <!-- 在线开票底部 -->
      <view class="invoice-entry__footer-online" v-if="activeName === 1 && invoiceType === 1">
        <view v-if="isParkInvoice" class="invoice-entry__tip-txt font12 df-ic">不同停车场订单需分别开票</view>
        <view :class="'invoice-entry__footer-online-c ' + (isParkInvoice ? 'fd-rr' : '')">
          <view v-if="!isParkInvoice" :class="'invoice-entry__all-select ' + (isCheckAll ? 'active' : '')" @click="checkAll"><view class="checkbar"></view>全选</view>
          <view class="invoice-entry__btn-group">
            <view class="invoice-entry__total"
              >合计：<text class="price f-bold-600">{{ onlineTotalAmount }}</text
              >元</view
            >
            <view :class="'invoice-entry__sure-btn font16 ' + (btnEnable ? 'btnHG' : '')" @click="confirmApply">确认开票</view>
          </view>
        </view>
      </view>
    </view>

    <mc-modal ref="mcModal"></mc-modal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import parkDefaultMixin from '../utils/mixin'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        headTitle: '申请开票',
        pid: 0,
        initTab: 1,
        invoiceType: 0, // 1=在线开票, 其他=客服台
        // 商场选择器
        showMallPicker: false,
        mallList: [],
        selectedMallID: 0,
        currentMallName: '',
        // 统一双tab
        activeName: 1,
        tabList: [{ label: '可开票' }, { label: '已开票' }],
        // state1=可开票, state2=已开票（两种模式共用结构）
        state1: {
          pageIndex: 1,
          pageSize: 10,
          isLoading: false,
          isOver: false,
          list: [],
        },
        state2: {
          pageIndex: 1,
          pageSize: 10,
          isLoading: false,
          isOver: false,
          list: [],
        },
        // 在线开票特有
        btnEnable: false,
        btnClick: false,
        isCheckAll: false,
        onlineTotalAmount: 0,
        isParkInvoice: false,
        curParkID: 0,
        hasCheckedCount: 0,
        isPark: 0,
        isClickOne: false,
        // 客服台特有
        selectData: [],
      }
    },
    onLoad() {
      const { pid, tab } = this.$Route.query
      this.pid = pid || 0
      this.initTab = tab ? Number(tab) : 1
    },
    onShow() {
      this.getMallList()
    },
    computed: {
      ...mapGetters(['mid', 'uid', 'domain']),
      scrollViewHeight() {
        // 固定头部高度约190rpx，转换为px：190 / 750 * screenWidth
        const screenWidth = uni.getSystemInfoSync().windowWidth
        const fixedHeaderPx = (190 / 750) * screenWidth
        return this.windowScrollHeight - fixedHeaderPx
      },
      selectDataIDs() {
        return this.selectData.map((item) => item.OrderID)
      },
      csdTotalAmount() {
        if (!this.selectData.length) return 0
        const amount = this.selectData.reduce((total, cur) => total + cur.NeedPayAmount, 0)
        return this.$common.priceToYuan(amount)
      },
      selectAll() {
        return this.state1.list.length === this.selectData.length && this.selectData.length > 0
      },
    },
    methods: {
      // ========== 商场选择 ==========
      async getMallList() {
        uni.showLoading({ title: '加载中...', mask: true })
        const res = await this.$axios({
          url: 'api/park/park/GetAllMallList',
          data: {
            MallID: this.mid,
            UUID: await this.$store.dispatch('user/getLightUid'),
          },
        })
        if (res.m === 1 && res.d?.length) {
          this.mallList = res.d.sort((a, b) => (b.InvoiceType || 0) - (a.InvoiceType || 0))
          if (!this.selectedMallID && this.mallList.length > 0) {
            const currentMall = this.mallList.find((item) => item.MallID == this.mid && item.InvoiceType != 0)
            if (currentMall) {
              this.selectedMallID = currentMall.MallID
              this.currentMallName = currentMall.MallName
            } else {
              const firstValid = this.mallList.find((item) => item.InvoiceType != 0)
              if (firstValid) {
                this.selectedMallID = firstValid.MallID
                this.currentMallName = firstValid.MallName
              }
            }
          }
          if (this.selectedMallID) {
            await this.onMallChanged()
          }
        }
        uni.hideLoading()
      },
      onSelectMall(mall) {
        if (mall.InvoiceType == 0) return
        if (mall.MallID == this.selectedMallID) return
        this.selectedMallID = mall.MallID
        this.currentMallName = mall.MallName
        this.showMallPicker = false
        this.onMallChanged()
      },
      async onMallChanged() {
        uni.showLoading({ title: '加载中...', mask: true })
        await this.getInvoiceSet()
        this.resetListData()
        await this.loadCurrentTab()
        uni.hideLoading()
      },

      // ========== InvoiceSet 配置 ==========
      async getInvoiceSet() {
        const res = await this.$axios({
          url: 'api/park/Invoice/InvoiceSet',
          data: {
            MallID: this.selectedMallID,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.invoiceType = res.d.InvoiceType || 0
          this.isPark = res.d.IsParkInvoice || 0
          this.isParkInvoice = this.isPark === 1
        } else {
          this.invoiceType = 0
        }
      },
      resetListData() {
        this.state1 = { pageIndex: 1, pageSize: 10, isLoading: false, isOver: false, list: [] }
        this.state2 = { pageIndex: 1, pageSize: 10, isLoading: false, isOver: false, list: [] }
        this.selectData = []
        this.activeName = this.initTab || 1
        // 重置在线开票特有状态
        this.btnEnable = false
        this.isCheckAll = false
        this.onlineTotalAmount = 0
        this.curParkID = 0
        this.hasCheckedCount = 0
      },

      // ========== Tab切换 ==========
      handleClickTab(index) {
        if (this.activeName === index + 1) return
        this.activeName = index + 1
        this.loadCurrentTab()
      },
      loadMore() {
        this.loadCurrentTab(false)
      },
      async loadCurrentTab(first = true) {
        if (this.invoiceType === 1) {
          if (this.activeName === 1) {
            await this.getOnlineList(first)
          } else {
            await this.getOnlineInvoicedList(first)
          }
        } else {
          await this.getCsdList({ first, state: `state${this.activeName}` })
        }
      },

      // ========== 在线开票 - 可开票（Tab1）==========
      async getOnlineList(first = true) {
        const state = this.state1
        if (first) {
          state.isLoading = false
          state.isOver = false
          state.pageIndex = 1
          state.list = []
        }
        if (state.isOver || state.isLoading) return
        state.isLoading = true

        const res = await this.$axios({
          url: 'api/park/ParkFee/GetListICenter',
          data: {
            MallID: this.selectedMallID,
            IsCheckInvoice: true,
            pageIndex: state.pageIndex,
            pageSize: state.pageSize,
            UUID: await this.$store.dispatch('user/getLightUid'),
          },
        })
        if (res.m === 1) {
          const result = res.d
          if (result?.length) {
            result.forEach((item) => {
              item.FreeAmount = this.$common.priceToYuan(item.ParkingFee - item.NeedPayAmount)
              item.NeedPayAmount = this.$common.priceToYuan(item.NeedPayAmount)
              item.PayTime = item.PayTime ? this.$common.dateFormat(item.PayTime, 'yyyy-MM-dd HH:mm') : ''
              item.isChecked = false
              if (this.isParkInvoice) {
                item.disabled = this.curParkID != 0 && item.ParkID != this.curParkID
              }
            })
            state.list = state.pageIndex === 1 ? result : state.list.concat(result)
            this.isCheckAll = state.list.every((item) => item.isChecked)
            if (result.length < state.pageSize) {
              state.isOver = true
            } else {
              state.isOver = false
              state.pageIndex++
            }
          } else {
            state.isOver = true
          }
          state.isLoading = false
        } else {
          state.isLoading = false
          this.$common.showToast('加载失败')
        }
      },

      // ========== 在线开票 - 已开票（Tab2）==========
      async getOnlineInvoicedList(first = true) {
        const state = this.state2
        if (first) {
          state.isLoading = false
          state.isOver = false
          state.pageIndex = 1
          state.list = []
        }
        if (state.isLoading || state.isOver) return
        state.isLoading = true

        const res = await this.$axios({
          url: 'api/invoicecenter/InvoiceOrder/QueryInvoiceOrderList',
          data: {
            MallID: this.selectedMallID,
            PageIndex: state.pageIndex,
            PageSize: state.pageSize,
            UID: this.uid || '',
            RefId: await this.$store.dispatch('user/getLightUid'),
          },
        })
        if (res.m === 1) {
          if (res.d?.length) {
            res.d.forEach((item) => {
              item.CreateTime = this.$common.dateFormat(item.CreateTime, 'yyyy-MM-dd HH:mm:ss')
              item.filterClass = this.getInvoiceStatusClass(item.InvoiceStatus)
              item.filterStatusText = this.getInvoiceStatusText(item.InvoiceStatus, item.InvoiceStatus_S)
              item.detailUrl = this.getInvoiceDetailUrl(item)
            })
            state.list = state.list.concat(res.d)
            if (res.d.length < state.pageSize) {
              state.isOver = true
            } else {
              state.isOver = false
              state.pageIndex++
            }
          } else {
            state.isOver = true
          }
          state.isLoading = false
        } else {
          state.isLoading = false
        }
      },
      getInvoiceStatusClass(statusCode) {
        if (statusCode == 1) return 'fc_default'
        if (statusCode == 3) return 's-suc-cor'
        if (statusCode == 2) return 's-check-cor'
        if (statusCode == -3) return 's-fail-cor'
        return ''
      },
      getInvoiceStatusText(statusCode, statusText) {
        if (statusCode == 3) return '已开票'
        return statusText
      },
      getInvoiceDetailUrl(data) {
        if (data.InvoiceStatus == 2 || data.InvoiceStatus == 3 || data.InvoiceStatus == -3) {
          return `/v/invoicecenter/detail?orderno=${data.InvoiceOrderNo}&InvoiceMallId=${this.selectedMallID || this.$store.getters.mid}`
        } else if (data.InvoiceStatus == 1) {
          return `/v/invoicecenter/apply?orderno=${data.InvoiceOrderNo}&InvoiceMallId=${this.selectedMallID || this.$store.getters.mid}`
        }
        return ''
      },

      // ========== 在线开票勾选逻辑 ==========
      checkOne(e) {
        if (this.isClickOne) return
        this.isClickOne = true
        const order = this.state1.list.find((item) => item.OrderID == e.currentTarget.dataset.id)

        if (this.isParkInvoice) {
          if (this.curParkID === 0) {
            this.curParkID = order.ParkID
            this.state1.list.forEach((item) => {
              item.disabled = item.ParkID !== this.curParkID
            })
          }
          if (this.curParkID !== order.ParkID) {
            this.isClickOne = false
            return
          }
        }
        if (order.disabled) {
          this.isClickOne = false
          return
        }

        if (!order.isChecked) {
          this.onlineTotalAmount += order.NeedPayAmount - 0
          this.hasCheckedCount++
        } else {
          this.onlineTotalAmount -= order.NeedPayAmount - 0
          this.hasCheckedCount--
        }
        order.isChecked = !order.isChecked

        if (this.isParkInvoice && this.hasCheckedCount === 0) {
          this.curParkID = 0
          this.state1.list.forEach((item) => {
            item.disabled = false
          })
        }

        let allCheck = order.isChecked
        if (allCheck) {
          allCheck = this.state1.list.filter((item) => !item.isChecked).length === 0
        }
        this.isCheckAll = allCheck
        this.btnEnable = this.onlineTotalAmount > 0
        this.onlineTotalAmount = this.$common.signFigures(this.onlineTotalAmount)
        this.isClickOne = false
      },
      checkAll() {
        if (this.isParkInvoice) return
        let total = 0
        for (let i = 0; i < this.state1.list.length; i++) {
          if (this.state1.list[i].disabled) continue
          this.state1.list[i].isChecked = !this.isCheckAll
          if (!this.isCheckAll) total += this.state1.list[i].NeedPayAmount - 0
        }
        this.isCheckAll = !this.isCheckAll
        this.btnEnable = total > 0
        this.onlineTotalAmount = this.$common.signFigures(total)
      },
      async confirmApply() {
        const orderIds = this.state1.list.filter((item) => item.isChecked).map((item) => item.OrderID)
        if (!orderIds.length || this.btnClick || this.state1.isLoading) return
        this.btnClick = true
        const res = await this.$axios({
          url: 'api/park/Invoice/ApplyIC',
          data: {
            UID: this.uid || 0,
            MallID: this.selectedMallID,
            OrderIDs: orderIds,
            ReturnUrl: `${this.domain}v/park/order/list?mid=${this.mid}&pid=${this.pid}`,
            IsPark: this.isPark,
            PkIds: [this.curParkID],
            UUID: await this.$store.dispatch('user/getLightUid'),
          },
        })
        this.btnClick = false
        if (res.m) {
          if (res.m === 1) {
            if (!this.$common.isNullOrEmpty(res.d)) {
              const result = res.d
              if (!this.$common.isNullOrEmpty(result.ReturnUrl)) {
                this.$common.goRoutePage({ url: result.ReturnUrl })
              } else if (!this.$common.isNullOrEmpty(result.InvoiceOrderNo)) {
                this.$common.goRoutePage({ url: `/v/invoicecenter/apply?orderno=${result.InvoiceOrderNo}` })
              }
            }
          } else {
            this.$showModal({ title: '开票申请失败', content: res.e || '', showCancel: false })
          }
        } else {
          this.$common.showToast('开票失败')
        }
      },

      // ========== 客服台模式 ==========
      async getCsdList({ first, state }) {
        if (first) {
          this[state].isLoading = false
          this[state].isOver = false
          this[state].pageIndex = 1
          this[state].list = []
        }
        if (this[state].isLoading || this[state].isOver) return
        this[state].isLoading = true

        const isCheckInvoice = state === 'state2'
        const res = await this.$axios({
          url: 'api/park/ParkFee/InvoiceList',
          data: {
            MallID: this.selectedMallID,
            IsCheckInvoice: isCheckInvoice,
            pageIndex: this[state].pageIndex,
            pageSize: this[state].pageSize,
            UUID: await this.$store.dispatch('user/getLightUid'),
          },
        })
        if (res.m === 1) {
          const result = res.d || []
          if (result?.length) {
            this[state].list = this[state].pageIndex === 1 ? result : this[state].list.concat(result)
            if (result.length < this[state].pageSize) {
              this[state].isOver = true
            } else {
              this[state].isOver = false
              this[state].pageIndex++
            }
          } else {
            this[state].isOver = true
          }
          this[state].isLoading = false
        } else {
          this[state].isLoading = false
          this.$common.showToast('加载失败')
        }
      },
      toggleCheckOne(curItem) {
        const index = this.selectData.findIndex((item) => item.OrderID === curItem.OrderID)
        if (index !== -1) {
          this.selectData.splice(index, 1)
        } else {
          this.selectData.push(curItem)
        }
      },
      toggleCheckAll() {
        if (this.selectAll) {
          this.selectData = []
        } else {
          this.selectData = JSON.parse(JSON.stringify(this.state1.list))
        }
      },
      async handleCsdApply() {
        if (!this.selectDataIDs.length) return
        uni.showLoading({ title: '申请中...', mask: true })
        const res = await this.$axios({
          url: 'api/park/Invoice/Apply',
          data: {
            MallID: this.selectedMallID,
            OrderIDs: this.selectDataIDs,
            UUID: await this.$store.dispatch('user/getLightUid'),
          },
        })
        if (res?.m === 1) {
          if (!res.d) return
          this.$common.goRoutePage({ url: `/v/park/invoice/csdDetails?id=${res.d.ID}` })
        } else {
          this.gotoParkErrorPage({ pid: this.pid, msg: res?.e || '车场暂不支持申领发票' })
        }
        uni.hideLoading()
      },

      // ========== 工具方法 ==========
      convertMinutesToDHM(minutes) {
        const days = Math.floor(minutes / 1440)
        const hours = Math.floor((minutes % 1440) / 60)
        const remainingMinutes = minutes % 60
        let str = ''
        if (days > 0) str += `${days}天`
        if (hours > 0 || days > 0) str += `${hours}小时`
        if (remainingMinutes > 0 || hours > 0 || days > 0) str += `${remainingMinutes}分钟`
        return str || '0分钟'
      },
      convertPriceToYuan(value) {
        if (value === undefined) return ''
        return this.$common.priceToYuan(value)
      },
    },
  }
</script>

<style>
  page {
    background: #f4f4f4;
    min-height: 100vh;
  }
</style>

<style lang="scss" scoped>
  @import '../assets/css/reset';

  .invoice-entry__body {
    padding-top: 190rpx;
  }

  // ========== 固定头部 ==========
  .invoice-entry__fixed-header {
    position: fixed;
    top: 0;
    left: 0;
    right: 0;
    z-index: 10;
    background: #f4f4f4;
  }

  // ========== 商场选择器 ==========
  .invoice-entry__mall-selector {
    display: inline-flex;
    align-items: center;
    height: 72rpx;
    padding: 0 24rpx;
    margin: 16rpx 0 16rpx 32rpx;
    background: #e4e4e6;
    border-radius: 36rpx;
    .invoice-entry__mall-selector-name {
      font-size: 28rpx;
      color: #191919;
      font-weight: 400;
      max-width: 220rpx;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }
    .invoice-entry__mall-selector-arrow {
      font-size: 20rpx;
      color: rgba(0, 0, 0, 0.3);
      margin-left: 8rpx;
      transform: rotate(270deg);
    }
  }

  // ========== 商场弹窗 ==========
  .invoice-entry__mall-picker-mask {
    position: fixed;
    top: 0;
    left: 0;
    right: 0;
    bottom: 0;
    z-index: 999;
    background: rgba(0, 0, 0, 0.5);
    display: flex;
    align-items: flex-end;
  }
  .invoice-entry__mall-picker {
    width: 100%;
    max-height: 70vh;
    background: #fff;
    border-radius: 24rpx 24rpx 0 0;
    .invoice-entry__mall-picker-header {
      display: flex;
      align-items: center;
      justify-content: center;
      position: relative;
      padding: 44rpx 32rpx;
    }
    .invoice-entry__mall-picker-title {
      font-size: 30rpx;
      color: #191919;
      font-weight: 500;
    }
    .invoice-entry__mall-picker-close {
      position: absolute;
      right: 32rpx;
      top: 50%;
      transform: translateY(-50%);
      font-size: 36rpx;
      color: #999;
    }
    .invoice-entry__mall-picker-list {
      max-height: 60vh;
      padding: 0 32rpx 32rpx;
    }
    .invoice-entry__mall-picker-item {
      position: relative;
      padding: 28rpx 32rpx;
      border: 2rpx solid #ececec;
      border-radius: 16rpx;
      margin-bottom: 24rpx;
      &.invoice-entry__mall-picker-item--active {
        background: rgba(245, 166, 35, 0.1);
        border-color: #f5a623;
      }
    }
    .invoice-entry__mall-picker-item-check {
      position: absolute;
      right: 0;
      bottom: 0;
      width: 36rpx;
      height: 36rpx;
      border-radius: 16rpx 0 16rpx 0;
      background: #f5a623;
      &::after {
        content: '';
        position: absolute;
        left: 12rpx;
        top: 6rpx;
        width: 10rpx;
        height: 18rpx;
        border: solid #fff;
        border-width: 0 4rpx 4rpx 0;
        transform: rotate(45deg);
      }
    }
    .invoice-entry__mall-picker-item-name {
      display: block;
      font-size: 32rpx;
      color: #191919;
      font-weight: 500;
      line-height: 46rpx;
    }
    .invoice-entry__mall-picker-item-addr {
      display: block;
      font-size: 22rpx;
      color: #999;
      margin-top: 4rpx;
    }
    .invoice-entry__mall-picker-item-tip {
      font-size: 24rpx;
      color: #999;
    }
    .invoice-entry__mall-picker-item--disabled {
      opacity: 0.5;
      pointer-events: none;
      .invoice-entry__mall-picker-item-name {
        color: #999;
      }
    }
  }

  // ========== Tab ==========
  .invoice-entry__tab-list {
    background: #f8f8f8;
    border-bottom: 1px solid #ececec;
    .invoice-entry__tab-item {
      position: relative;
      display: inline-block;
      font-size: 28rpx;
      color: #999;
      padding: 44rpx 4rpx 12rpx;
      margin: 0 20rpx;
      line-height: 1;
      &.invoice-entry__tab-item--active {
        font-weight: 500;
        color: #444;
        &::after {
          content: '';
          position: absolute;
          left: 0;
          bottom: 0;
          width: 100%;
          height: 4rpx;
          background: #444;
        }
      }
    }
  }

  // ========== 客服台列表 ==========
  .invoice-entry__scroll {
    padding-top: 25rpx;
    overscroll-behavior: none;
    &.invoice-entry__scroll--tab1 {
      padding-bottom: calc(var(--safe-bottom) + 112rpx);
    }
  }
  .invoice-entry__ticket-list {
    padding: 0 24rpx;
  }
  .invoice-entry__ticket-item {
    display: flex;
    align-items: center;
    margin-bottom: 32rpx;
  }
  .invoice-entry__checkbar {
    width: 48rpx;
    height: 48rpx;
    line-height: 48rpx;
    margin-right: 26rpx;
    border-radius: 50%;
  }
  .cur .checkbar {
    border-color: $theme-color;
    background-color: $theme-color;
    text-align: center;
    &:before {
      content: '\e604';
      display: inline-block;
      vertical-align: top;
      font-family: 'uiconfont';
      font-size: 24rpx;
      color: #fff;
    }
  }
  .invoice-entry__ticket-content {
    flex: 1;
    min-width: 0;
    background-color: #fff;
    border-radius: 16rpx;
  }
  .invoice-entry__ticket-header {
    display: flex;
    justify-content: space-between;
    padding: 24rpx 0;
    margin: 0 24rpx;
    border-bottom: 2rpx solid #ececec;
    .invoice-entry__ticket-name {
      flex: 1;
      min-width: 0;
      font-size: 28rpx;
      color: #191919;
      font-weight: 500;
      margin-right: 20rpx;
      text-overflow: ellipsis;
      overflow: hidden;
      white-space: nowrap;
    }
    .invoice-entry__ticket-status {
      font-size: 22rpx;
      color: #6b6b6b;
      background: #f8f8f8;
      border-radius: 8rpx;
      padding: 5rpx 10rpx;
      font-weight: 500;
    }
  }
  .invoice-entry__ticket-body {
    display: flex;
    justify-content: space-between;
    padding: 32rpx 24rpx;
    .invoice-entry__ticket-body-left {
      .invoice-entry__ticket-body-cell {
        display: flex;
        font-size: 26rpx;
        & + .invoice-entry__ticket-body-cell {
          margin-top: 16rpx;
        }
        .invoice-entry__ticket-label {
          color: #6b6b6b;
          margin-right: 24rpx;
        }
        .invoice-entry__ticket-value {
          flex: 1;
          min-width: 0;
          color: #191919;
        }
      }
    }
    .invoice-entry__ticket-body-right {
      .invoice-entry__fee-amount {
        color: #191919;
        .invoice-entry__fee-unit {
          font-size: 26rpx;
          font-weight: 600;
        }
        .invoice-entry__fee-value {
          font-size: 34rpx;
          font-weight: 700;
        }
      }
    }
  }

  // ========== 客服台底部 ==========
  .invoice-entry__footer-csd {
    position: fixed;
    left: 0;
    bottom: 0;
    width: 100%;
    z-index: 2;
    display: flex;
    align-items: center;
    padding: 16rpx 24rpx calc(16rpx + var(--safe-bottom));
    background-color: #fff;
    .invoice-entry__footer-csd-checkbar {
      width: 48rpx;
      height: 48rpx;
      line-height: 48rpx;
      margin-right: 26rpx;
      border-radius: 50%;
    }
    .invoice-entry__footer-csd-content {
      flex: 1;
      min-width: 0;
      .invoice-entry__footer-csd-all {
        font-size: 26rpx;
        font-weight: 500;
        color: #444;
      }
      .invoice-entry__footer-csd-desc {
        font-size: 24rpx;
        color: #999;
      }
      .invoice-entry__footer-csd-count {
        margin-left: 8rpx;
        font-weight: 500;
        color: #444;
      }
      .invoice-entry__footer-csd-amount {
        display: inline-block;
        color: #444;
        .invoice-entry__footer-csd-unit {
          font-size: 26rpx;
          font-weight: 600;
        }
        .invoice-entry__footer-csd-value {
          font-size: 34rpx;
          font-weight: 700;
        }
      }
    }
    .invoice-entry__footer-csd-btn {
      display: flex;
      align-items: center;
      justify-content: center;
      width: 240rpx;
      height: 80rpx;
      font-size: 32rpx;
      color: #fff;
      background: $btn-bg;
      border-radius: 40rpx;
      &.invoice-entry__footer-csd-btn--disabled {
        background: #ddd;
        color: #fff;
      }
    }
  }

  // ========== 在线开票列表 ==========
  .invoice-entry__online-list {
    padding: 0;
  }
  .invoice-entry__order-item {
    position: relative;
    min-height: 180rpx;
    padding-left: 80rpx;
    border-bottom: 2rpx solid #f1f1f1;
    background: #fff;
    .invoice-entry__order-title {
      display: flex;
      justify-content: space-between;
      align-items: flex-end;
      height: 72rpx;
      .invoice-entry__plate {
        display: flex;
        align-items: center;
        justify-content: center;
        padding: 0 16rpx;
        height: 48rpx;
        background-color: #f8f8f8;
        border-radius: 20rpx 0 20rpx 0;
        font-size: 28rpx;
        color: #000;
      }
      .black_point {
        width: 14rpx;
        text-align: center;
        color: #000;
      }
    }
    .invoice-entry__order-content {
      display: flex;
      align-items: center;
      justify-content: space-between;
      min-height: 104rpx;
      padding: 16rpx 32rpx 16rpx 0;
      .invoice-entry__order-content-l {
        display: flex;
        flex-direction: column;
        justify-content: space-between;
        .content_l_block {
          display: flex;
          .tit {
            width: 4em;
            text-align-last: justify;
            margin-right: 16rpx;
            color: $level2-font-color;
          }
          .con {
            color: $level1-font-color;
          }
          & + .content_l_block {
            margin-top: 14rpx;
          }
        }
      }
      .invoice-entry__order-content-r {
        .price {
          font-size: 44rpx;
          color: $theme-color;
          letter-spacing: 2rpx;
          line-height: 44rpx;
        }
        .yuan {
          color: $level2-font-color;
          margin-left: 4rpx;
        }
      }
    }
  }
  .bar {
    position: absolute;
    top: 31rpx;
    left: 22rpx;
  }
  .disabled {
    opacity: 0.3 !important;
  }

  // ========== 在线开票底部 ==========
  .invoice-entry__footer-online {
    position: fixed;
    left: 0;
    bottom: 0;
    width: 100%;
    padding-bottom: var(--safe-bottom);
    background-color: #fff;
    .invoice-entry__tip-txt {
      height: 64rpx;
      background-color: #fff7d6;
      text-align: center;
      color: #c8924b;
    }
    .invoice-entry__footer-online-c {
      display: flex;
      align-items: center;
      justify-content: space-between;
      height: 112rpx;
      padding: 0 32rpx 0 22rpx;
      &.fd-rr {
        flex-direction: row-reverse;
      }
    }
    .invoice-entry__all-select {
      display: flex;
      align-items: center;
      justify-content: space-between;
      width: 110rpx;
      font-size: 24rpx;
      color: $level2-font-color;
      line-height: 24rpx;
    }
    .invoice-entry__btn-group {
      display: flex;
      align-items: center;
      .invoice-entry__total {
        font-size: 24rpx;
        color: $level2-font-color;
        text-align: right;
        line-height: 24rpx;
        .price {
          margin: 0 6rpx;
          font-size: 44rpx;
          color: $theme-color;
          line-height: 40rpx;
        }
      }
      .invoice-entry__sure-btn {
        display: flex;
        align-items: center;
        justify-content: center;
        margin-left: 16rpx;
        width: 224rpx;
        height: 80rpx;
        border-radius: 44rpx;
        background-color: #ddd;
        color: #fff;
      }
    }
  }

  .invoice-entry__nodata {
    padding-top: 100rpx;
    text-align: center;
    .invoice-entry__nodata-img {
      width: 192rpx;
      height: 192rpx;
    }
    .invoice-entry__nodata-text {
      font-size: 28rpx;
      color: $level2-font-color;
      margin-top: 32rpx;
    }
  }

  .invoice-entry__loading-end {
    padding-top: 26rpx;
    padding-bottom: 46rpx;
    text-align: center;
    font-size: 24rpx;
    color: #999;
  }
  .invoice-entry__loading-text {
    padding-top: 26rpx;
    padding-bottom: 46rpx;
    text-align: center;
    font-size: 24rpx;
    color: #999;
  }

  // ========== 发票状态样式 ==========
  .fc_default {
    color: #999;
  }
  .s-suc-cor {
    color: #52c41a;
  }
  .s-check-cor {
    color: #faad14;
  }
  .s-fail-cor {
    color: #f5222d;
  }
</style>
