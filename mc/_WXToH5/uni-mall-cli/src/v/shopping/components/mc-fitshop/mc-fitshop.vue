<template>
  <view>
    <view class="shop" v-if="isShow">
      <view class="top">
        <view class="t-left"
          >适用店铺<text class="t-sub">{{ shopData.Count }}</text></view
        >
        <view class="t-right" @tap="handleShowMore" v-if="shopData.Count > 1"
          >查看全部
          <view class="arrow-r"></view>
        </view>
      </view>
      <view v-for="(item, idx) in shopData.SuitShops" :key="idx" class="btm">
        <view class="b-lft" v-if="idx < 1" @tap="openLoacationMap" :data-index="idx">
          <image class="img" :src="item.ShopPhoto"></image>
          <view class="b-mid">
            <view class="m-top">{{ item.Name }}</view>
            <view class="m-btm">
              <view class="uiconfont iconlocation" v-if="locationData.latitude > 0 || locationData.longitude > 0"></view>
              <view class="m-mid" v-if="locationData.latitude > 0 || locationData.longitude > 0">
                <view class="m-out">{{ item.DistanceStr }}</view>
              </view>
              <view class="m-rig">{{ item.Address }}</view>
            </view>
          </view>
        </view>
        <view class="b-rig" v-if="idx < 1">
          <view class="b-out" @tap="callPhone" :data-phone="item.Mobile">
            <view class="uiconfont uicon-tel"></view>
            <view class="r-btm">联系商家</view>
          </view>
        </view>
      </view>
    </view>
    <mc-dialog :content="showMoreConten" :isShow="showMore" @HandleCanle="closeMore">
      <scroll-view scroll-y show-scrollbar="false" style="height: 640rpx">
        <view v-for="(item, index) in shopData.SuitShops" :key="index" class="shop1">
          <view class="btm">
            <view class="b-lft">
              <image class="img" :src="item.ShopPhoto"></image>
              <view class="b-mid">
                <view class="m-top">{{ item.Name }}</view>
                <view class="m-btm">
                  <view class="uiconfont uicon-location" v-if="locationData.latitude > 0 || locationData.longitude > 0"></view>
                  <view class="m-mid" v-if="locationData.latitude > 0 || locationData.longitude > 0">
                    <view class="m-out">{{ item.DistanceStr }}</view>
                  </view>
                  <view class="m-rig" @tap="openLoacationMap" :data-index="index">{{ item.Address }} </view>
                </view>
              </view>
            </view>
            <view class="b-rig">
              <view class="b-out" @tap="callPhone" :data-phone="item.Mobile">
                <view class="uiconfont uicon-linetel"></view>
              </view>
            </view>
          </view>
        </view>
      </scroll-view>
    </mc-dialog>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        shopData: {
          Count: '',
          SuitShops: [],
        },
        locationData: {
          latitude: 0,
          longitude: 0,
        },
        isShow: false,
        productID: '',
        showMoreConten: {},
        showMore: false,
      }
    },

    components: {},
    props: {
      fitShopObj: {
        type: Object,
      },
    },
    watch: {
      fitShopObj: {
        handler: function (val) {
          if (val?.ProductSource3TP === 5) {
            this.productID = val.ID
            this.getData()
          }
        },
        immediate: true,
        deep: true,
      },
    },

    mounted() {
      const lo = getApp().globalData.location
      if (lo?.latitude >= 0) {
        // 埋点地理位置先运行了，已有数据直接执行
        this.getLocationfitshop(lo)
      } else {
        // 地理位置未获取，先定义全局回调，待有数据时执行
        Array.isArray(getApp().globalData.locationCallbackSuc) && getApp().globalData.locationCallbackSuc?.length ? '' : (getApp().globalData.locationCallbackSuc = [])
        getApp().globalData.locationCallbackSuc.push(this.getLocationfitshop.bind(this))
      }
    },

    methods: {
      openLoacationMap(e) {
        const ind = e.currentTarget.dataset.index
        const item = this.shopData.SuitShops[ind]
        uni.openLocation({
          latitude: item.Lat,
          longitude: item.Lng,
          scale: 18,
          name: item.Name,
          address: item.Address,
        })
      },

      getLocationfitshop(lo) {
        this.locationData = lo
        this.getData()
      },

      async getData() {
        const data = {
          productId: this.productID,
          Lng: this.locationData.longitude,
          Lat: this.locationData.latitude,
        }
        const res = await this.$axios({ url: `api/shopping/product/xkcun/getsuitshops`, data })
        if (res?.d?.SuitShops) {
          const result = res.d.SuitShops
          result.forEach((item, index) => {
            item.ShopPhoto = this.$common.formatImgUrl(item.ShopPhoto, 96, 96, 0, 100, 'png')
            item.DistanceStr = `${parseFloat(item.Distance).toFixed(2)}KM`
          })
          this.shopData = res.d
          this.isShow = true
          this.showMoreConten = {
            tit: `适用店铺(${res.d.Count})`,
            subtit: '',
            cancleBtn: '取消',
            //为空时候不显示
            confirmBtn: '确认',
            isShowBottomBtn: false,
            //显示底部按钮
            isShowClose: true,
            //是否展示X 关闭
            backgroundcolor: '$bg-gray-color',
          }
        }
      },

      callPhone(e) {
        uni.makePhoneCall({
          phoneNumber: e.currentTarget.dataset.phone,
        })
      },

      closeMore() {
        this.showMore = false
      },

      handleShowMore() {
        this.showMore = true
      },
    },
  }
</script>
<style lang="scss" scoped>
  .shop {
    background-color: $block-bg-white;
    padding: 32rpx;
    margin: 16rpx 0;
  }
  .shop1 {
    background-color: $block-bg-white;
    padding: 32rpx;
    border-radius: 16rpx;
    margin-bottom: 20rpx;
  }
  .top {
    display: flex;
    justify-content: space-between;
    padding-bottom: 24rpx;
    .t-left {
      font-size: 32rpx;
      color: #444;
      font-weight: 400;
      .t-sub {
        font-size: 28rpx;
        color: #444444;
      }
    }
    .t-right {
      font-size: 28rpx;
      color: #7c7c7c;
      display: flex;
      align-items: center;
      .arrow-r {
        margin-left: 5rpx;
      }
    }
  }
  .btm {
    display: flex;
    justify-content: space-between;
    align-items: center;
    .b-lft {
      display: flex;
      max-width: 85%;
      .img {
        margin-right: 24rpx;
        width: 96rpx;
        height: 96rpx;
        border: 2rpx solid rgba(151, 151, 151, 0.1);
        border-radius: 5rpx;
      }
      .b-mid {
        display: flex;
        flex-direction: column;
        justify-content: center;
        max-width: 80%;
        .m-top {
          font-size: 28rpx;
          color: #444;
          font-weight: 600;
          @extend %ellipsis;
        }
        .m-btm {
          display: flex;
          align-items: center;
          justify-content: left;
          margin-top: 10rpx;
          .uiconfont {
            font-size: 32rpx;
            color: #ddd;
          }
          .m-mid {
            font-size: 24rpx;
            color: #999;
            margin-right: 10rpx;
            .m-out {
              padding-right: 15rpx;
              border-right: 2rpx solid rgba(204, 204, 204, 0.5);
            }
          }
          .m-rig {
            font-size: 24rpx;
            color: #999;
            @extend %ellipsis;
          }
        }
      }
    }

    .b-rig {
      .b-out {
        border-left: 2rpx solid rgba(204, 204, 204, 0.5);
        display: flex;
        flex-direction: column;
        align-items: center;
        justify-content: center;
        padding-left: 20rpx;
        .uiconfont {
          font-size: 42rpx;
          color: #444;
        }
        .r-btm {
          font-size: 20rpx;
          color: #444;
          white-space: nowrap;
        }
      }
    }
  }
</style>
