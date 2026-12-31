<template>
  <view>
    <mc-head :title="pageTitle"></mc-head>
    <view class="checkin_list" :style="'padding-top:' + navigationBarHeight + 'px;'">
      <!--tab-->
      <view class="prokind">
        <scroll-view style="height: 100rpx" class="swiper-box" scroll-x="true" :scroll-left="scrollLeft" scroll-with-animation="true">
          <block v-for="(item, index) in categories" :key="index">
            <view :class="'sitem ' + (indexNum == index ? 'cur' : '')" @tap="orderstateBtnClicked" :data-type="item.Id" :data-index="index">{{ item.Name }}</view>
          </block>
          <!-- <view class="sitem cur">全部奖励</view>
      <view class="sitem" bindtap='category' data-type='1'>积分奖励</view>
      <view class="sitem" bindtap='category' data-type='3'>抽奖机会</view>
      <view class="sitem" bindtap='category' data-type='2'>卡券</view> -->
        </scroll-view>
      </view>

      <!--列表-->
      <scroll-view class="prizelist" scroll-y :style="'height:calc(100vh - ' + navigationBarHeight + 'px);padding-top:100rpx;'" @scrolltolower="loadMore">
        <block v-for="(item, idindex) in rewardslistdata" :key="idindex">
          <view class="item" v-if="item.RewardType == 3">
            <view class="ptit"><view class="cicons cicon1"></view>{{ item.CheckinDateString }} 签到奖励</view>
            <view class="purchaselist">
              <view class="event_bar">
                <view class="cinner">
                  <!-- <view class="ptag ptag6">停车券</view> -->
                  <view class="cinner-con">
                    <view class="pics">
                      <view class="ciconbg"><view class="cicons cicon2"></view></view>
                    </view>
                    <view class="inner">
                      <view class="event_title"
                        >{{ item.LotteryName }} <text class="f_color999 font12">×{{ item.LotteryCount }}</text></view
                      >
                      <view class="event_sub">{{ item.LotteryExpiration }}</view>
                    </view>
                    <view class="viewbtn" @tap="gotoPage" :data-url="item.url">去抽奖</view>
                  </view>
                </view>
              </view>
            </view>
          </view>
          <view class="item" v-if="item.RewardType == 1">
            <view class="ptit"><view class="cicons cicon1"></view>{{ item.CheckinDateString }} 签到奖励</view>
            <view class="purchaselist">
              <view class="event_bar">
                <view class="cinner">
                  <view class="cinner-con">
                    <!-- <view class="ptag ptag6">停车券</view> -->
                    <view class="pics">
                      <view class="ciconbg"><view class="cicons cicon4"></view></view>
                    </view>
                    <view class="inner">
                      <view class="event_title">{{ item.Points }}</view>
                      <!-- <view class="event_sub">领取后当天生效，生效第30天</view> -->
                    </view>
                    <!-- <view class="viewbtn">查看券包</view>3券2抽奖4积分 -->
                  </view>
                </view>
              </view>
            </view>
          </view>
          <view class="item" v-if="item.RewardType == 2">
            <view class="ptit"><view class="cicons cicon1"></view>{{ item.CheckinDateString }} 签到奖励</view>
            <view class="purchaselist">
              <view class="event_bar">
                <view :class="'ptag ' + item.icon + ' '">{{ item.typeName }}</view>
                <view class="cinner">
                  <view class="cinner-con">
                    <view class="pics">
                      <view class="img pics-default pics-only">
                        <image class="img pics-only" :src="item.defaultShopLogo"></image>
                      </view>
                    </view>
                    <view class="inner">
                      <view class="event_title">{{ item.Name }}</view>
                      <view class="event_sub">{{ item.TimeBeginAEnd }}</view>
                    </view>
                    <view class="viewbtn" v-if="item.Status == 1" @tap="gotoPage" :data-url="item.url">查看券包</view>
                    <view class="viewbtn" v-if="item.Status == 2" @tap="getcoupon" :data-itemdata="item">领取</view>
                  </view>
                </view>
              </view>
            </view>
          </view>
        </block>
        <view class="loadnew" id="loadmsg">
          {{ loadmsg }}
        </view>

        <view class="datanone" :style="'display:' + dataNone + ';'">
          <view class="inner">
            <image src="/@sources_res/mobile/css/1.0.0/images/wx-mini/no-data.png"></image>
            <view class="state font16">空空如也哦...</view>
          </view>
        </view>
      </scroll-view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        pageIndex: 1,
        pageSize: 10,
        loadmsg: '加载中',
        dataNone: 'none',
        rewardslistdata: [],
        chooseType: null,
        //0 全部 1.积分，2.礼品。3.券
        categories: [],
        indexNum: 0,
        pageTitle: '奖励列表',
        scrollLeft: '',
        domain_res: '',
      }
    },

    components: {
      // mcHead,
      // mcStatistics
    },
    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'ext']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.$common.setNavigationBarTitle({
        title: '奖励列表',
      })
      // this.domain_res = this.ext.domain_res
      this.domain_res = '/@sources_res/'
      const jifen = this.ext.jifen
      const arr = [
        {
          Id: null,
          Name: '全部奖励',
        },
        {
          Id: '1',
          Name: jifen + '奖励',
        },
        {
          Id: '3',
          Name: '抽奖机会',
        },
        {
          Id: '2',
          Name: '卡券',
        },
      ]
      for (var i = 0; i < arr.length; i++) {
        this.categories.push(arr[i])
      }

      this.getcounponlist()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
    methods: {
      orderstateBtnClicked(e) {
        this.$common.throttle(() => {
          var navigitionIndex = e != undefined ? e.currentTarget.dataset.index : this.indexNum
          var status = this.categories[navigitionIndex].Id
          this.indexNum = navigitionIndex
          this.dataNone = 'none'
          this.loadmsg = ''
          this.chooseType = status
          this.pageIndex = 1
          this.pageSize = 10
          this.rewardslistdata = [] //清空列表

          if (e != undefined) {
            this.getcounponlist()
          }
        }, 300)()
      },
      //获取券列表
      async getcounponlist(over) {
        if (over) {
          return false
        }

        var loading = true
        var postData = {
          MallID: this.mid,
          pageIndex: this.pageIndex,
          pageSize: this.pageSize,
          RewardType: this.chooseType,
        }
        var url = 'api/user/User/GetRewardList'
        const res = await this.$axios({
          url,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d.length > 0) {
            //有数据时
            var data = res.d
            var list = this.rewardslistdata

            for (var i in data) {
              var strdata = data[i].CheckinDateString
              strdata = strdata.replace(/\./g, '-')
              data[i].CheckinDateString = strdata

              if (data[i].RewardType == 1) {
                //领积分
              } else if (data[i].RewardType == 3) {
                //抽奖
                var url = this.domain + 'a/lottery/' + this.mid + '?biid=' + data[i].LotteryID
                data[i].url = url
              } else if (data[i].RewardType == 2) {
                //券列表 或者直接领取
                var url = '/v/coupon/mycoupon/details?couponID=' + data[i].CouponID
                data[i].url = url
                data[i].Name = this.$common.isNullOrEmpty(data[i].Name) ? '' : data[i].Name
                data[i].SubTitle = this.$common.isNullOrEmpty(data[i].SubTitle) ? '' : data[i].SubTitle
                data[i].defaultShopLogo = `${this.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/logo.png`
                var iconTypeName = data[i].IconTypeName

                if (iconTypeName == '代') {
                  data[i].typeName = '代金券'
                  data[i].icon = 'ptag-1'
                  data[i].icontype = 'cicon1'
                } else if (iconTypeName == '折') {
                  data[i].typeName = '折扣券'
                  data[i].icon = 'ptag-2'
                  data[i].icontype = 'cicon2'
                } else if (iconTypeName == '兑') {
                  data[i].typeName = '兑换券'
                  data[i].icon = 'ptag-3'
                  data[i].icontype = 'cicon3'
                } else if (iconTypeName == '惠') {
                  data[i].typeName = '优惠券'
                  data[i].icon = 'ptag-4'
                  data[i].icontype = 'cicon4'
                } else if (iconTypeName == '停') {
                  data[i].typeName = '停车券'
                  data[i].icon = 'ptag-5'
                  data[i].icontype = 'cicon5'
                } else if (iconTypeName == '团') {
                  data[i].typeName = '团购券'
                  data[i].icon = 'ptag-6'
                  data[i].icontype = 'cicon6'
                }
              }

              list.push(data[i])
            }

            this.rewardslistdata = list
            this.pageIndex += 1 // 最后一页

            if (res.d.length < this.pageSize) {
              over = true
              this.loadmsg = '以上为全部'
            } else {
              this.loadmsg = '正在加载中...'
              //$('#loadmsg').html('<span>正在加载中...</span>');
            }
          }
          loading = false
        } else {
          if (this.pageIndex == 1) {
            this.dataNone = 'block'
            //$('#thelistCoupon').append("<div class=\"nodata\">暂无数据</div>");
          } else {
            //最后一页
            this.loadmsg = '以上为全部'
            //	$('#loadmsg').html('以上为全部');
          }

          over = true
        }
      },
      //领取券
      async getcoupon(e) {
        var currentdata = e.currentTarget.dataset.itemdata

        if (this.$common.isNullOrEmpty(currentdata.TranID) || this.$common.isNullOrEmpty(currentdata.PutOnID)) {
          this.$common.showToast('签到id或投放id为空')
          return
        }

        var postData = {
          MallID: this.mid,
          TranID: currentdata.TranID,
          PutOnID: currentdata.PutOnID,
          IsFromWX: false,
        }
        var url = 'api/user/User/GetCoupon'
        const res = await this.$axios({
          url,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.pageIndex = 1
          this.getcounponlist()
        } else {
          if (res.m != 1) {
            if (this.$common.isNullOrEmpty(res.e)) {
              this.$common.showToast('领券失败(' + res.m + ')')
            } else {
              this.$common.showToast('领券失败，' + res.e + '(' + res.m + ')')
            }
          } else {
            this.$common.showToast('领券失败')
          }
        }
      },
      loadMore: function () {
        this.getcounponlist(false)
      },
    },
  }
</script>
<style>
  page {
    background-color: #fff;
  }
</style>
<style lang="scss" scoped>
  @import '../assets/coupon.scss';
  .prokind {
    background-color: $block-bg-white;
    z-index: 11;
    position: fixed;
    left: 0;
    right: 0;
    .swiper-box {
      height: 100rpx;
      white-space: nowrap;
      .sitem {
        font-size: $h4-font-size;
        line-height: 100rpx;
        text-align: center;
        position: relative;
        color: $gray-300;
        display: inline-block;
        padding: 0 30rpx;
        white-space: nowrap;
        &:last-child {
          margin-right: 100rpx;
        }
        &.cur {
          color: $black;
        }
        &.cur::after {
          content: '';
          display: block;
          position: absolute;
          bottom: 0;
          left: 50%;
          transform: translate(-50%, 0);
          border-radius: 3px;
          width: 40rpx;
          height: 3px;
          background-color: $theme-color;
        }
      }
    }
    .inner {
      padding: 0 $padlr_normal;
      width: 80%;
      white-space: nowrap;
      & > view {
        display: inline-block;
        line-height: 88rpx;
        font-size: $h4-font-size;
        text-align: center;
        color: $gray-300;
        margin-right: 100rpx;
      }
      & > view.cur {
        color: $black;
      }
      & > view.cur:after {
        content: '';
        display: block;
        margin: 0 auto;
        height: 6rpx;
        width: 40rpx;
        border-radius: 8rpx;
        background-color: $theme-color;
      }
    }
  }
  .prokind::-webkit-scrollbar {
    width: 10rpx;
    height: 4rpx;
  } /*滚动条样式*/
  .prokind::-webkit-scrollbar-thumb {
    background: rgba(221, 221, 221, 0.8);
  }

  .prizelist {
    .ptit {
      display: flex;
      align-items: center;
      padding: 30rpx $padlr_normal;
      color: $gray-300;
    }
  }
  .cicons {
    background: url("/@sources_res/mobile/css/1.0.0/images/wx-mini/checkins.png") no-repeat;
    background-size: 234rpx auto;
    display: inline-block;
  }
  .cicon1 {
    width: 34rpx;
    height: 34rpx;
    background-position: -4rpx -4rpx;
    margin-left: 8rpx;
    margin-right: 24rpx;
    margin-top: -2rpx;
    vertical-align: middle;
  }
  .cicon2 {
    width: 46rpx;
    height: 46rpx;
    background-position: -60rpx 5rpx;
    margin: 16rpx 0 0 16rpx;
  }
  .cicon3 {
    width: 46rpx;
    height: 46rpx;
    background-position: -126rpx 5rpx;
    margin: 16rpx 0 0 16rpx;
  }
  .cicon4 {
    width: 46rpx;
    height: 46rpx;
    background-position: -190rpx 5rpx;
    margin: 16rpx 0 0 16rpx;
  }
</style>
