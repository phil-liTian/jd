<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle"></mc-head>
    <view class="park-body">
      <view class="park-selector park-selector--fixedtop" :style="'top:' + (navigationBarHeight + 12) + 'px'">
        <view v-if="parklist[parkIndex]" class="pickerView" @click.stop="handleShowPicker">
          <view class="pickerView-inner">
            <view class="selected-park">
              {{ parklist[parkIndex].ParkName }}
              <text v-if="!isHideVacancy">(剩余车位{{ remainCount }}个)</text>
            </view>
            <view v-if="parklist.length > 1" class="bottom_arrow"></view>
          </view>
        </view>
        <view v-if="parklist.length" class="feedetail-nav" :data-url="pageLinkConfig.feeDetail" @click="gotoPage">缴费说明</view>
      </view>

      <view class="scan_box">
        <view class="park-scan" @click="scanGetParkFee">
          <view class="park-scan-inner">
            <view class="img"></view>
            <view class="scan-tip">扫一扫</view>
          </view>
        </view>
        <view class="scan-memo">
          <view class="scan-memo-text">扫一扫车辆入场小票二维码</view>
          <view class="scan-memo-text">线上缴停车费</view>
        </view>
        <view class="barcode_box">
          <input
            :class="'barcode_input ' + (showSureBtn ? 'barcode_input--active' : '')"
            :value="barcode"
            cursor-spacing="40"
            enableNative="true"
            type="number"
            placeholder="请输入小票号"
            placeholder-class="barcode_placeholder"
            confirm-type="完成"
            @focus="handleFocusBarcode"
            @input="handleInputBarcode"
            @blur="handleBlurBarcode"
            maxlength="30"
          />
          <view v-if="showSureBtn" :class="'barcode_confirm showBtnAnimate' + (hasBarcode ? ' btnHigh f-bold-600' : ' btnDis')" @click="confirmBarcode">确认</view>
        </view>
      </view>

      <view class="login_group" v-if="!isLogin">
        <text class="label-text">登录即享优惠</text>
        <view data-_ops_data="停车场扫码首页" class="loginBtn btnHigh f-bold-600 right_arrow df-ic" @click="gotoLogin">立即登录</view>
      </view>

      <mc-park-tab-bar :pFixed="showFooter" :parkId="pid" highBtnId="7" @load="parkMenuLoad"></mc-park-tab-bar>
    </view>

    <!-- 轮询弹框 -->
    <mc-park-polling :isShow.sync="isShowPolling" :title="pollingTitle" :current="currentNum" :total="totalNum" @cancel="handleCancelPolling"> </mc-park-polling>

    <!-- 切换车场弹窗 -->
    <mc-park-picker :isShow.sync="pickIsShow" :list="parklist" @cancel="handleCancelPicker" @confirm="handleConfirmPicker"></mc-park-picker>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'

  import parkDefaultMixin from '../utils/mixin'
  import mcParkTabBar from '../components/mc-park-tab-bar/mc-park-tab-bar'
  import mcParkPolling from '../components/mc-park-polling/mc-park-polling'
  import mcParkPicker from '../components/mc-park-picker/mc-park-picker'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        headTitle: '扫码缴费',
        pid: -1,
        parkIndex: 0,
        parkIndex_polling: -1,
        parklist: [],
        isHideVacancy: true,
        remainCount: 0,
        showSureBtn: false,
        hasBarcode: false,
        barcode: '',
        curCount: 1, //当前轮循第几次
        hasFee: false, //是否查费成功
        isSeach: false, //是否正在查费
        firstMessage: '', //查询结果提示信息
        intervalTaskUrl: '', //当前轮询请求task对象
        delayParkIndex: -1, //大于-1表示超时
        start_interval: null, //用来取消定时调用查费的函数
        end_interval: null, //定时判断接口调用是否超过5秒，用来终止释放request
        isShowPolling: false, //是否显示轮循弹窗
        pollingTitle: '', //当前轮循标题，轮循过程中更新展示
        currentNum: 0, //当前轮循第几次，轮循过程中更新展示
        totalNum: 0, //当前轮循总次数，轮循过程中更新展示
        pickIsShow: false,
        oMCOpendID: '',
        showFooter: true,
        isConfirmPicker: false,
      }
    },

    components: {
      mcParkTabBar,
      mcParkPolling,
      mcParkPicker,
    },
    onLoad() {
      const { pid, MCOpendID } = this.$Route.query
      this.pid = pid || 0
      this.oMCOpendID = MCOpendID || ''
      this.getIndexList()
    },
    onShow() {
      this.$store.dispatch('user/addUuidInfo', { busiType: 1 })
    },
    onShareAppMessage() {
      return this.shareData
    },
    onShareTimeline() {
      return {
        title: this.shareData.title || '扫码缴费',
      }
    },
    computed: {
      pageLinkConfig() {
        return {
          feeDetail: `/v/park/home/feeDetails?pid=${this.pid}`,
        }
      },
      ...mapGetters(['mid', 'platform']),
    },
    methods: {
      //获取下拉车场列表
      async getIndexList() {
        const res = await this.$axios({
          url: 'api/park/Park/IndexList',
          data: {
            mallID: this.mid,
          },
        })

        if (res.m === 1) {
          if (!this.$common.isNullOrEmpty(res.d)) {
            const result = res.d
            const index = result.findIndex((item) => item.ID == this.pid)
            if (index !== -1) {
              this.setIndexListData(index, result[index])
            } else {
              const { ID } = result[0]
              this.pid = ID
              this.setIndexListData(0, result[0])
            }
            result.forEach((item) => {
              item.name = item.ParkName
            })
            this.parklist = result
            if (this.openMcOpenID) {
              this.getMcOpendID()
            }
          }
        }
      },
      setIndexListData(index, item) {
        const { IsHideVacancy, RemainCount, MallName } = item
        this.parkIndex = index
        this.parkIndex_polling = index
        this.isHideVacancy = IsHideVacancy
        this.remainCount = RemainCount
        this.headTitle = this.$common.toNullTrim(MallName)
        this.$common.setNavigationBarTitle({
          title: this.headTitle,
        })
        // 动态设置分享数据
        this.shareData = Object.assign({}, this.shareData, {
          title: this.$common.toNullTrim(MallName),
        })
      },
      confirmBarcode() {
        if (this.barcode === '') {
          this.$common.showToast('请输入小票号')
          return
        }
        uni.hideKeyboard()
        this.getPlateInfo(this.barcode)
      },
      handleFocusBarcode() {
        this.showFooter = false
        this.showSureBtn = true
      },
      handleInputBarcode(e) {
        if (e.detail.value != '') {
          this.hasBarcode = true
          this.barcode = e.detail.value
        } else {
          this.hasBarcode = false
          this.barcode = ''
        }
      },
      handleBlurBarcode(e) {
        this.showFooter = true
        if (e.detail.value != '') {
          this.hasBarcode = true
          this.showSureBtn = true
        } else {
          this.hasBarcode = false
          this.showSureBtn = false
        }
      },
      scanGetParkFee() {
        this.$common.scanCode({
          scanType: ['barCode', 'qrCode'],
          success: (result) => {
            this.getPlateInfo(result)
          },
          fail: (err) => {
            console.error(err)
          },
        })
      },
      getPlateInfo(barcode) {
        if (this.parklist.length === 1) {
          this.$common.goRoutePage({
            url: `/v/park/parkFee/feeDetails?pid=${this.parklist[0].ID}&barcode=${barcode}&plate=`,
          })
        } else {
          this.getParkFeeByPolling(barcode)
          this.handleEndPolling()
        }
      },
      resetOptionData() {
        this.start_interval = null
        this.end_interval = null
        this.hasFee = false
        this.isSeach = false
        this.isShowPolling = false
        this.currentNum = 0
        this.totalNum = 0
        this.curCount = 1
        this.delayParkIndex = -1
        this.parkIndex_polling = this.parkIndex
      },
      //轮询查费
      getParkFeeByPolling(barcode) {
        this.start_interval = setInterval(() => {
          if (!this.hasFee && !this.isSeach) {
            if (this.curCount > this.parklist.length) {
              // 有超时的去超时车场，没有超时的去错误页
              if (this.delayParkIndex > -1) {
                const url = `/v/park/parkFee/feeDetails?pid=${this.parklist[this.delayParkIndex].ID}&barcode=${barcode}&plate=`
                this.handleCancelPolling()
                this.$common.goRoutePage({
                  url,
                })
              } else {
                const curParkName = this.parklist[this.parkIndex_polling].ParkName || ''
                this.handleCancelPolling()
                this.gotoParkErrorPage({
                  pid: this.parklist[this.parkIndex].ID,
                  msg: curParkName + '查询结果：' + (this.firstMessage === '' ? '未查询到该车牌的停车信息' : this.firstMessage),
                })
              }
              return
            }
            this.handleStartPolling(barcode)
          }

          if (this.hasFee) {
            const pid = this.parklist[this.parkIndex_polling].ID
            this.handleCancelPolling()
            this.$common.goRoutePage({
              url: `/v/park/parkFee/feeDetails?pid=${pid}&barcode=${barcode}&plate=`,
            })
            return
          }
        }, 100)
      },
      //获取车费信息
      async getParkFee(barcode) {
        this.isSeach = true
        const parkid = this.parklist[this.parkIndex_polling].ID
        const url = 'api/park/ParkFee/GetParkFeeV3'

        this.intervalTaskUrl = url

        const res = await this.$axios({
          url,
          data: {
            MallID: this.mid,
            ParkID: parkid,
            PlateNo: '',
            Barcode: barcode,
          },
        })

        if (res.m === 1) {
          this.hasFee = true
        } else {
          if (res.errMsg?.indexOf('abort') > -1) {
            this.delayParkIndex = this.parkIndex_polling
          }
          this.hasFee = false
          this.parkIndex_polling = (this.parkIndex_polling + 1) % this.parklist.length
        }

        this.curCount++
        this.isSeach = false
      },
      handleStartPolling(barcode) {
        const item = this.parklist[this.parkIndex_polling]

        this.isShowPolling = true
        this.pollingTitle = item.ParkName
        this.currentNum = this.curCount
        this.totalNum = this.parklist.length

        this.getParkFee(barcode)
      },
      handleEndPolling() {
        this.end_interval = setInterval(() => {
          if (this.isSeach) {
            if (this.intervalTaskUrl != '') {
              this.$common.cancelToken({ url: this.intervalTaskUrl })
            }
            clearInterval(this.end_interval)
            this.handleEndPolling()
          }
        }, 5000)
      },
      handleCancelPolling() {
        clearInterval(this.start_interval)
        clearInterval(this.end_interval)
        this.resetOptionData()
      },
      handleShowPicker() {
        if (this.parklist.length <= 1) return
        this.changePickView(!this.pickIsShow)
      },
      changePickView(isShow) {
        this.pickIsShow = isShow
      },
      handleCancelPicker() {
        this.changePickView(false)
      },
      handleConfirmPicker(e) {
        const { pickItem, indexVal } = e.detail
        const { ID, RemainCount, IsHideVacancy } = pickItem

        this.pid = ID
        this.parkIndex = indexVal
        this.parkIndex_polling = indexVal
        this.remainCount = RemainCount
        this.isHideVacancy = IsHideVacancy
        this.isConfirmPicker = true

        this.changePickView(false)
      },
      parkMenuLoad(e) {
        if (this.isConfirmPicker) {
          this.isConfirmPicker = false
          if (e.menus?.length) {
            // 如果没有扫码功能，则直接切换到第一个配置页面
            if (!e.menus.map((item) => item.id).includes(7)) {
              this.$common.goRoutePage({
                url: e.menus[0].url,
                routeType: 'replace',
              })
            }
          }
        }
      },
    },
  }
</script>

<style lang="scss">
  page {
    background: #fff;
    min-height: 100vh;
  }
</style>

<style lang="scss" scoped>
  @import '../assets/css/reset';

  .park-page {
    position: relative;
    min-height: 100vh;
    padding-bottom: calc(100rpx + var(--safe-bottom));
  }

  @keyframes circle-opacity {
    from {
      opacity: 0.3;
      transform: scale(1);
    }
    to {
      opacity: 0;
      transform: scale(1.5);
    }
  }

  .park-selector {
    display: flex;
    justify-content: space-between;
    height: 48rpx;
    padding: 0 32rpx;
    &--fixedtop {
      position: fixed;
      top: 152rpx;
      left: 0;
      width: 100%;
      z-index: 2;
    }
    .pickerView {
      .pickerView-inner {
        display: flex;
        align-items: center;
        height: 48rpx;
        padding-left: 40rpx;
        padding-right: 20rpx;
        font-size: 22rpx;
        color: $level1-font-color;
        background: #fff
          url('data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABAAAAAUCAYAAACEYr13AAAAAXNSR0IArs4c6QAAAnpJREFUOBGNk8trE1EUxjOTiYggMQii0UVV6saVKxEktBuFoEhtTaHaIh2TgHEjWgtSfCBKpSC6cJEEmyaWgiVZCOLCP0BEQa0L7UrcuNBN8AHGJE38fW3vkKa+Lpw5537nO4977h3L17ZyuVxHrVZLAR9oNpsdaAf5gDyxbTsTj8ffYXvLMhZkK5PJXGZ/EXmLlJB5xEdgZ6PR6LEsaw+826FQaDQWiy3Ip+yLK5vNzmBEIQ9S5cEy3KpuwDkCMFkul3eSqJeEDVsMHCMAhxzHifwheDERvocY+wjsotsrAq1CobCpUqm8BzwNoSDwXyudTh+DP03RTp17DON4IpHYrZYUzCDXMsjr4P1ga9CqfD6ZTH4xyYl7Bf7Y5qNzl0ywCNVqNYuKgV1CX0C6kftI65rFf1Az2MWE54xHR8I+IaGrSWSKAkfZH2ZW2w0P/ZriO2yyrPf7/d+Mg+pbZQcCAS9pMBich9cE3mZ47L9jr1MHn+lgs3GEw2G9ga/1ev2kwbi2Iar9gPfGYOy3YH9yMJ5jRJApxBeNRn/Sagpyjmn3AC1QLYLolrwhEtcF9ozj2UWMvnw+v1EJtCBOo/YiT/G9QPaDZeTT4pY2oAZIUnQ43ywtjvEWJgCHRdDiyl6iJKsWc7oF+JEBl2y9aV7gAEA/LZ9dxW4D4JwDEn+Qzpaesuu6c2z0aMY5f6ItxtvKB+cmMrTcoc/7G8WC0MfwZiC4tLfi4VBZVfPMzG198rpGb+EoQhhmOPeUzDiw9RfqQaVag+Vf0YEJoNopurjLvhepkPAR+1G6umM4Rv82gZwkOUPQBMH6wa5x5nET9N+a1kf4667+LeAXQEIdyMdRZwQAAAAASUVORK5CYII=')
          no-repeat 17rpx center;
        background-size: 16rpx 20rpx;
        border-radius: 25rpx;
        box-shadow: 0 2rpx 16rpx 0 rgba(0, 0, 0, 0.06);
      }
      .selected-park {
        padding-right: 8rpx;
      }
    }
    .feedetail-nav {
      width: 128rpx;
      height: 100%;
      border-radius: 25rpx;
      background-color: #fff;
      font-size: 22rpx;
      color: $theme-color;
      text-align: center;
      line-height: 48rpx;
      box-shadow: 0 2rpx 16rpx 0 rgba(0, 0, 0, 0.06);
    }
  }

  .login_group {
    position: absolute;
    bottom: calc(130rpx + var(--safe-bottom));
    left: 32rpx;
    right: 32rpx;
    display: flex;
    justify-content: space-between;
    align-items: center;
    height: 112rpx;
    padding: 0 32rpx;
    background: #fff;
    box-shadow: 0 2rpx 32rpx 0 rgba(0, 0, 0, 0.04);
    border-radius: 16rpx;
    font-size: 28rpx;
    .label-text {
      line-height: 112rpx;
      color: $theme-color;
    }
    .loginBtn {
      width: 194rpx;
      height: 64rpx;
      border-radius: 32rpx;
      text-align: center;
      padding: 0 32rpx;
      &::after {
        border-top: solid 2rpx #fff;
        border-right: solid 2rpx #fff;
      }
    }
  }

  .scan_box {
    position: relative;
    padding-top: 90rpx;

    .park-scan {
      position: relative;
      width: 352rpx;
      height: 352rpx;
      margin: 122rpx auto 0;
      .park-scan-inner {
        display: flex;
        align-items: center;
        justify-content: center;
        flex-direction: column;
        position: relative;
        width: 100%;
        height: 100%;
        background: $btn-bg;
        border-radius: 50%;
        z-index: 2;
        .img {
          width: 96rpx;
          height: 96rpx;
          background: url('data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAGAAAABgCAYAAADimHc4AAAAAXNSR0IArs4c6QAAAqZJREFUeAHtnT9KA1EQh12xsxPR0loRjyApPIKFeBQP4AE8RC5hI97ACB7BRlAsRTBOwEbYtzPk5Tcvfz47d2Z/s/t9bGDzNkk3nU5ft/L/rruue8gfW55oHEZWHZc7NJVtTSypUQIIiJIS9SFABDYai4AoKVEfAkRgo7EIiJIS9SFABDYa2wXuA24tbBINDPY9233AR7A3pc047Nmg0wUPO7O8m6HMnaHiX21isB4DfSvdYuf4biew0PM0qS4TXoJcRNoGBGj5uukIcBFpGxCg5eumI8BFpG1AgJavm44AF5G2AQFavm46AlxE2gYEaPm66QhwEWkbEKDl66YjwEWkbUCAlq+bjgAXkbYBAVq+bjoCXETaBgRo+brpCHARaRtmi/IjZ8TTsi2gO8e7NGVju2sHc7Q0B8SBQAACEIAABCAAAQhAAAIQgAAEIAABCEBgkwnM3g3d32QAjc99GvmMWONjXOvxbyzINPaLAAQ0JtB4PFcAAhoTaDyeKwABjQk0Hs+NWFsB/ncZtD0+pkMAAhCAAAQgAAEIQAACEIAABCAAAQhAYH0I8CE9oUt75OfQ4o8HRnxFHku52oRvzh2ANHfJBFzazncDATyWMgAnpcSSZArm8hAElNmkVBCQgrk8BAFlNikVBKRgLg9BQJlNSgUBKZjLQxBQZpNSQUAK5vIQBJTZLKLiPvmGgEVgLmcgoMwmpfLjTeEK8AjV1bkC6vhV742AaoR1AbwE1fGr3psroBphXQAC6vhV7+0KiPya6rmtbR5UH8r/gHtbZ/78v6ntf3aOip+zPfHOKrIo72XMU78wAS/z7KjaxwSMLHusyi/ksihfAJO2mRuxNNT9gxDQzyVtKwLSUPcPQkA/l7StCEhD3T9odh/w1l+Sbv2Wpq9Q+C+ZaF++MYMc7wAAAABJRU5ErkJggg==')
            no-repeat 0 0;
          background-size: 96rpx 96rpx;
          margin: 0 auto;
        }
        .scan-tip {
          font-size: 36rpx;
          color: #fff;
          line-height: 36rpx;
          text-align: center;
          margin-top: 40rpx;
        }
      }
      &::before,
      &::after {
        content: '';
        position: absolute;
        top: 0%;
        left: 0%;
        width: 100%;
        height: 100%;
        transform: scale(1);
        border-radius: 50%;
        opacity: 0.3;
        background: $btn-bg;
        animation: circle-opacity 2s infinite;
      }
      &::after {
        animation-delay: 0.5s;
      }
    }

    .scan-memo {
      margin-top: 30rpx;
      .scan-memo-text {
        font-size: 28rpx;
        color: $level2-font-color;
        letter-spacing: 2rpx;
        text-align: center;
        line-height: 40rpx;
      }
    }
    .barcode_box {
      width: 686rpx;
      margin: 130rpx auto 0;
      display: flex;
      align-items: center;
      border-radius: 44rpx;
      border: 2rpx solid #eee;
      background-color: #fff;
      line-height: 1;
      padding: 0 12rpx;
    }
    .barcode_input {
      flex: 1;
      min-width: 0;
      height: 88rpx;
      line-height: 88rpx;
      font-size: 32rpx;
      color: #000;
      font-weight: 600;
      padding: 0 32rpx;
      background: none;
      &--active {
        border-color: $theme-color;
      }
    }
    ::v-deep .barcode_placeholder {
      text-align: center;
      font-size: 28rpx;
      color: #ccc;
      line-height: 28px;
      font-weight: normal;
      width: 100%;
    }
    .barcode_confirm {
      width: 128rpx;
      height: 64rpx;
      line-height: 64rpx;
      border-radius: 48rpx;
      text-align: center;
    }
    .showBtnAnimate {
      animation: fadeIn 300ms ease;
    }
    .hideBtnAnimate {
      animation: fadeOut 1500ms ease;
    }
  }
</style>
