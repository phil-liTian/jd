<template>
  <view>
    <view :class="'mask ' + (isShowPop ? 'dis_block' : 'dis_none')" catch:touchmove="stopPageScroll" disable-scroll="true"></view>
    <view class="poppay_panel" :style="'bottom:' + bottom">
      <view class="inner">
        <!--标题-->
        <view class="tit font16" catch:touchmove="stopPageScroll" disable-scroll="true"
          >选择场次
          <text class="closebtn" @click="closepal">×</text>
        </view>

        <!--loading-->
        <view v-if="isLoading" class="loadingbox">
          <image src="https://i1.mallcoo.cn/sp_mall/71ucr34b-8619-438d-9dd5-94024c32d9ee.gif" mode="widthFix"></image>
          正在查询场次...
        </view>

        <view v-else class="choose-time">
          <view class="title" catch:touchmove="stopPageScroll" disable-scroll="true">选择时间</view>
          <view class="time-list-layout">
            <view class="time-list">
              <block v-for="(item, index) in sessionList" :key="index">
                <view :class="'time-item ' + (index == activeIndex ? 'active' : '')" @click="selectSessionTime" :data-index="index" :data-date="item.Date">{{ item.Date }}</view>
              </block>
            </view>
          </view>
          <view class="title mt24" catch:touchmove="stopPageScroll" disable-scroll="true">选择场次</view>
          <block v-for="(item, index) in sessionList" :key="index">
            <scroll-view class="session-list" v-if="index == activeIndex" scroll-y>
              <block v-for="(item2, sessionindex) in item.Sessions" :key="sessionindex">
                <view
                  v-if="item2.RemainCount > 0"
                  :class="'session-item ' + (sessionindex == activeSessionIndexList[index] ? 'active' : '')"
                  :data-item="item2"
                  :data-listindex="index"
                  :data-index="sessionindex"
                  :data-id="item2.SessionID"
                  @click="selectSession"
                >
                  <text>{{ item2.StartTime }}-{{ item2.EndTime }}</text>
                  <text>剩余{{ item2.RemainCount }}人</text>
                </view>
                <view v-else class="session-item disabled">
                  <text>{{ item2.StartTime }}-{{ item2.EndTime }}</text>
                  <text>名额已满</text>
                </view>
              </block>
            </scroll-view>
          </block>
        </view>
        <!--按钮-->
        <view class="payment-submit">
          <view class="s_btn_lg" @click="checkCouponSession" v-if="IsSelected">确定</view>
          <view class="s_btn_lg disabled" v-else>确定</view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        isShowPop: false,
        bottom: '-100%',
        sessionList: [],
        //场次列表
        activeIndex: 0,
        //选中的日期索引
        activeSessionIndexList: [],
        //选中的场次索引列表
        sessionDate: '',
        //选中的场次日期
        sessionItem: {},
        //选中的场次
        IsSelected: false,
        //判断是否选中场次
        noRemainCount: true,
        //验证场次是否可用
        groupIndex: '',
        //套餐索引
        couponIndex: '', //券索引
        isLoading: false,
        sessionindex: '',
        customdata: '',
        isShowDiscountMcComfirm: '',
        channelsErrMsg: '',
        isShowChannelsConfirmModal: '',
        id: '',
        k: 0,
        sessionId: '',
      }
    },
    computed: {
      ...mapGetters(['mid', 'domain']),
    },

    props: {
      isShow: {
        type: Boolean,
        default: false,
      },
      ruleId: {
        type: String,
        default: '',
      },
      packageId: {
        type: String,
        default: '',
      },
    },
    watch: {
      isShow: {
        handler(newVal) {
          this.isShowPop = newVal
          this.bottom = !newVal ? '-100%' : '0px'
        },
        immediate: true,
      },
      ruleId: {
        handler(newVal) {
          this.ruleIdnew = newVal
        },
        immediate: true,
      },
      packageId: {
        handler(newVal) {
          this.packageIdnew = newVal
        },
        immediate: true,
      },
    },
    methods: {
      //关闭弹框
      closepal() {
        clearInterval(this.setTimeInterval)
        this.isShowPop = false
        this.bottom = '-100%'
        this.sessionList = []
        this.activeIndex = 0
        this.activeSessionIndexList = []
        this.$emit('closeCB')
      },

      checkSession() {
        const dateIndex = this.activeIndex
        const sessionIndex = this.activeSessionIndexList[dateIndex]
        const session = {
          Date: this.sessionDate,
          session: this.sessionItem,
          groupIndex: this.groupIndex,
          couponIndex: this.couponIndex,
          dateIndex,
          sessionIndex,
        }
        this.$emit('checkSession', {
          detail: session,
        })
        this.closepal()
      },
      async getCouponSessionList(o) {
        this.isLoading = true
        this.id = o.id
        this.packageIdnew = o.packageId
        this.ruleIdnew = o.ruleId
        this.groupIndex = o.groupIndex
        this.couponIndex = o.couponIndex
        this.activeIndex = o.dateIndex
        this.activeSessionIndexList[o.dateIndex] = o.sessionIndex
        const postData = {
          ID: o.id,
          PackageID: o.packageId,
          RuleID: o.ruleId,
          Mallid: this.mid,
        }
        const res = await this.$axios({
          url: `api/giftbag/CouponPackage/CouponSessionList`,
          data: postData,
        })
        if (res.m === 1) {
          this.isLoading = false

          if (res != null || res.d != null) {
            const resultData = res.d
            this.sessionList = resultData
          }
        } else {
          this.$common.showToast(res.e)
          this.isLoading = false
          this.closepal()
        }
      },
      async checkCouponSession() {
        const postData = {
          SessionID: this.sessionId,
          ID: this.id,
          PackageID: this.packageIdnew,
          RuleID: this.ruleIdnew,
          Mallid: this.mid,
        }
        const res = await this.$axios({
          url: `api/giftbag/CouponPackage/CheckCouponSession`,
          data: postData,
        })
        if (res.m === 1) {
          this.checkSession()
        } else {
          this.$common.showToast(res.e)
          const activeIndex = this.activeIndex
          const sessionIndex = this.activeSessionIndexList[activeIndex]
          this.activeSessionIndexList = []
          this.sessionList[activeIndex].Sessions[sessionIndex].RemainCount = 0
        }
      },
      selectSessionTime(e) {
        const index = e.currentTarget.dataset.index
        this.activeIndex = index
        this.activeSessionIndexList = []
        this.IsSelected = false
      },
      selectSession(e) {
        const listIndex = e.currentTarget.dataset.listindex
        const index = e.currentTarget.dataset.index
        const sessionId = e.currentTarget.dataset.id
        const sessionItem = e.currentTarget.dataset.item
        const date = this.sessionList[listIndex].Date

        this.activeSessionIndexList = []
        this.activeSessionIndexList[listIndex] = index
        this.sessionId = sessionId
        this.sessionDate = date
        this.sessionItem = sessionItem
        this.IsSelected = true
      },
    },
  }
</script>
<style scoped lang="scss">
  .dis_none {
    display: none;
  }

  .dis_block {
    display: block;
  }

  .mask {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    z-index: 99;
    background: rgba(0, 0, 0, 0.5);
  }

  .poppay_panel {
    transition: bottom 0.5s ease;
    border-radius: 30rpx 30rpx 0 0;
    background-color: $block-bg-white;
    position: fixed;
    bottom: -100%;
    left: 0;
    right: 0;
    z-index: 100;
    padding-bottom: var(--safe-bottom);

    .tit {
      text-align: center;
      font-size: $h3-font-size;
      line-height: 32rpx;
      color: $level1-font-color;
      position: relative;
      padding: 30rpx 0;
    }

    .closebtn {
      display: block;
      position: absolute;
      top: 16rpx;
      right: 16rpx;
      width: 60rpx;
      line-height: 60rpx;
      text-align: center;
      color: $level2-font-color;
      z-index: 101;
      font-size: 50rpx;
    }

    .loadingbox {
      font-size: $h4-font-size;
      padding: 0 110rpx;
      margin: 144rpx 0;
      text-align: center;

      image {
        width: 64rpx;
        height: 64rpx;
        display: inline-block;
        vertical-align: middle;
        margin-right: 30rpx;
      }
    }

    .paytypes {
      min-height: 400rpx;
      max-height: 740rpx;

      &.disabled {
        opacity: 0.4;
      }

      .paytypes-inner {
        padding: 0 $padlr_normal;
      }
    }
  }

  .choose-time {
    padding: 0 32rpx;

    .title {
      padding: 24rpx 0;
      font-size: $h4-font-size;
      color: $level2-font-color;
    }
    .mt24 {
      margin-top: 24rpx;
    }
    .time-list-layout {
      width: 100%;
      height: 62rpx;
    }

    .time-list {
      display: flex;
      flex-wrap: nowrap;
      overflow-x: scroll;
      height: 62rpx;

      .time-item {
        background: #eee;
        border-radius: 28px;
        padding: 0 24rpx;
        height: 60rpx;
        line-height: 58rpx;
        flex-shrink: 0;
        margin-right: 24rpx;
        border: 1px solid #fff;
        vertical-align: middle;
      }

      .time-item.active {
        background: rgba(245, 166, 35, 0.08);
        border: 1px solid $theme-color;
        color: $theme-color;
      }
    }

    .session-list {
      height: 515rpx;
      .session-item {
        padding: 40rpx 32rpx;
        background: #eee;
        border-radius: 16rpx;
        margin-bottom: 16rpx;
        display: flex;
        justify-content: space-between;
        border: 1px solid $white;
      }
      .session-item.active {
        background: rgba(245, 166, 35, 0.08);
        border: 1px solid $theme-color;
        color: $theme-color;
      }
      .session-item.disabled {
        opacity: 0.4;
      }
    }
  }

  .totalbox {
    text-align: center;
    padding-top: 46rpx;

    .numbox {
      color: $level2-font-color;

      .num-unit {
        font-size: $h3-font-size;
        font-weight: bold;
        color: $level1-font-color;
      }

      .num {
        font-size: 64rpx;
        line-height: 64rpx;
        font-weight: bold;
        color: $level1-font-color;
      }

      .num-dot {
        font-size: $h3-font-size;
        font-weight: bold;
        color: $level1-font-color;
      }
    }

    .countbox {
      padding: 0 $padlr_normal;
      font-size: $h4-font-size;
      line-height: 28rpx;
      color: $level2-font-color;
      margin-top: 24rpx;
    }
  }

  .payment-submit {
    padding: 16rpx $padlr_normal;
  }

  .s_btn_lg {
    line-height: 80rpx;

    &.disabled {
      background: $gray-100;
      overflow: hidden;
      box-shadow: none;
    }
  }

  .wxicon {
    width: 56rpx;
    height: 46rpx;
    vertical-align: middle;
    margin-right: 30rpx;
    background: url('https://i1.mallcoo.cn/sp_mall/68h503c9-c92e-4956-9a50-f4cb98aa51a3.png') no-repeat;
    background-size: 56rpx auto;
  }

  .iconchecker:before {
    color: #8d8d8d;
    font-size: $h2-font-size;
  }

  @keyframes loadbtn {
    0% {
      transform: rotate(0deg);
    }

    100% {
      transform: rotate(360deg);
    }
  }

  .item-status {
    display: flex;
    align-items: center;
    font-weight: bold;
  }

  @keyframes load {
    0% {
      opacity: 0;
    }

    100% {
      opacity: 1;
    }
  }
</style>
