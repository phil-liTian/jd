<template>
  <view class="shop-details-view">
    <ad-banner :putType="putType" :putTargetId="putTargetId" ref="adBanner"></ad-banner>

    <view class="view-stay">
      <image class="stay-img" src="https://jtminio.chudaoyi.com/hbjt-prod/a9zerikz7hc8ilr02n11.png"
             mode="scaleToFill"></image>
    </view>

    <!--V2隐藏-->
<!--    <view class="top-view">-->
<!--      <view class="service-name-view">-->
<!--        <image class="service-icon"-->
<!--               src="https://jtminio.chudaoyi.com/hbjt-prod/rx427rx8oz7c47rpmzfc.png"></image>-->
<!--        {{ serviceName }}-->
<!--      </view>-->
<!--      <view class="search-view" @tap="toSearchGoods">-->
<!--        <image class="search-icon"-->
<!--               src="https://jtminio.chudaoyi.com/hbjt-prod/u3jndkqviqa96yf7fjtu.png">-->
<!--        </image>-->
<!--        <view class="search-text">输入想要查询的商品</view>-->
<!--      </view>-->
<!--    </view>-->

    <!--V2隐藏-->
<!--    <view class="all-goods-view">-->
<!--      <scroll-view scroll-y="true" class="classify-view">-->
<!--        <view class="classify-view2">-->
<!--          <view class="classify-item"-->
<!--                :class="{'selected':index === selectedIndex,'s-0':index===selectedIndex+1,'s-1':index===selectedIndex-1}"-->
<!--                v-for="(item,index) in classifyList"-->
<!--                :key="index" @tap="selectClassify(index,item)">-->
<!--            <view class="c-view-0">-->
<!--              <view class="classify-title">{{ item.goodsCategory }}</view>-->
<!--              <view class="selected-icon" v-if="index === selectedIndex"></view>-->
<!--            </view>-->

<!--          </view>-->
<!--        </view>-->
<!--      </scroll-view>-->

<!--      <view>-->
<!--        <view class="goods-classify-title" v-if="showSortBtn">{{ goodsCategoryName }}-->
<!--&lt;!&ndash;          <view class="sort-view" @tap="toSort" v-if="goodsList" :class="{'selected':sort}">价格&ndash;&gt;-->
<!--&lt;!&ndash;            <view>&ndash;&gt;-->
<!--&lt;!&ndash;              <view class="sort-0" :class="{'selected':sort==1}"></view>&ndash;&gt;-->
<!--&lt;!&ndash;              <view class="sort-1" :class="{'selected':sort==2}"></view>&ndash;&gt;-->
<!--&lt;!&ndash;            </view>&ndash;&gt;-->
<!--&lt;!&ndash;          </view>&ndash;&gt;-->
<!--        </view>-->

<!--        <scroll-view scroll-y="true" class="goods-list-view" :scroll-top="scrollTop" @scroll="scroll"-->
<!--                     scroll-with-animation="true" @scrolltolower="listScrollLower">-->
<!--          <block v-if="goodsList.length>0">-->
<!--            <view class="goods-item" v-for="(item,index) in goodsList" @click="goDetail(item.id)" :key="index">-->
<!--              <image class="goods-img" :src="item.goodsImg?item.goodsImg:defaultImg"></image>-->
<!--              <view class="goods-info">-->
<!--                <view class="goods-name">{{ item.goodsTitle }}</view>-->
<!--                <view class="goods-bottom">-->
<!--&lt;!&ndash;                  <view class="goods-price">&ndash;&gt;-->
<!--&lt;!&ndash;                    <text style="font-size: 22rpx">￥</text>&ndash;&gt;-->
<!--&lt;!&ndash;                    {{ item.goodsPrice }}&ndash;&gt;-->
<!--&lt;!&ndash;                  </view>&ndash;&gt;-->

<!--&lt;!&ndash;                  <view class="num-view" v-if="item.num>0">&ndash;&gt;-->
<!--&lt;!&ndash;                    <view class="reduce" @tap.stop="updataNum(item.id,item.num-1,index)"></view>&ndash;&gt;-->
<!--&lt;!&ndash;                    <view class="number-view" @tap.stop="">&ndash;&gt;-->
<!--&lt;!&ndash;                      <view class="number-detail">{{ item.num }}</view>&ndash;&gt;-->
<!--&lt;!&ndash;                    </view>&ndash;&gt;-->
<!--&lt;!&ndash;                    <view class="plus" :class="{'plus-disable':item.num>=99}"&ndash;&gt;-->
<!--&lt;!&ndash;                          @tap.stop="updataNum(item.id,item.num+1,index,$event)"></view>&ndash;&gt;-->
<!--&lt;!&ndash;                  </view>&ndash;&gt;-->

<!--&lt;!&ndash;                  <view class="plus-0" @tap.stop="updataNum(item.id,1,index,$event,true)" v-else></view>&ndash;&gt;-->

<!--                </view>-->
<!--              </view>-->
<!--            </view>-->

<!--          </block>-->

<!--          <view class="no-goods" v-else>-->
<!--            暂无数据-->
<!--          </view>-->
<!--        </scroll-view>-->
<!--      </view>-->

<!--    </view>-->

<!--    <shop-cart ref="shopCart" :shopId="shopId" :shopType="goodsType" :cartList="cartList" @updataNum="updataGoods"-->
<!--               @refreshCart="refreshCart" @delAll="deleteGoodsById"></shop-cart>-->
<!--    <cart-animation ref="cartAnimation"></cart-animation>-->
  </view>
</template>

<script>

import {
  cartUpdateGoods,
  deleteGoods,
  getGoodsClassify,
  getGoodsList,
  shopCartList
} from "@/common/requestUtil/api";
import {throttle} from "@/common/util";

export default {
  data() {
    return {
      showSortBtn: false,
      goodsType: '',
      shopId: '',
      shopName: '',
      serviceName: '',
      selectedIndex: 0,
      goodsCategoryId: '',//分类id
      goodsCategoryName: '',//分类名

      sort: '',//分类 默认销量  1价格升序 2价格降序
      goodsPage: {
        pageNo: 1,
        pageSize: 20,
      },

      putType: '4',
      putTargetId: '2',
      classifyList: [],
      goodsList: [],
      cartList: [],
      scrollTop: 0,
      old: {
        scrollTop: 0
      },
      ifRefresh: false,
      defaultImg: this.$defaultImg
    }
  },
  methods: {

    //分类
    async getClassify() {
      let data = {
        shopId: this.shopId,
        goodsType: this.goodsType,
      }
      await getGoodsClassify(data).then(res => {
        this.classifyList = res.data
        this.goodsCategoryId = this.classifyList.length > 0 ? this.classifyList[0].goodsCategoryId : ''
        this.goodsCategoryName = this.classifyList.length > 0 ? this.classifyList[0].goodsCategory : ''
      });
    },

    listScrollLower() {
      this.goodsPage.pageNo++;
      this.getGoodsList(false)
    },


    //商品
    getGoodsList(ifClean) {
      if (this.goodsCategoryId == '' || this.goodsCategoryId == null) {
        uni.hideLoading();
        return
      }

      if (ifClean) {
        this.goodsPage.pageNo = 1
      }

      let data = {
        shopId: this.shopId,
        sort: this.sort,
        goodsType: this.goodsType,
        goodsCategoryId: this.goodsCategoryId,
        ...this.goodsPage
      }
      getGoodsList(data).then(res => {
        uni.hideLoading();
        this.showSortBtn = true

        this.cartList.forEach(item0 => {
          res.data.records.forEach(item => {
            if (item0.goodsId == item.id) {
              item.num = item0.goodsCount
            }
          })
        })
        if (ifClean) {
          this.goodsList = res.data.records

        } else {
          this.goodsList = [...this.goodsList, ...res.data.records];
        }

        if (res.data.records.length <= 0) {
          this.goodsPage.pageNo--;
        }


      });
    },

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
        this.toRefresh()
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

    //排序
    toSort() {
      this.sort = this.sort == '' ? 1 : this.sort == 1 ? 2 : 1
      this.getGoodsList(true);
      this.goTop();
    },

    toSearchGoods() {
      uni.navigateTo({
        url: `/pages/shop/shopGoodsSearch?shopId=${this.shopId}&goodsType=${this.goodsType}&shopName=${this.shopName}`,
      })
    },

    async selectClassify(index, item) {
      this.selectedIndex = index
      this.goodsCategoryId = item.goodsCategoryId
      this.goodsCategoryName = item.goodsCategory
      this.sort = ''
      this.getGoodsList(true);
    },


    goDetail(goodsId) {
      uni.navigateTo({
        url: `/pages/shop/goodsDetail?goodsId=${goodsId}&shopId=${this.shopId}&shopType=${this.goodsType}`
      })
    },

    scroll: function (e) {
      this.old.scrollTop = e.detail.scrollTop
    },
    goTop: function (e) {
      this.scrollTop = this.old.scrollTop
      this.$nextTick(function () {
        this.scrollTop = 0
      });
    },

    toRefresh() {
      let pages = getCurrentPages();
      let prevPage = pages[pages.length - 2]?.$vm;
      prevPage ? prevPage.ifRefresh = true : ""
    },

  },

  async onLoad(options) {
    this.shopName = options.shopName
    this.shopId = options.shopId
    this.serviceName = options.serviceAreaName
    this.goodsType = options.goodsType
    this.putTargetId = options.shopId
    uni.setNavigationBarTitle({
      title: this.shopName
    });
    this.$nextTick(function () {
          this.$refs.adBanner.getList()
        }
    )
    uni.showLoading()
    uni.removeStorageSync('cartList');
    await this.getCartList();

    await this.getClassify();

    this.getGoodsList(true);

    let shopInfo = {
      shopId: this.shopId,
      shopName: this.shopName,
      serviceName: this.serviceName,
      serviceAreaWay: options.serviceAreaWay,
      tel: options.tel
    }

    uni.setStorageSync('shopInfo', shopInfo);

  },
  async onShow() {
    if (this.ifRefresh) {
      this.$refs.shopCart.closePop()

      uni.removeStorageSync('cartList');
      await this.getCartList();

      this.getGoodsList(true);
      this.toRefresh()
    }
  },

  onHide() {
    this.ifRefresh = false
  },


}
</script>

<style lang="scss" scoped>
.shop-details-view {
  height: 100vh;
  overflow: hidden;

  .top-view {
    display: flex;
    height: 120rpx;
    align-items: center;
    padding: 0 20rpx;
    font-size: 20rpx;

    .service-name-view {
      background: white;
      height: 60rpx;
      border-radius: 30rpx;
      display: flex;
      align-items: center;
      color: #3388ff;
      padding: 0 35rpx;

      .service-icon {
        width: 20rpx;
        height: 22.4rpx;
        margin-right: 8rpx;
      }
    }

    .search-view {
      display: flex;
      flex: 1;
      height: 60rpx;
      border-radius: 30rpx;
      padding: 0 20rpx;
      align-items: center;
      margin-left: 30rpx;
      background-color: white;

      .search-icon {
        width: 31rpx;
        height: 31rpx;
      }

      .search-text {
        margin-left: 16rpx;
        color: #999999;
      }


    }
  }

  .all-goods-view {
    background: white;
    height: calc(100vh - 410rpx);
    //padding-bottom: calc(constant(safe-area-inset-bottom) + 116rpx);
    //padding-bottom: calc(env(safe-area-inset-bottom) + 116rpx);
    display: flex;

    .classify-view {
      height: 100%;
      width: 160rpx;
      background: #f2f2f2;
      padding-bottom: constant(safe-area-inset-bottom );
      padding-bottom: env(safe-area-inset-bottom);

      .classify-view2 {
        background: white;
      }

      .classify-item {
        min-height: 84rpx;
        color: #999999;
        display: flex;
        justify-content: center;
        align-items: center;
        padding: 10rpx;
        background: #f2f2f2;

        &.selected {
          background: white;
          font-weight: bold;
          color: #2d2d2d;
        }

        &.s-0 {
          border-top-right-radius: 10rpx;
        }

        &.s-1 {
          border-bottom-right-radius: 10rpx;
        }

        .c-view-0 {
          display: flex;
          align-items: center;
        }

        .classify-title {
          max-width: 117rpx;
          text-align: center;
        }

        .selected-icon {
          margin-left: 6rpx;
          width: 17rpx;
          height: 30rpx;
          background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/cgj3y6yx0jnw6ps4dcbo.png");
          background-repeat: no-repeat;
          background-size: 17rpx 17rpx;
          background-position: bottom;
        }
      }


    }

    .goods-classify-title {
      font-weight: bold;
      height: 84rpx;
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding-left: 20rpx;

      .sort-view {
        padding-right: 20rpx;
        color: #999999;
        font-size: 22rpx;
        display: flex;
        align-items: center;
        height: 100%;

        &.selected {
          color: #3388ff;
        }

        .sort-0 {
          margin-left: 7rpx;
          width: 0;
          height: 0;
          border: solid 9rpx;
          border-color: transparent transparent #999999 transparent;

          &.selected {
            border-color: transparent transparent #3388ff transparent;
          }
        }

        .sort-1 {
          margin-left: 7rpx;
          margin-top: 2rpx;
          width: 0;
          height: 0;
          border: solid 9rpx;
          border-color: #999999 transparent transparent transparent;

          &.selected {
            border-color: #3388ff transparent transparent transparent;
          }
        }
      }
    }

    .goods-list-view {
      width: 570rpx;
      background: white;
      height: calc(100% - 84rpx);
      margin-left: 20rpx;
      padding-bottom: constant(safe-area-inset-bottom );
      padding-bottom: env(safe-area-inset-bottom);


      .goods-item {
        display: flex;
        padding-bottom: 20rpx;

        .goods-img {
          background: #f2f2f2;
          width: 180rpx;
          height: 180rpx;
          border-radius: 10rpx;
        }

        .goods-info {
          width: 360rpx;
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

    .no-goods {
      height: 100%;
      font-size: 24rpx;
      color: #C7C7C7;
      display: flex;
      align-items: center;
      justify-content: center;
    }
  }

  .view-stay{
    height: calc(100vh - 290rpx);
    display: flex;
  }
  .stay-img {
    width: 309rpx;
    height: 360rpx;
    transform: scale(0.8);
    margin: auto;
  }

}
</style>
