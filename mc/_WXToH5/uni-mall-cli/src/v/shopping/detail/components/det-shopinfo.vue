<template>
  <view>
    <view class="cateshop dis_flex" @tap="gotoPage" :data-url="shopInfo.shoplisturl" v-if="isShow">
      <view class="cateimg">
        <image :src="shopInfo.shopLogo"></image>
      </view>
      <view class="catecon">
        <view class="left">
          <view class="tit"
            ><text class="ellipsis">{{ shopInfo.shopName }}</text
            ><text class="arrow-r"></text
          ></view>
          <view class="floor">{{ shopInfo.shopFloor }}</view>
        </view>
        <view class="tel" v-if="shopInfo.shopTelphone" @tap.stop="callPhone" :data-tel="shopInfo.shopTelphone">
          <view class="uiconfont uicon-linetel"></view>
          <text class="callup">电话</text>
        </view>
      </view>
    </view>
  </view>
</template>
<script>
  export default {
    data() {
      return {
        shopInfo: {},
        isShow: false,
      }
    },
    props: {
      shopObj: {
        type: Object,
        default: () => {},
      },
    },
    watch: {
      shopObj: {
        handler: function (val) {
          if (val?.ProductSource3TP !== 5) {
            this.getShop(val.ShopID)
            this.isShow = true
          }
        },
        immediate: true,
        deep: true,
      },
    },
    methods: {
      //获取商户信息
      async getShop(shopId) {
        const res = await this.$axios({ url: `api/shopping/shop/GetShop?_mid=${this.$store.getters.mid}&sid=${shopId}`, data: {} })
        if (res?.d) {
          res.d.Logo = this.$common.isNullOrEmpty(res.d.Logo) ? 'https://i1.mallcoo.cn/sp_mall/6ai5i8fb-46a9-40e1-a98d-dd551299ef86.png' : this.$common.formatImgUrl(res.d.Logo.replace('//i1.mallcoo.cn/', ''), 165, 165, 0, 80, 'jpg')
          const floor = res.d?.ShopFloorList?.length ? `${res.d.ShopFloorList[0].FloorName} ${res.d.ShopFloorList[0].DoorNo}` : ''
          res.d.Name = this.$common.isNullOrEmpty(res.d.Name) ? '' : res.d.Name
          this.shopInfo = {
            shopName: res.d.Name,
            shopLogo: res?.d?.Logo ? res.d.Logo : 'https://i1.mallcoo.cn/sp_mall/6ai5i8fb-46a9-40e1-a98d-dd551299ef86.png',
            shopFloor: floor,
            shopTelphone: res.d.Telphone,
            shoplisturl: `/v/shopping/productlist?&parentName=${res.d.Name}&shopID=${res.d.ID}`,
          }
        }
      },
      callPhone: function (e) {
        uni.makePhoneCall({
          phoneNumber: e.currentTarget.dataset.tel, //仅为示例，并非真实的电话号码
        })
      },
    },
  }
</script>
<style lang="scss" scoped>
  .cateshop {
    padding: 24rpx 32rpx;
    margin-top: 16rpx;
    background: #fff;
    position: relative;
    display: flex;
    align-items: center;
    justify-content: space-between;
    .cateimg image {
      width: 96rpx;
      height: 96rpx;
      border-radius: 12rpx;
      margin-right: 24rpx;
      border: 1rpx $border-gray-color solid;
      overflow: hidden;
    }
    .catecon {
      width: 80%;
      display: flex;
      align-items: center;
      justify-content: space-between;
      .left {
        display: flex;
        flex-direction: column;
        width: 85%;
        .tit {
          font-size: 32rpx;
          display: flex;
          align-items: center;
          line-height: normal;
          .ellipsis {
            max-width: 85%;
            display: inline-block;
          }
          .arrow-r {
            display: inline-block;
            width: 12rpx;
            height: 12rpx;
            border: #999 solid;
            border-width: 1rpx 1rpx 0 0;
            display: inline-block;
            margin-left: 10rpx;
            transform: rotate(45deg);
          }
        }
        .floor {
          color: #999;
          font-size: 24rpx;
          margin-top: 12rpx;
        }
      }
      .tel {
        color: #999;
        font-size: 24rpx;
        padding: 10rpx 0 10rpx 32rpx;
        border-left: 1rpx $border-gray-color solid;
        display: flex;
        align-items: center;
        flex-direction: column;
        white-space: nowrap;
        .uicon-linetel {
          display: block;
          height: 41rpx;
          &:before {
            font-size: 36rpx;
            vertical-align: top;
            color: #444;
            font-weight: bold;
          }
        }
        .callup {
          font-size: 20rpx;
          white-space: nowrap;
        }
      }
    }
  }
</style>
