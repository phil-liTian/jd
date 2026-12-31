<template>
  <view>
    <mc-head title="收藏店铺"></mc-head>
    <view class="favourite" :style="wrapStyle">
      <view class="list" v-if="list.length > 0">
        <view v-for="(item, index) in list" :key="index" class="item">
          <view class="item-box dis_flex" :style="item.txtStyle" @tap="gotoPage" :data-url="item.dataHref">
            <view class="left_img">
              <image :src="item.imgUrl"></image>
              <view class="floor" v-if="item.FloorName">{{ item.FloorName }}</view>
              <view class="status" v-if="item.OpStatus && item.OpStatus != '营业中'">{{ item.OpStatus }}</view>
            </view>
            <view class="shopinfo">
              <view class="name">{{ item.Name }}</view>
              <view class="info"> {{ item.SubCommercialTypeName }} {{ item.AddressExt }} </view>
              <view class="tags" v-if="item.shoptags.length > 0">
                <text v-for="(item, index2) in item.shoptags" :key="index2" :class="'color' + index">{{ item }}</text>
              </view>
            </view>
            <view class="uiconfont uicon-location" v-if="item.showMap" @tap.stop="gotoPage" :data-url="item.mapURL"></view>
            <view class="righttag" :style="'background:' + item.ConerColor" v-if="item.Corner">{{ item.Corner }}</view>
          </view>
        </view>
      </view>
      <view class="datanone" v-if="noData" :style="'height:calc(100vh - ' + navigationBarHeight + 'px);'">
        <view class="inner">
          <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png"></image>
          <view class="state font16">空空如也哦...</view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        list: [],
        pageIndex: 1,
        pageSize: 10,
        loading: true,
        noData: false,
        loadmsg: '',
        storeidx: '',
      }
    },

    components: {},
    props: {},
    onShow() {
      this.getList()
    },
    onHide() {
      this.pageIndex = 1
      this.list = []
      uni.hideLoading()
    },
    methods: {
      async getList() {
        const list = this.list
        const pageIndex = this.pageIndex
        const pageSize = this.pageSize
        uni.showLoading({
          mask: true,
          title: '加载中...',
        })
        const res = await this.$axios({
          url: 'api/home/shop/GetFavouriteList',
          data: {
            mallid: this.$store.getters.mid,
            pageIndex: pageIndex,
            pageSize: pageSize,
          },
        })
        this.loading = false
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const hasMap = res.d.HasMap
          const result = res.d.ShopList
          //第一页就没数据则显示暂无数据
          if (result.length === 0 && pageIndex === 1) {
            this.noData = true
            this.loading = false
            uni.hideLoading()
            return
          }

          if (result.length > 0 && result.length < pageSize) {
            //已加载完
            this.loading = false
          } else {
            //正在加载中
            this.loading = true
          }
          for (var i = 0; i < result.length; i++) {
            const shoptags = []

            if (result[i].HasGroupon) {
              shoptags.push('团购')
            }

            if (result[i].HasActivity) {
              shoptags.push('活动')
            }

            if (result[i].HasPromotion) {
              shoptags.push('优惠')
            }

            result[i].shoptags = shoptags
            var imgUrl = this.$common.formatImgUrl(result[i].Logo, 160, 160, 1, 100, '_raw')
            result[i].imgUrl = imgUrl
            result[i].SubCommercialTypeName = this.$common.isNullOrEmpty(result[i].SubCommercialTypeName) ? '' : result[i].SubCommercialTypeName
            result[i].AddressExt = this.$common.isNullOrEmpty(result[i].AddressExt) ? '' : result[i].AddressExt

            if (hasMap && result[i].ShopMode != 2) {
              result[i].showMap = true
              var floorID = result[i].FloorID == null ? 0 : result[i].FloorID
              var mapURL = this.$store.getters.domain + 'a/map/' + this.$store.getters.mid + '/shop/p0#p=p1&mode=shop&fid=' + floorID + '&searchType=3&searchVal=' + result[i].ID
              result[i].mapURL = mapURL
            }

            var dataHref = `/v/shop/detail/detail?id=${result[i].ID}`
            result[i].dataHref = dataHref
          }

          this.list = list.concat(result)
          this.pageIndex = ++this.pageIndex
          uni.hideLoading()
        } else {
          this.loading = false
          this.list = []
          uni.hideLoading()
          this.noData = true
        }
      },
    },
    onReachBottom: function () {
      if (this.loading) {
        this.getList()
      }
    },
  }
</script>
<style lang="scss" scoped>
  .favourite {
    .list {
      padding: 24rpx 32rpx 0;
      .item {
        background: #fff;
        margin-bottom: 24rpx;
        height: 178rpx;
        border-radius: 16rpx;
        box-shadow: 0 0 28rpx 0 #eee;
        position: relative;
        overflow: hidden;
        &:last-child {
          margin-bottom: 0;
        }
        .item-box {
          background: #fff;
          width: 100%;
          height: 178rpx;
          padding: 0 28rpx;
        }
        .left_img {
          width: 128rpx;
          height: 128rpx;
          overflow: hidden;
          position: relative;
          border-radius: 8rpx;
          image {
            width: 128rpx;
            height: 128rpx;
            background: #ccc;
          }
          .floor {
            border-radius: 0 0 0 24rpx;
            background-image: $btn-bg;
            color: #fff;
            padding: 4rpx 2rpx 4rpx 6rpx;
            font-size: $font-size-base;
            position: absolute;
            right: 0;
            top: 0;
            white-space: nowrap;
          }
          .status {
            width: 100%;
            height: 26rpx;
            line-height: 26rpx;
            text-align: center;
            position: absolute;
            bottom: 0;
            border-radius: 0 0 8rpx 8rpx;
            background: #ccc;
            font-size: $font-size-base;
            color: #fff;
          }
        }
        .shopinfo {
          flex: 1;
          padding: 0 24rpx;
          min-width: 0;
          .name {
            font-size: $h3-font-size;
            color: $level1-font-color;
            @extend %ellipsis;
          }
          .info {
            margin-top: 10rpx;
            font-size: $h5-font-size;
            color: $level2-font-color;
          }
          .tags {
            margin-top: 20rpx;
            text {
              padding: 2rpx 10rpx;
              border-radius: 4rpx;
              font-size: $h5-font-size;
              margin-right: 20rpx;
              vertical-align: bottom;
              display: inline-block;
              &.color0 {
                border: 1rpx solid #f5a064;
                color: #f5a064;
                background: rgba(245, 160, 100, 0.1);
              }
              &.color1 {
                border: 1rpx solid #eb9d9c;
                color: #eb9d9c;
                background: rgba(236, 159, 157, 0.1);
              }
              &.color2 {
                border: 1rpx solid #4a90e2;
                color: #4a90e2;
                background: rgba(72, 145, 228, 0.1);
              }
            }
          }
        }
        .uicon-location {
          color: $gray-100;
          padding-right: 20rpx;
          &::before {
            font-size: 44rpx;
          }
        }
        .righttag {
          position: absolute;
          top: 0;
          right: 0;
          padding: 0 20rpx;
          line-height: 40rpx;
          text-align: center;
          min-width: 96rpx;
          font-size: $h5-font-size;
          color: #fff;
          background-image: $lg-btn-bg;
          border-radius: 0 16rpx 0 16rpx;
        }
      }
    }
    .nodata {
      text-align: center;
      padding-top: 40rpx;
    }
  }
</style>
