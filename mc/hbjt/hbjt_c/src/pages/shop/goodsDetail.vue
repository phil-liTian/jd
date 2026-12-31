<template>
  <view class="goods-detail" v-if="status==3">
    <!--    轮播图-->
    <view class="goods-banners pos-rlt">
      <swiper
          class="goods-banners-swiper"
          @change="onSwiper"
          :autoplay="autoplay"
          :current="current"
          circular>
        <swiper-item class="goods-banners-swiper-item" v-for="(item, index) in bannerList" :key="index">
          <image :src="item" @click="preview(index)"></image>
        </swiper-item>
      </swiper>
      <q-preview-image ref="previewImage" :urls="bannerList" @onLongpress="onLongpress" @open="open" @close="close"/>
      <view class="goods-banner-indication center-all pos-abs">
        {{ showCurrent }}/{{ bannerList.length }}
      </view>
    </view>

    <!--    商品概览-->
    <view class="goods-info mlr20">
      <view class="goods-name">
        {{ goodsInfo.goodsTitle || '' }}
      </view>
      <view class="info-bootom center-horizontally" v-if="goodsInfo.goodsPrice>=0">
<!--        <view class="goods-price bottom-align">-->
<!--          <view>￥</view>-->
<!--          <view>{{ goodsInfo.goodsPrice }}</view>-->
<!--        </view>-->

<!--        <view class="num-view" v-if="goodNum>0">-->
<!--          <view class="reduce" @tap.stop="updataNum(goodsId,goodNum-1,0)"></view>-->
<!--          <view class="number-view">-->
<!--            <view class="number-detail">{{ goodNum }}</view>-->
<!--          </view>-->
<!--          <view class="plus" :class="{'plus-disable':goodNum>=99}"-->
<!--                @tap.stop="updataNum(goodsId,goodNum+1,0,$event)"></view>-->
<!--        </view>-->
<!--        <button v-else class="add-shop-car center-all cu-btn" @tap.stop="updataNum(goodsId,1,0,$event,true)">-->
<!--          <view class="pos-rlt"></view>-->
<!--          加入购物车-->
<!--        </button>-->

      </view>
    </view>

    <view class="info-title mlr20">参数</view>
    <view class="goods-rule mlr20">
      <view class="goods-unit">单位：{{ goodsInfo.sellingUnit || '' }}</view>
      <view class="goods-specification">规格：{{ goodsInfo.specification || '' }}</view>
    </view>

    <block v-if="goodsInfo.goodsIntroduce">
      <view class="info-title mlr20">简介</view>
      <view class="goods-rule mlr20">
        <view>{{ goodsInfo.goodsIntroduce }}</view>
      </view>
    </block>

    <view class="pic-list" v-if="shopType!=2&& picList.length">
      <image v-for="(item,index) in picList" :key="index" :src="item" mode="widthFix"></image>
    </view>

<!--    <shop-cart ref="shopCart" :shopId="shopId" :shopType="shopType" :cartList="cartList"-->
<!--               @updataNum="updataGoods" @refreshCart="refreshCart" @delAll="deleteGoodsById"></shop-cart>-->
<!--    <cart-animation ref="cartAnimation"></cart-animation>-->
  </view>

  <view class="no-goods" v-else-if="reqComplete && status!=3">
    商品已售罄
  </view>
</template>

<script>
import QPreviewImage from "@/components/q-previewImage/q-previewImage";
import {getGoodsDetail, cartUpdateGoods, deleteGoods, shopCartList} from '@/common/requestUtil/api.js'
import {throttle} from "@/common/util";

export default {
  components: {QPreviewImage},
  data() {
    return {
      status: 3,
      reqComplete: false,
      bannerList: [],
      index: 1,
      current: 0,
      showCurrent: 1,
      autoplay: true,
      goodsInfo: {},
      goodsId: '',
      shopId: '',
      goodNum: 0,
      cartList: [],
      picList: [],
      ifRefresh: false,
      shopType: ''
    }
  },
  methods: {
    onSwiper(e) {
      this.showCurrent = e.detail.current + 1;
    },
    preview(index) {
      this.$refs.previewImage.open(index); // 传入当前选中的图片地址
    },
    onLongpress() {

    },
    open() {
      this.autoplay = false;
    },
    close() {
      this.autoplay = true;
    },
    getDetail() {
      uni.showLoading()
      const $this = this;
      getGoodsDetail({
        goodsId: $this.goodsId,
      }).then((res) => {
        if (res.errno === 0) {
          const tempRes = res.data;
          $this.goodsInfo = tempRes.goodsInfo;
          $this.reqComplete = true
          $this.status = $this.goodsInfo.status
          $this.bannerList = [tempRes.goodsImg ? tempRes.goodsImg : $this.$defaultImg, ...(tempRes.publicityImgList ? tempRes.publicityImgList : [])];
          $this.picList = tempRes.goodsIntroduceImg ? tempRes.goodsIntroduceImg : []
          uni.hideLoading()
        }
      }).catch(() => {
        uni.hideLoading()
      })
    },


    //购物车列表
    async getCartList() {
      uni.showLoading()
      let data = {
        shopId: this.shopId,
        userId: uni.getStorageSync('userId'),
      }
      await shopCartList(data).then(res => {
        uni.hideLoading()
        this.cartList = res.data
        let storageList = uni.getStorageSync('cartList') ? uni.getStorageSync('cartList') : []

        this.cartList.forEach(item => {
          if (item.goodsId == this.goodsId) {
            this.goodNum = item.goodsCount
          }
          item.checked = true
          storageList.forEach(item0 => {
            if (item.goodsId == item0.goodsId) {
              item.checked = item0.checked
            }
          })

        })
      });
    },

    //购物车更新商品
    updataGoods(goodsId, goodsCount, index, callback) {
      uni.showLoading()
      let data = {
        userId: uni.getStorageSync('userId'),
        shopId: this.shopId,
        goodsId: goodsId,
        goodsCount: goodsCount
      }
      cartUpdateGoods(data).then(res => {
        this.toRefresh()
        uni.hideLoading()
        if (res.errno == 0) {

          let storageList = uni.getStorageSync('cartList') ? uni.getStorageSync('cartList') : []
          storageList.forEach(item0 => {
            if (item0.goodsId == goodsId) {
              item0.checked = true
            }
          })
          uni.setStorageSync('cartList', storageList);


          this.goodNum = goodsCount

          callback(1)
          this.getCartList();
        } else {
          uni.showToast({
            title: '操作失败',
            icon: 'none'
          });
          callback(0)

        }

      });

    },

    //购物车商品删除
    deleteGoodsById(goodsId, index, delAll) {
      uni.showLoading()
      let data = {
        userId: uni.getStorageSync('userId'),
        shopId: this.shopId,
        ids: goodsId,
      }
      deleteGoods(data).then(res => {
        this.toRefresh()
        uni.hideLoading()
        if (res.errno == 0) {
          if (!delAll) {
            this.goodNum = 0
          } else {
            this.goodNum = 0
            uni.removeStorageSync('cartList');

            this.$refs.shopCart.closePop()
            uni.showToast({
              title: '已清空',
              icon: 'none'
            });
          }
          this.getCartList();
        } else {
          uni.showToast({
            title: '删除失败',
            icon: 'none'
          });
        }
      });
    },

    updataNum: throttle(function (goodsId, goodsCount, index, event, ifNew) {
      if (goodsCount >= 100) {
        return
      }

      if (ifNew && this.cartList.length >= 50) {
        uni.showToast({
          title: '购物车内商品种类已达上限',
          icon: 'none'
        });
        return;
      }

      if (goodsCount > 0) {
        this.updataGoods(goodsId, goodsCount, index, (result) => {
          if (event && result == 1) {
            this.$refs.cartAnimation.touchOnGoods(event);
          }
        })

      } else {
        this.deleteGoodsById([goodsId], index, false)
      }
    }, 500),

    refreshCart(list) {
      this.cartList = list
    },

    toRefresh() {
      let pages = getCurrentPages();
      let prevPage = pages[pages.length - 2]?.$vm;
      prevPage ? prevPage.ifRefresh = true : ""
    },

  },
  async onLoad(option) {
    this.goodsId = option.goodsId;
    this.shopId = option.shopId;
    this.shopType = option.shopType;
    await this.getCartList();

    this.getDetail();
  },

  async onShow() {
    if (this.ifRefresh) {
      this.$refs.shopCart.closePop()
      await this.getCartList();
      this.getDetail();
      this.toRefresh()
    }
  },


}
</script>

<style lang="scss" scoped>
.no-goods {
  width: 100vw;
  height: 100vh;
  line-height: 100vh;
  color: #999999;
  text-align: center;
}

.goods-detail {
  padding-bottom: calc(constant(safe-area-inset-bottom) + 150rpx);
  padding-bottom: calc(env(safe-area-inset-bottom) + 150rpx);

  .pos-abs {
    position: absolute;
  }

  .pos-rlt {
    position: relative;
  }

  //水平居中
  .center-horizontally {
    display: flex;
    align-items: center;
  }

  //垂直居中
  .centre-horizontal {
    display: flex;
    flex-direction: column;
    align-items: center;
  }


  //水平垂直居中
  .center-all {
    display: flex;
    align-items: center;
    justify-content: center;
  }

  //底部对齐
  .bottom-align {
    display: flex;
    align-items: baseline;
  }

  .mlr20 {
    margin-left: 20rpx;
    margin-right: 20rpx;
  }

  .goods-banners {
    width: 100vw;
    height: 750rpx;

    .goods-banners-swiper {
      width: 100%;
      height: 100%;

      image {
        width: 100%;
        height: 100%;
        background: white;
      }
    }

    .goods-banner-indication {
      width: 100rpx;
      height: 46rpx;
      background: #000000;
      opacity: 0.3;
      border-radius: 23rpx;
      font-weight: bold;
      color: #FFFFFF;
      bottom: 22rpx;
      right: 20rpx;
    }
  }

  .goods-info {
    width: 710rpx;
    min-height: 226rpx;
    background: #FFFFFF;
    border-radius: 20rpx;
    font-size: 30rpx;
    font-weight: bold;
    color: #2D2D2D;
    margin-top: 20rpx;
    padding: 43rpx 28rpx 32rpx;
    display: flex;
    flex-direction: column;
    justify-content: space-between;

    .info-bootom {
      justify-content: space-between;
      margin-top: 40rpx;

      .goods-price {
        view:first-child {
          font-size: 22rpx;
          font-weight: bold;
          color: #2D2D2D;
        }

        view:last-child {
          font-size: 36rpx;
          font-weight: bold;
          color: #2D2D2D;
          margin-left: 3rpx;
        }
      }

      .add-shop-car {
        width: 160rpx;
        height: 46rpx;
        background: #3388FF;
        border-radius: 10rpx;
        font-size: 22rpx;
        line-height: 24rpx;
        color: #FFFFFF;
        padding: 0;

        view {
          margin-right: 10rpx;

          &:before {
            background: #ffffff;
            width: 14rpx;
            height: 2rpx;
            content: '';
            position: absolute;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            border-radius: 1rpx;
          }

          &:after {
            transform: rotate(90deg);
            background: #ffffff;
            width: 2rpx;
            height: 14rpx;
            content: '';
            position: absolute;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            border-radius: 1rpx;
          }
        }


      }

      .num-view {
        display: flex;
        width: 128rpx;
        height: 44rpx;
        border: 2rpx solid #e6e6e6;
        border-radius: 22rpx;

        .reduce {
          width: 40rpx;
          height: 100%;
          border-right: 1rpx solid #e6e6e6;
          position: relative;
        }

        .reduce:before,
        .plus:before {
          width: 14rpx;
          height: 2rpx;
          content: '';
          position: absolute;
          top: 50%;
          left: 50%;
          transform: translate(-50%, -50%);
          border-radius: 1rpx;
          background: #C7C7C7;
        }

        .number-view {
          width: 44rpx;
          flex: 1;
          height: 100%;
          text-align: center;
          height: 44rpx;
          display: flex;
          align-items: center;
          justify-content: center;
        }

        .number-detail {
          font-size: 22rpx;
          line-height: 22rpx;
          transform: translateY(-2rpx);
        }

        .plus {
          width: 40rpx;
          height: 100%;
          border-left: 1rpx solid #e6e6e6;
          position: relative;

          &:before {
            background: #2d2d2d;
          }

          &:after {
            transform: rotate(90deg);
            background: #2d2d2d;
            width: 2rpx;
            height: 14rpx;
            content: '';
            position: absolute;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            border-radius: 1rpx;
          }
        }

        .plus-disable {
          &:before {
            background: #C7C7C7;
          }

          &:after {
            background: #C7C7C7;
          }
        }

      }
    }
  }

  .info-title {
    font-size: 30rpx;
    font-weight: bold;
    color: #131313;
    margin-top: 23rpx;
  }

  .goods-rule {
    width: 710rpx;
    margin-top: 20rpx;
    //min-height: 130rpx;
    background: #FFFFFF;
    border-radius: 20rpx;
    padding: 30rpx 20rpx;
    color: #2D2D2D;

    .goods-specification {
      margin-top: 10rpx;
    }
  }


  .pic-list {
    padding-top: 20rpx;

    image {
      width: 750rpx;
      height: auto;
      display: block;
    }
  }
}
</style>
