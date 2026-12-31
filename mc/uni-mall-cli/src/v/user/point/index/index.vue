<template>
  <view>
    <mc-head :title="jifen + '领取'"></mc-head>

    <view :style="wrapStyle">
      <!-- 积分领取成功 -->
      <view class="content" v-if="isShow === 1">
        <view class="img">
          <image class="_image" mode="widthFix" src="/@sources_res/mobile/css/1.0.0/images/handlesuc-v2.png"></image>
        </view>
        <view class="f1">
          您已领取
          <text class="point-f">{{ pointBonus }}</text>
          {{ jifen }}
        </view>
        <view class="bottom">
          <view class="btn btn1" @tap="gotoPage" :data-url="pointUrl">查看{{ jifen }}详情</view>
          <view class="btn" @tap="gotoPage" :data-url="homeUrl">返回首页</view>
        </view>
      </view>
      <!-- 积分领取失败 -->
      <view class="content" v-if="isShow == 2">
        <view class="img">
          <image class="_image" mode="widthFix" src="/@sources_res/mobile/css/1.0.0/images/handlefail-v2.png"></image>
        </view>
        <view class="f1">{{ errorText }}</view>
      </view>
      <!-- 积分领取无卡 -->
      <view class="no-card" v-if="isShow == 3">
        <view class="top" @tap="gotoPage" :data-url="noCardGotoUrl">
          <view class="rt-text1">开通/绑定会员卡</view>
          <view class="rt-text2">查看对应等级{{ jifen }}</view>
          <text class="s1"></text>
        </view>
        <!-- 图片展示 -->
        <view class="center-img"></view>
        <view class="bf">请开通或绑定会员卡</view>
      </view>
    </view>
    <!-- 推荐位 -->
    <mc-featured :linkUrl="recommendData.ResUrl" :customStyle="'padding: 46rpx 0 24rpx;'" :imgUrl="recommendData.Photo"></mc-featured>

    <!-- <mc-statistics :title="jifen + '领取'" signid="0" curentpage="wsk_custom/point/index" class="mc-statistics" /> -->
  </view>
</template>

<script>
  export default {
    data() {
      return {
        isShow: 0,
        errorText: '抱歉，服务器开小差了，请稍后再试！',
        pointBonus: '',
        homeUrl: 'v/home/index/index',
        pointUrl: 'v/user/point/list/index',
        noCardGotoUrl: 'v/user/obc/index',
        recommendData: {},
        pageUrl: '',
        isNetwork: false,
        jifen: this.$store.getters.ext.jifen,
      }
    },
    methods: {
      async getBonus() {
        if (this.isNetwork) {
          return false
        }
        this.isNetwork = true
        console.log(this.options,'useroptons')
        const postData = {
          MallID: this.$store.getters.mid,
          FN: decodeURIComponent(this.options?.FN || this.options?.d), //this.$common.getQueryString(this.pageUrl, 'd')
          CustomType: this.options?.ct, // this.$common.getQueryString(this.pageUrl, 'ct') || '',
          Other: this.options?.m, //this.$common.getQueryString(this.pageUrl, 'm') || '',
        }
        const res = await this.$axios({
          url: 'api/paas-custom/point/GetBonus',
          data: postData,
        })
        this.isNetwork = false
        this.getUserMemberBehavior()
        if (res.m === 1) {
          if (typeof res.d.CallBack != 'undefined' && res.d.CallBack != '') {
            this.$common.goRoutePage(res.d.CallBack)
            return
          }
          this.isShow = 1
          this.pointBonus = res.d.Bonus
        } else {
          if (res.m === 403) {
            this.isShow = 3
            return
          }
          if (res.e) this.errorText = res.e
          this.isShow = 2
        }
      },
      async getUserMemberBehavior() {
        const postData = {
          MallID: getApp().globalData.mallId,
        }
        const res = await this.$axios({
          url: 'api/user/user/MemberBehavior',
          data: postData,
        })
        if (res.d && res.d.Url) {
          this.noCardGotoUrl = res.d.Url + '?redirectUrl=' + encodeURIComponent(this.pageUrl)
        }
      },

      getFN(name) {
        const url = this.pageUrl
        console.log(this.pageUrl, 'getFn', this.options)
        let val = ''
        if (url.indexOf('?') > -1) {
          val = url.substring(url.indexOf('?') + 1)
        }
        if (this.$common.isNullOrEmpty(val)) {
          return null
        }

        name = name || ''
        name = name.toLowerCase()
        const array = val.split('&')
        for (let i = 0; i < array.length; i++) {
          const temp = array[i].split('=')
          if (temp[0].toLowerCase() === name) {
            if (temp.length == 2) {
              return temp[1]
            } else if (temp.length > 2) {
              return array[i].substr(temp[0].length + 1)
            } else {
              return null
            }
          }
        }
        return null
      },
      //获取商场推荐位
      async getrecommend() {
        const res = await this.$axios({
          url: 'api/content/Recommend/GetRecommend',
          data: {
            MallID: this.$store.getters.mid,
            ModuleID: 6,
            RefID: '',
            SubModuleID: 61,
          },
        })
        if (res != null && res.d != null) {
          const imgUrl = this.$common.formatImgUrl(res.d.Photo)
          res.d.Photo = imgUrl
          if (!this.$common.isNullOrEmpty(res.d.ResUrl)) {
            const dataHref = res.d.ResUrl.replace('{PPRID}', '')
            res.d.ResUrl = dataHref
          } else {
            res.d.ResUrl = ''
          }
          this.recommendData = res.d
        }
      },
    },
    onLoad: function (options) {
      options = this.$Route.query
      this.options = options
      if (options) {
        this.pageUrl = decodeURIComponent(options.pageUrl)
        this.noCardGotoUrl = 'v/user/obc/index?redirectUrl=' + encodeURIComponent(this.pageUrl)
      }
      this.getrecommend()
      this.getBonus()
    },
  }
</script>

<style lang="scss" scoped>
  .content {
    overflow: hidden;
    margin-top: 120rpx;

    .img {
      width: 144rpx;
      height: 144rpx;
      margin: 0 auto;

      ._image {
        width: 100%;
        height: 100%;
      }
    }

    .f1 {
      color: #333;
      margin: 70rpx auto 0;
      text-align: center;
      font-size: 32rpx;
      width: 600rpx;
      line-height: 1.2;

      .point-f {
        color: $theme-color;
      }
    }

    .bottom {
      margin-top: 40rpx;

      .btn {
        width: 710rpx;
        border-radius: 10rpx;
        background-color: #fff;
        height: 88rpx;
        line-height: 88rpx;
        text-align: center;
        color: $theme-color;
        border: 1px solid $theme-color;
        margin: 0 auto;
        margin-top: 20rpx;
        font-size: 32rpx;
      }

      .btn1 {
        background: $theme-color;
        color: #fff;
      }
    }
  }

  .no-card {
    .top {
      border-bottom: 1px #f4f4f4 solid;
      padding: 20rpx 20rpx 20rpx 110rpx;
      position: relative;
      background: url('/@sources_res/mobile/css/1.0.0/images/pos.png') no-repeat 20rpx 18rpx;
      background-size: 300rpx auto;

      .rt-text1 {
        font-size: 32rpx;
        line-height: 1.17;
        color: $theme-color;
      }

      .rt-text2 {
        color: #999;
        margin-top: 6rpx;
      }

      .s1 {
        position: absolute;
        top: 30%;
        right: 10px;
        color: #666;
        font-size: 16px;
      }

      .s1:after {
        float: right;
        margin-top: 4rpx;
        display: block;
        content: '';
        width: 20rpx;
        height: 20rpx;
        border: 1px solid;
        border-color: #666 #666 transparent transparent;
        transform: rotate(45deg);
        -webkit-transform: rotate(45deg);
      }
    }

    .center-img {
      background: url('/@sources_res/mobile/css/1.0.0/images/pos.png') no-repeat 0 -400rpx;
      width: 294rpx;
      height: 294rpx;
      background-size: 300rpx auto;
      margin: 0 auto 20rpx;
      margin-top: 60rpx;
    }

    .bf {
      font-size: 32rpx;
      color: #666;
      text-align: center;
      margin-top: 20rpx;
    }
  }
</style>
