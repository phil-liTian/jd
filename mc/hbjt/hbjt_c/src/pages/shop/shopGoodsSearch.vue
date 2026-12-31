<template>
  <view class="goods-search">
    <view class="search-heard">
      <view class="heard-find-input">
        <image class="search-icon"
               src="https://jtminio.chudaoyi.com/hbjt-prod/u3jndkqviqa96yf7fjtu.png">
        </image>
        <input
            :maxlength="20"
            :confirm-type="'search'"
            type="text"
            @confirm="searchGoods"
            @input="goodsNameInput"
            v-model="goodsName" placeholder="输入想要查询的商品">
        <view @click="clearInput" v-if="goodsName.length > 0" class="input-clear-body">
          <image src="https://hbjt-test.oss-cn-beijing.aliyuncs.com/rzgi6fr35fpjhi83auz0.png"
                 class="input-clear"></image>
        </view>
      </view>
    </view>
    <scroll-view scroll-y="true" class="goods-list-view"
                 @scrolltolower="listScrollLower">
      <view>
        <view class="goods-item" v-for="(item,index) in goodsList" :key="index"
              @click="goDetail(item.id)">
          <image class="goods-img" :src="item.goodsImg?item.goodsImg:defaultImg"></image>
          <view class="goods-info">
            <view class="goods-name">{{ item.goodsTitle }}</view>
            <view class="goods-bottom">
<!--              <view class="goods-price">-->
<!--                <text style="font-size: 22rpx">￥</text>-->
<!--                {{ item.goodsPrice }}-->
<!--              </view>-->

<!--              <view class="num-view" v-if="item.num>0">-->
<!--                <view class="reduce" @tap.stop="updataNum(item.id,item.num-1,index)"></view>-->
<!--                <view class="number-view" @tap.stop="">-->
<!--                  <view class="number-detail">{{ item.num }}</view>-->
<!--                </view>-->
<!--                <view class="plus" :class="{'plus-disable':item.num>=99}"-->
<!--                      @tap.stop="updataNum(item.id,item.num+1,index,$event)"></view>-->
<!--              </view>-->

<!--              <view class="plus-0" @tap.stop="updataNum(item.id,1,index,$event,true)" v-else></view>-->


            </view>
          </view>
        </view>
        <view class="p-d"></view>
        <no-more node-height="70vh" :total="total" :pageNum="goodsPage.pageNo" :pageSize="goodsPage.pageSize"/>
      </view>

    </scroll-view>

<!--    <shop-cart ref="shopCart" :shopId="shopId" :shopType="goodsType" :cartList="cartList" @updataNum="updataGoods"-->
<!--               @refreshCart="refreshCart" @delAll="deleteGoodsById"></shop-cart>-->
<!--    <cart-animation ref="cartAnimation"></cart-animation>-->
  </view>
</template>

<script>

import {getGoodsByName, cartUpdateGoods, deleteGoods, shopCartList} from "@/common/requestUtil/api";
import {throttle} from "@/common/util";

export default {
  data() {
    return {
      goodsType: '',
      shopId: '',

      goodsName: '',
      goodsPage: {
        pageNo: 1,
        pageSize: 10,
      },
      goodsList: [],
      total: 0,

      cartList: [],
      cartNum: 0,
      ifRefresh: false,
      defaultImg: this.$defaultImg
    }
  },
  methods: {

    //购物车列表
    async getCartList() {
      let data = {
        shopId: this.shopId,
        userId: uni.getStorageSync('userId'),
      }
      await shopCartList(data).then(res => {
        this.cartList = res.data
        let storageList = uni.getStorageSync('cartList') ? uni.getStorageSync('cartList') : []

        this.cartList.forEach(item => {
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
        uni.hideLoading()
        if (res.errno == 0) {
          let storageList = uni.getStorageSync('cartList') ? uni.getStorageSync('cartList') : []
          storageList.forEach(item0 => {
            if (item0.goodsId == goodsId) {
              item0.checked = true
            }
          })
          uni.setStorageSync('cartList', storageList);

          if (index >= 0) {

            this.goodsList[index].num = goodsCount
          } else {
            //从购物车操作
            this.goodsList.forEach(item => {
              if (item.id == goodsId) {
                item.num = goodsCount
              }
            })
          }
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
        uni.hideLoading()
        if (res.errno == 0) {
          if (!delAll) {
            if (index >= 0) {
              this.goodsList[index].num = 0
            } else {
              //从购物车操作
              this.goodsList.forEach(item => {
                if (item.id == goodsId) {
                  item.num = 0
                }
              })
            }

          } else {
            uni.removeStorageSync('cartList');
            this.goodsList.forEach(item => {
              item.num = 0
            })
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

    searchGoods() {
      this.goodsPage.pageNo = 1;
      this.getGoodsList();
    },
    goodsNameInput(event) {
      let value = event.target.value
      let regStr = /[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF][\u200D|\uFE0F]|[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF]|[0-9|*|#]\uFE0F\u20E3|[0-9|#]\u20E3|[\u203C-\u3299]\uFE0F\u200D|[\u203C-\u3299]\uFE0F|[\u2122-\u2B55]|\u303D|[\A9|\AE]\u3030|\uA9|\uAE|\u3030/ig;
      this.$nextTick(function () {
            this.goodsName = value.replace(/\s+/g, '').replace(regStr, '');
          }
      )
    },


    clearInput() {
      this.goodsName = ''
    },

    async getGoodsList(type) {
      if (this.goodsPage.pageNo === 1) {
        uni.showLoading();
      }
      const _this = this;
      await getGoodsByName({
        shopId: this.shopId,
        goodsType: this.goodsType,
        goodsName: this.goodsName,
        ...this.goodsPage
      }).then((res) => {
        if (res.errno === 0) {
          _this.total = res.data.total;
          if (type === 1) {
            this.cartList.forEach(item0 => {
              res.data.records.forEach(item => {
                if (item0.goodsId == item.id) {
                  item.num = item0.goodsCount
                }
              })
            })
            _this.goodsList = [..._this.goodsList, ...res.data.records];
          } else {
            this.cartList.forEach(item0 => {
              res.data.records.forEach(item => {
                if (item0.goodsId == item.id) {
                  item.num = item0.goodsCount
                }
              })
            })
            _this.goodsList = res.data.records;
          }

          if (res.data.records.length <= 0) {
            _this.goodsPage.pageNo--;
          }


        }

      }).catch((res) => {

      }).finally(() => {
        uni.hideLoading();
      })
    },
    //触底加载
    listScrollLower() {
      this.goodsPage.pageNo++;
      this.getGoodsList(1);
    },
    goDetail(goodsId) {
      uni.navigateTo({
        url: `/pages/shop/goodsDetail?goodsId=${goodsId}&shopId=${this.shopId}&shopType=${this.goodsType}`
      })
    },
    toRefresh() {
      let pages = getCurrentPages();
      let prevPage = pages[pages.length - 2]?.$vm;
      prevPage ? prevPage.ifRefresh = true : ""
    },
  },

  async onLoad(options) {
    this.shopId = options.shopId
    this.goodsType = options.goodsType
    this.shopName = options.shopName

    uni.setNavigationBarTitle({
      title: this.shopName
    });

    await this.getCartList();


  },
  async onShow() {
    if (this.ifRefresh) {
      this.$refs.shopCart.closePop()
      await this.getCartList();
      this.toRefresh()
    }
  },
}
</script>

<style lang="scss" scoped>
.goods-search {
  height: 100vh;
  //background: white;

  .search-heard {
    width: 750rpx;
    height: 95rpx;
    padding: 20rpx 20rpx 15rpx;
    background: #FFFFFF;

    .heard-find-input {
      width: 710rpx;
      height: 60rpx;
      background: #F1F1F1;
      border-radius: 30rpx;
      padding: 17rpx 21rpx;
      display: flex;
      align-items: center;
      position: relative;
      border: #3388ff solid 1rpx;

      .search-icon {
        width: 31rpx;
        height: 31rpx;
      }

      .input-clear-body {
        z-index: 9999;
        position: absolute;
        width: 60rpx;
        height: 60rpx;
        display: flex;
        align-items: center;
        justify-content: flex-end;
        padding-right: 17rpx;
        top: 0;
        right: 0;

        .input-clear {
          width: 24rpx;
          height: 24rpx;
          background: #C5C5C5;
          border-radius: 50%;
        }
      }


      input {
        margin-left: 20rpx;
        width: 615rpx;
      }
    }
  }

  .goods-list-view {
    width: 100vw;
    background: #f2f2f2;
    height: calc(100vh - constant(safe-area-inset-bottom) - 95rpx);
    height: calc(100vh - env(safe-area-inset-bottom) - 95rpx);

    .p-d {
      height: 20rpx;
    }

    .goods-item {
      background: white;
      border-radius: 20rpx;
      margin: 20rpx 20rpx 0 20rpx;
      display: flex;
      align-items: center;
      padding: 25rpx 30rpx;


      .goods-img {
        background: #f2f2f2;
        width: 140rpx;
        height: 140rpx;
        border-radius: 5rpx;
      }

      .goods-info {
        flex: 1;
        height: 140rpx;
        padding: 10rpx 20rpx;
        display: flex;
        flex-direction: column;
        justify-content: space-between;
        font-weight: bold;
        color: #2d2d2d;

        .goods-name {
          overflow: hidden;
          text-overflow: ellipsis;
          display: -webkit-box;
          word-break: break-all;
          -webkit-line-clamp: 2;
          -webkit-box-orient: vertical;
        }

        .goods-bottom {
          display: flex;
          justify-content: space-between;

          .goods-price {
            font-weight: bold;
            font-size: 30rpx;
          }

          .plus-0 {
            width: 44rpx;
            height: 44rpx;
            border: 1rpx solid #e6e6e6;
            position: relative;
            border-radius: 50%;

            &:before {
              background: #2d2d2d;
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
    }
  }


}

</style>
