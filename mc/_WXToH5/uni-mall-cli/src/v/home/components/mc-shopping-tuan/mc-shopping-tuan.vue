<template>
  <!--拼团-->
  <view class="pinbox" v-if="!!pinTuanData && pinTuanData.IsDisplayIndex">
    <view class="pinContainer" :style="'background: ' + BgColor">
      <view class="pintitlecontainer">
        <view class="titbox">
          <image class="img" src="https://i1.mallcoo.cn/sp_mall/6em7r4b3-9095-4334-ab01-b072d2b9b53e.png"> </image>
          <view class="pintitle">{{ pinTuanData.Title }} </view>
          <view class="pintitlesub">| {{ pinTuanData.SubTitle }}</view>
        </view>
        <view class="btnmre" @click="getMorePinTuan" :style="'color: ' + BgColor + ';box-shadow: 0 8rpx 16rpx 0 ' + (BgColor ? BgColor : 'rgba(230,0,0,0.24)')">
          查看更多<view class="arrow-r" :style="'border-color: ' + BgColor"></view>
        </view>
      </view>
      <view class="pinlistcontain">
        <view v-for="(item, index) in pinTuanData.GroupItems" :key="index" class="pinitem" @click="gotoPage" :data-url="item.goUrl">
          <template v-if="index < 6">
            <image class="img" mode="widthFix" :src="item.PhotoDefault"></image>
            <view class="pinbtnbox">
              <view :class="item.JoinCount > 0 ? 'btn1' : 'btn3'" v-if="item.GAType == 2">阶梯团</view>
              <view :class="item.JoinCount > 0 ? 'btn1' : 'btn3'" v-if="item.GAType == 1">{{ item.Size }}人团 </view>
              <view class="btn2" v-if="item.JoinCount > 0">已拼{{ item.JoinCountStr }}件</view>
            </view>
            <view class="tit">{{ item.ProductName }}</view>
            <view class="price">
              <text v-if="item.Price > 0">{{ item.Price }}<text class="font10">元</text></text>
              <text v-if="item.Point > 0 && item.Price > 0"
                >+{{ item.Point }}<text class="font10">{{ jifen }}</text></text
              >
              <text v-if="item.Point > 0 && item.Price <= 0"
                >{{ item.Point }}<text class="font10">{{ jifen }}</text></text
              >
              <text v-if="item.Price <= 0 && item.Point <= 0">{{ item.Price }}<text class="font10">元</text></text>
            </view>
            <div class="pinbottombox">
              <view class="orgprice">{{ item.MarketPrice > 0 ? item.MarketPrice : ' ' }}<text v-if="item.MarketPrice > 0">元</text></view>
              <view class="pinbtnbox1">
                <view class="titl">拼</view>
                <view class="pincor">
                  <view class="arrow-r"></view>
                </view>
              </view>
            </div>
          </template>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        pinTuanData: {
          Title: '',
          SubTitle: '',
          GroupItems: [],
          IsDisplayIndex: false,
        },
        jifen: '',
        categoryLineMove: '',
      }
    },

    components: {},
    props: {
      BgColor: {
        type: String,
        default: '',
      },
    },

    mounted() {
      this.loadfuc()
    },

    methods: {
      loadfuc() {
        this.getPinTuanList()
      },

      //获取拼团列表
      async getPinTuanList() {
        const self = this
        const url = 'api/shopping//Group/Index?_mid=' + self.$store.getters.mid + '&maxSize=6'
        const res = await this.$axios({
          url: url,
        })
        const data = res.d

        if (data != null) {
          if (data.GroupItems != null && data.GroupItems.length > 0) {
            var urlold = 'i1.mallcoo.cn/'
            data.Title = this.$common.isNullOrEmpty(data.Title) ? '超值拼团' : data.Title
            data.SubTitle = this.$common.isNullOrEmpty(data.SubTitle) ? '省钱省时限时拼' : data.SubTitle

            for (const i in data.GroupItems) {
              const item = data.GroupItems[i]
              const goUrl = '/v/shopping/detail/detail?id=' + item.ProductID + '&GAID=' + item.GAID + '&propertyValueIds=' + item.PropertyValueIds
              let url = item.PhotoDefault

              if (url.indexOf(urlold) != -1) {
                url = url.substring(url.indexOf(urlold) + urlold.length)
              }

              item.goUrl = goUrl
              item.PhotoDefault = this.$common.formatImgUrl(url, 218, 218, 0, 100, 'jpg', 1)
              item.JoinCountStr = item.JoinCount

              if (item.JoinCount > 9999 && item.JoinCount < 100000) {
                item.JoinCountStr = parseInt(item.JoinCount / 10000) + 'W+'
              } else if (item.JoinCount > 99999 && item.JoinCount < 1000000) {
                item.JoinCountStr = parseInt(item.JoinCount / 10000) + 'W+'
              } else if (item.JoinCount > 999999 && item.JoinCount < 10000000) {
                item.JoinCountStr = parseInt(item.JoinCount / 10000) + 'W+'
              }
            }

            self.pinTuanData = data
          }
        }
      },
      getMorePinTuan() {
        const url = 'v/shopping/pintuan/activelist?title=' + this.pinTuanData.Title
        this.$common.goRoutePage({ url: url })
      },
      eventhandle(e) {
        var b = e.detail.scrollLeft / (e.detail.scrollWidth - uni.getSystemInfoSync().windowWidth)
        var categoryLineMove = b * 32
        this.categoryLineMove = categoryLineMove
      },
      // 跳转
      redirectTo(e) {
        const url = e.currentTarget.dataset.url //一级页redirectTo

        if (url == this.tabbarList[1].src) {
          this.$common.goRoutePage({ url, routeType: 'replace' })
        } else {
          this.$common.goRoutePage({ url })
        }
      },
    },
  }
</script>
<style lang="scss">
  @import './mc-shopping-tuan.scss';
</style>
