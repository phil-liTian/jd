<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" title="兑换记录"></mc-head>
    <view :style="wrapStyle">
      <scroll-view class="layout" scroll-y style="height: 100%" @scrolltolower="loadMore">
        <view v-for="(item, index) in list" :key="index" class="item" v-if="!isNoData" :data-idx="index">
          <view class="top">
            <view class="tit">{{ item.Title }}</view>
            <view class="status">{{ item.Status == 1 ? '已兑换' : '兑换失败' }}</view>
          </view>
          <view class="time">{{ item.CreateTime }}</view>
          <view class="detail" @tap="gotoPage" :data-url="item.PageUrl">查看详情</view>
        </view>
        <view class="loadnew" v-if="!isNoData">
          {{ loadmsg }}
        </view>
        <view class="nodata" v-if="isNoData">暂无数据</view>
      </scroll-view>
    </view>
    <mc-statistics title="兑换记录" signid curentpage="wsk_gift/RedeemCode/list" class="mc-statistics"></mc-statistics>
  </view>
</template>

<script>
  import siteCommon from '@/libs/utils/config/site.js'
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        loadmsg: '',
        over: false,
        loading: false,
        isNoData: false,
        pi: 1,
        ps: 10,
        list: [],
        wrapStyle: '',
      }
    },

    components: {},
    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'token']),
    },
    onReady: function () {},
    onShow: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},
    onShow: function () {},
    onHide: function () {},
    onLoad: function (options) {
      this.getRecords()
    },
    onShareAppMessage: function () {},
    methods: {
      async getRecords() {
        let over = this.over

        if (over) {
          return
        }

        this.loading = true
        let self = this
        let loadmsg = this.loadmsg
        let pi = this.pi
        let ps = this.ps
        uni.showLoading({
          title: '',
        })
        const res = await this.$axios({
          url: 'api/gift/RedeemCode/GetRedeemRecords',
          data: {
            mid: this.mid,
            oid: this.$store.getters.miniOpenId || '',
            pi: pi,
            ps: ps,
          },
        })
        if (res.d) {
          uni.hideLoading()
          const result = res.d

          if (result.length < ps) {
            if (result.length == 0 && pi == 1) {
              self.isNoData = true
              return
            }

            self.over = true
            self.loadmsg = '以上为全部'
            self.isNoData = false
          }

          self.pi++
          result.forEach((element) => {
            element.CreateTime = this.$common.dateFormat(element.CreateTime, 'yyyy.MM.dd HH:mm:ss')
          })
          self.list = result
          self.loading = false
        } else {
          uni.hideLoading()
          this.$common.showToast(res.e)
        }
      },
      loadMore: function () {
        if (!this.loading) {
          this.getRecords()
        }
      },
    },
  }
</script>
<style>
  page {
    background: #f4f4f4;
  }

  .layout {
    padding: 0 20rpx 20rpx;
  }

  .item {
    background: #ffffff;
    border-radius: 16rpx;
    margin-top: 20rpx;
    padding: 30rpx;
    text-align: right;
  }
  .item .top {
    display: flex;
    justify-content: space-between;
  }
  .item .top .tit {
    width: 80%;
    font-size: 30rpx;
    color: #444444;
    font-weight: 600;
    text-align: left;
    display: -webkit-box;
    -webkit-box-orient: vertical;
    -webkit-line-clamp: 2;
    overflow: hidden;
  }
  .item .top .status {
    width: 20%;
    font-size: 26rpx;
    color: #999999;
    text-align: right;
  }
  .item .time {
    margin-top: 10rpx;
    font-size: 24rpx;
    color: #999999;
    text-align: left;
  }
  .item .detail {
    width: fit-content;
    margin-top: 30rpx;
    border: 2rpx solid #f5a623;
    border-radius: 50rpx;
    padding: 8rpx 20rpx;
    font-size: 24rpx;
    color: #f5a623;
    display: inline-block;
    font-weight: 600;
  }

  .nodata {
    position: fixed;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    font-size: 28rpx;
    color: #666;
  }
</style>
