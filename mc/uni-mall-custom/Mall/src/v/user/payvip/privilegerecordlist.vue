<template>
  <view>
    <mc-head title="权益记录" backgroundValue="transparent"></mc-head>
    <view class="gl_hd" :style="wrapStyle">
      <view class="storedinner">
        <view id="sectitId" class="sec_tit font14">权益记录<text class="fc_default fr" @tap="gotoPage" :data-url="conponURL">去券包></text></view>

        <scroll-view scroll-y :style="'height:' + scrollViewHeight + 'px;'" v-if="!dataNone">
          <view class="item" v-for="(item, index) in recordList" :key="index">
            <view class="tit">
              <text v-if="item.PrivilegeName != ''" class="font16 ellipsis">{{ item.PrivilegeName }}</text>
              <text v-if="item.Cost > 0" class="font12 ellipsis fr">节省{{ item.Cost }}元</text>
            </view>
            <view>
              <text v-if="item.GrantContent != ''" class="sectit">{{ item.GrantContent }}{{ item.GrantContentExt }}</text>
              <text class="fr f_color999">{{ item.GrandTime }}</text>
            </view>
          </view>
          <view class="loadnew">
            {{ loadmsg }}
          </view>
        </scroll-view>
        <view class="datanone" v-if="dataNone" :style="'top:' + (navigationBarHeight + 40) + 'px'" @touchmove.stop.prevent="preventTouchMove">
          <view class="inner">
            <image src="/@sources_i1/sp_mall/6cf8y4e3-be85-4fa0-8ae6-a730d79be147.png"></image>
            <view class="state font14">空空如也哦...</view>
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
        recordList: [
          { PrivilegeName: '停车券', cos: '4', GrantContent: 'dddd', GrandTime: '2018-7-24 14:15:43' },
          { PrivilegeName: '停车券', cos: '4', GrantContent: 'dddd', GrandTime: '2018-7-24 14:15:43' },
          { PrivilegeName: '停车券', cos: '4', GrantContent: 'dddd', GrandTime: '2018-7-24 14:15:43' },
        ],
        pageIndex: 1,
        pageSize: 15,
        over: false,
        loading: false,
        loadmsg: '',
        dataNone: false,
        conponURL: '',
        scrollViewHeight: this.windowScrollHeight - 44,
        loadEnd: true,
      }
    },
    onReachBottom: function () {
      this.getdata(false)
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: async function (options) {
      this.options = this.$Route.query
      this.conponURL = this.$store.getters.domain + 'a/coupon/' + this.$store.getters.mid
      //this.getdata(true)
    },
    methods: {
      async getdata(first) {
        const loading = this.loading
        if (!this.loadEnd || loading) {
          return
        }
        uni.showLoading({
          mask: true,
          title: '加载中...',
        })
        this.loading = true // 加载中
        const postData = {
          MallID: this.$store.getters.mid,
          PageIndex: this.pageIndex,
          PageSize: this.pageSize,
        }
        const res = await this.$axios({
          url: `a/vip/API/MemberPlus/GetPrivilegeRecordList`,
          data: postData,
        })
        if (res.m === 1) {
          this.loading = false
          const result = res.d
          uni.hideLoading()
          if (result?.length) {
            this.pageIndex += 1
            if (result.length < this.pageSize) {
              this.loadEnd = false
              this.loadmsg = '以上为全部'
            }
            this.recordList = this.recordList.concat(result)
          } else {
            let loadmsg
            let dataNone = false
            if (first) {
              loadmsg = ''
              dataNone = true
            } else {
              loadmsg = '以上为全部'
            }
            this.loadEnd = false
            this.loadmsg = loadmsg
            this.dataNone = dataNone
          }
        }
      },
    },
  }
</script>
<style>
  page {
    background: #f7f7f7 !important;
  }
</style>
<style lang="scss">
  @import './assets/common';
  .gl_hd {
    height: 380rpx;
  }
  .sec_tit {
    background: transparent;
    margin-bottom: 32rpx;
  }
  .listitem {
    height: 1083rpx;
    background: #f7f7f7;
  }

  .item {
    border-radius: 16rpx;
    background: #fff;
    padding: 24rpx 32rpx 28rpx;
    margin: 0 32rpx 16rpx 32rpx;
    .tit {
      color: #444444;
      margin-bottom: 12rpx;
      font-size: 32rpx;
    }
    .sectit {
      color: #e3c092;
    }
  }
  .datanone {
    width: calc(100% - 64rpx);
    padding: 24rpx 32rpx 28rpx;
    margin: 0 32rpx 16rpx 32rpx;
    height: 1200rpx;
    border-radius: 16rpx;
    .inner {
      image {
        width: 220rpx;
        height: 170rpx;
      }
    }
    .state {
      color: #cfab7d;
      margin-top: 50rpx;
    }
  }
</style>
