<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" title="物流信息"></mc-head>
    <view :style="wrapStyle">
      <view class="logistics-tips" v-if="list.length > 1">
        <view class="uiconfont uicon-message"></view>
        <text class="text font14">{{ Tips }}</text>
      </view>
      <view class="logistics-list">
        <view v-for="(item, index) in list" :key="index" class="logistics-item">
          <view class="logistics-inner dis_flex" :data-index="index" @tap="toggleShow">
            <view class="logistics-info font14 dis_flex box_flex">
              <view class="name">{{ item.CompanyName }}</view>
              <view>{{ item.ExpressNumber }}</view>
              <view class="copy-btn" :data-number="item.ExpressNumber" @tap.stop="handleCopyNumber"><view class="copy-icon"></view></view>
            </view>
            <view class="arrow-r" v-if="!item.selected"></view>
          </view>
          <view class="logistics-con" v-if="item.selected">
            <block v-if="item.Progress.length > 0">
              <view v-for="(item2, index2) in item.Progress" :key="index2" :class="'logistics-step ' + (item2.IsSign ? 'logistics-step--cur' : '')">
                <view class="con-label">
                  <view class="cur-day font12">{{ item2.CurrentDay }}</view>
                  <view class="cur-time font10">{{ item2.CurrentTime }}</view>
                </view>
                <view class="cut-line"></view>
                <view class="con-desc font12">
                  <mc-richtext :text="item2.ExpressContext"></mc-richtext>
                </view>
              </view>
            </block>
            <block v-else>
              <view class="nodata">
                <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png" class="nodata-pic" mode="widthFix"></image>
                <view class="text">当前暂无物流信息</view>
              </view>
            </block>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        Tips: '此笔订单有多条物流信息',
        list: [],
        orderId: '',
        returnOrderId: '',
        //退款id 查询退款物流时候必填
        selectedID: '',
        expressId: '',
        index2: '',
        wrapStyle: '',
      }
    },
    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      const options = this.$Route.query
      this.orderId = options.orderId
      this.returnOrderId = this.$common.isNullOrEmpty(options.returnOrderId) ? 0 : options.returnOrderId
      this.getData() //this.filterphone();
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},
    methods: {
      async getData() {
        const expressId = this.$common.isNullOrEmpty(this.selectedID) ? 0 : this.selectedID
        const res = await this.$axios({ url: `api/shopping/Express/GetExpressFollowByExpressNumber_New?_mid=${this.$store.getters.mid}&orderId=${this.orderId}&returnOrderId=${this.returnOrderId}&expressId=${expressId}`, data: {} })
        if (res?.m === 1 && res?.d) {
          const Progress = res.d.ExpressFollowList
          const result = res.d.ExpressInfoList
          result.forEach((item) => {
            if (res.d.ExpressInfo.ID == item.ID) {
              item.selected = true
              item.Progress = Progress
              if (Progress.length > 0) {
                Progress[0].IsSign = true
                item.Progress.forEach((item2) => {
                  item2.CurrentDay = this.$common.dateFormat(item2.FollowTime, 'MM-dd')
                  item2.CurrentTime = this.$common.dateFormat(item2.FollowTime, 'HH:mm')
                  item2.ExpressContext = item2.ExpressContext.replace(
                    /\b(([1]\d{10}|([\(（]?0[0-9]{2,3}[）\)]?[-]?)?([2-9][0-9]{6,7})+(\-[0-9]{1,4})?))\b/g,
                    '<a href="tel:$1" style="color:#0099FF;padding:0 4rpx;" data-reply-phone="{{$1}}" bindtap="phoneCall">$1</a>'
                  )
                })
              }
            } else {
              item.selected = false
            }
          })
          this.list = result
        }
      },

      toggleShow(e) {
        const i = e.currentTarget.dataset.index
        if (this.list[i].selected) return
        const list = [...this.list]
        list.forEach((item, index) => {
          if (index == i) {
            item.selected = true
          } else {
            item.selected = false
          }
        })
        this.selectedID = list[i].ID
        this.getData()
      },

      handleCopyNumber(e) {
        const number = e.currentTarget.dataset.number
        uni.setClipboardData({
          data: number,
          showToast: false,
          success: (res) => {
            uni.hideKeyboard()
            this.$common.showToast('已复制运单号：' + number)
          },
        })
      },
      phoneCall: function (e) {
        uni.makePhoneCall({
          phoneNumber: e.currentTarget.dataset.replyPhone,
          success:  ()=> {},
        })
      },
    },
  }
</script>
<style lang="scss" scoped>
  .logistics-tips {
    position: relative;
    padding: 26rpx 16rpx;
    word-break: break-all;
    background: #fff8ee;
    color: $theme-color;
    display: flex;
    .uiconfont {
      margin-right: 16rpx;
      &::before {
        font-size: $h4-font-size;
        color: inherit;
      }
    }
    .text {
      vertical-align: middle;
    }
  }

  .logistics-list {
    padding: 24rpx;
    .logistics-item {
      box-shadow: 0 2px 32px 0 rgba(0, 0, 0, 0.06);
      border-radius: 16rpx;
      background: $block-bg-white;
      &:not(:first-child) {
        margin-top: 16rpx;
      }
    }
    .logistics-inner {
      position: relative;
      padding: 0 24rpx;
      height: 124rpx;
      .name {
        margin-right: 24rpx;
      }
      .arrow-r {
        transform: rotate(135deg);
      }
      .copy-btn {
        padding: 24rpx 24rpx 24rpx 16rpx;
      }
      .copy-icon {
        position: relative;
        width: 28rpx;
        height: 28rpx;
        &::before,
        &::after {
          content: '';
          position: absolute;
          width: 18rpx;
          height: 18rpx;
          border: 2rpx solid #5970a0;
          border-radius: 4rpx;
          background: $block-bg-white;
        }
        &::after {
          bottom: 0;
          left: 0;
        }
        &::before {
          top: 0;
          right: 0;
        }
      }
    }
    .logistics-con {
      position: relative;
      padding: 48rpx 0;
      &::before {
        content: '';
        position: absolute;
        top: 0;
        left: 24rpx;
        right: 24rpx;
        border-top: 2rpx solid #e2e2ed;
      }
    }
    .nodata {
      min-height: 379rpx;
      padding: 80rpx 0 119rpx;
      text-align: center;
      .nodata-pic {
        width: 140rpx;
        height: 0;
      }
      .text {
        color: $gray-300;
        margin-top: 32rpx;
      }
    }
    .logistics-step {
      position: relative;
      display: flex;
      color: $gray-300;
      line-height: 1.5;
      .cut-line {
        position: absolute;
        left: 110rpx;
        top: 0;
        bottom: 0;
        width: 12rpx;
        &::before {
          content: '';
          position: absolute;
          width: 12rpx;
          height: 12rpx;
          border-radius: 100%;
          background: #d8d8d8;
          left: 0;
          top: 10rpx;
        }
      }
      &:not(:last-child) {
        padding-bottom: 48rpx;
        .cut-line {
          &::after {
            content: '';
            position: absolute;
            top: 32rpx;
            bottom: 0;
            width: 2rpx;
            background: #ddd;
            left: 50%;
            transform: translateX(-50%);
          }
        }
      }

      .con-label {
        width: 116rpx;
        padding: 0 24rpx;
        text-align: right;
      }
      &.logistics-step--cur {
        .cut-line {
          &::before {
            background: $btn-bg;
          }
        }
        .cur-day {
          color: $gray-400;
        }
        .cur-time {
          color: $gray-300;
        }
        .con-desc {
          color: $gray-500;
        }
      }
      .con-desc {
        flex: 1;
        min-width: 0;
        padding: 0 32rpx 0 29rpx;
        word-break: break-all;
        line-height: 1.5;
      }
    }
  }
</style>
