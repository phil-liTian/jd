<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle" :backgroundValue="headBg"></mc-head>
    <view id="bindCardBodyId" class="park-body park-body--pb">
      <view class="park-body-inner">
        <view class="addBindcar">
          <view class="hd filling">
            <view class="plate_title">
              <text class="f-bold-600 font20">输入车牌</text>
            </view>
            <view class="plate_group">
              <view class="plate_control">
                <c-mc-platekeyboard ref="plateKB" :pop-up="keyboardPopUp" :plate="dfPlateNo" @input="handleParkKeyboardInput"></c-mc-platekeyboard>
              </view>
              <view class="park_history" v-if="showWxBtn || plateList.length">
                <mc-wxplatebtn v-if="showWxBtn" style="margin-top: 16rpx" @select="handleChooseWxPlate"></mc-wxplatebtn>
                <view v-if="showWxBtn && plateList.length" class="park_history_line"></view>
                <template v-if="plateList.length">
                  <view v-for="(item, index) in plateList" :key="index" class="history_item df-ic" @click.stop="handleClickHistoryItem" :data-plateno="item">
                    {{ item | getPlateNoSplite(0) }}
                    <text class="black_point">·</text>
                    {{ item | getPlateNoSplite(1) }}
                  </view>
                  <view class="history_del" @click="delPlate">
                    <text class="uiconfont uicon-trash"></text>
                  </view>
                </template>
              </view>
            </view>
          </view>
        </view>
      </view>

      <view class="fixb_btn">
        <button @click="bindCar" :class="'btn2' + (isDisabled ? ' disabled' : '')">{{ btnText }}</button>
      </view>
    </view>

    <view class="park-bottom-right-bg"></view>
  </view>
</template>

<script>
  import storage from '@/libs/utils/util/storage'
  import { mapGetters } from 'vuex'
  import parkDefaultMixin from '../utils/mixin'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        headTitle: '添加车辆',
        headBg: 'transparent url(https://i1.mallcoo.cn/sp_mall/6cuejbbe-beb3-4d47-92ca-2264fcc995f2.png) no-repeat top left',
        dfPlateNo: '',
        plateList: [],
        isDisabled: true,
        btnText: '确 认',
        keyboardPopUp: true,
        showWxBtn: false,
        pid: 0,
        parkType: 0,
        isSupportNoPwdPayOptions: false,
      }
    },
    onLoad() {
      const { pid, parkType, isSupportNoPwdPayOptions } = this.$Route.query

      this.pid = pid || 0
      this.parkType = parkType || 0
      this.isSupportNoPwdPayOptions = isSupportNoPwdPayOptions || false

      if (this.platform === 'mp-weixin') {
        this.showWxBtn = true
      }

      this.getHistoryPlate()
    },
    onShow(res) {
      if (!this.isLogin) {
        this.gotoLogin()
      }
    },
    onShareAppMessage() {
      return this.shareData
    },
    onShareTimeline() {
      return {
        title: this.shareData.title || '添加车辆',
      }
    },
    computed: {
      ...mapGetters(['mid', 'lightUid', 'platform']),
    },
    methods: {
      getHistoryPlate() {
        const list = JSON.parse(storage.getCookie('history_plates') || '[]')
        this.plateList = list.slice(1)
        this.dfPlateNo = list.length ? list[0] : '沪'
      },
      handleChooseWxPlate(e) {
        this.dfPlateNo = e.plateNumber
      },
      handleParkKeyboardInput(e) {
        const { plateNo, disabled } = e
        this.plateNo = plateNo
        this.isDisabled = disabled
      },
      async bindCar(e) {
        if (this.isDisabled || this.plateNo == '' || this.plateNo.length < 7 || this.isOpre) return

        this.isOpre = true

        const res = await this.$axios({
          url: 'api/taikooli/Park/AddUserPlateNo',
          data: {
            mallID: this.mid,
            uuid: this.lightUid,
            plateNo: this.plateNo,
            parkType: this.parkType,
            isWXApp: false,
            source: this.platform === 'mp-weixin' ? 0 : 1,
          },
        })

        this.isOpre = false

        if (res.m && res.d) {
          this.$common.goBack()
        } else {
          this.$common.showToast(res.e || '网络异常,请重试')
        }
      },
      handleClickHistoryItem(e) {
        const { plateno } = e.currentTarget.dataset
        this.dfPlateNo = plateno
      },
      delPlate() {
        this.plateList = []
        storage.removeCookie('history_plates')
      },
    },
  }
</script>

<style>
  page {
    position: relative;
    background-color: #fff;
    min-height: 100vh;
  }
</style>

<style lang="scss" scoped>
  @import '../assets/css/reset';
  .fixb_btn {
    z-index: 0;
  }

  .animated {
    animation-duration: 2s;
  }

  .park-body {
    &--pb {
      padding-bottom: calc(var(--safe-bottom) + 128rpx);
    }
  }

  .park-body-inner {
    padding: 16rpx 24rpx;
  }

  .filling {
    box-shadow: 0 0 50rpx 0 rgba(var(--theme-color-rgb), 0.24) !important;
  }

  .addBindcar .hd {
    border-radius: 16rpx;
    box-shadow: 0 4rpx 32rpx 0 rgba(162, 146, 122, 0.16);
    margin-top: 16rpx;
    padding: 48rpx 24rpx;
    background: #fff;
  }

  .plate_title {
    height: 40rpx;
    display: flex;
    justify-content: space-between;

    .f-bold-600 {
      color: #292825;
      letter-spacing: 2rpx;
    }
  }

  .plate_group {
    margin-top: 32rpx;
  }

  .plate_control {
    height: 80rpx;
  }

  .park_history {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    padding-top: 24rpx;
    .park_history_line {
      width: 2rpx;
      height: 36rpx;
      background: #ddd;
      margin: 0 14rpx;
      margin-top: 16rpx;
    }
    .history_item {
      margin-right: 16rpx;
      margin-top: 24rpx;
      padding: 0 16rpx;
      height: 52rpx;
      border-radius: 40rpx;
      font-size: 22rpx;
      background-color: #f1efee;
      color: #292825;
      .black_point {
        width: 14rpx;
        text-align: center;
        color: #292825;
      }
    }
  }

  .history_del {
    width: 48rpx;
    height: 48rpx;
    margin-left: 16rpx;
    margin-top: 26rpx;
    border-radius: 50%;
    @include flexform();
    .uiconfont {
      font-size: 24rpx;
      color: #ddd;
    }
    background-color: #f1efee;
  }

  .fixb_btn {
    background-color: #fdfdfd;
    box-shadow: 0 -20rpx 20rpx 0rpx rgba(0, 0, 0, 0.03);
    padding-bottom: var(--safe-bottom);
    border-radius: 64rpx 64rpx 0 0;
    border: 1px solid rgba(45, 57, 69, 0.04);
    border-bottom: none;
    padding: 16rpx 24rpx calc(16rpx + var(--safe-bottom));
    button.btn2 {
      background: var(theme-color);
    }
  }
</style>
