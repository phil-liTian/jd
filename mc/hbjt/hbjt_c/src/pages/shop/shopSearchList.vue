<template>
  <view class="search-detail-body">
    <view class="search-heard">
      <view class="heard-find-input">
        <view class="input-icon"></view>
        <input
            :maxlength="20"
            :confirm-type="'search'"
            type="text"
            focus
            @confirm="findService"
            @input="nicknameInput"
            v-model.trim="serviceArea" placeholder="输入想要查询的商品">
        <view @click="clearInput" v-if="serviceArea.length > 0" class="input-clear-body">
          <image src="https://hbjt-test.oss-cn-beijing.aliyuncs.com/rzgi6fr35fpjhi83auz0.png"
                 class="input-clear"></image>
        </view>
      </view>
    </view>
    <scroll-view class="search-detail-scroll"
                 @scrolltolower="listScrollLower"
                 scroll-y="true">
      <view class="service-area-list">
        <view v-if="serviceListAll.length > 0" class="service-item" v-for="(item,index) in serviceListAll" :key="index"
              @tap="selectService(item)">

          <view class="item-top">
            <image class="service-img" :src="item.shopPic ? item.shopPic : defaultImg"></image>
            <view class="service-info">
              <view class="service-info-title">
                <view class="service-title center-horizontally f1">
                  <view class="f1">{{ item.shopName }}</view>
                  <view class="service-distance">{{ (item.distance / 1000).toFixed(2) }} km</view>
                </view>
              </view>
              <view class="service-g">{{ item.serviceAreaName }}</view>
              <block v-if="item.couponList &&  item.couponList.length > 0">
                <view class="coupon-list">
                  <view class="discount-card-coupon center-horizontally" v-for="(it,index0) in item.couponList"
                        :key="index0">
                    <view class="center-all">券</view>
                    <view class="center-all discount-card-coupon-right">
                      <block v-if="it.couponType === 0">
                        {{ `满${it.min}减${it.discount}` }}
                      </block>
                      <block v-else>
                        {{ `满${it.min}打${Number(it.onSale * 10).toFixed(1)}折` }}
                      </block>
                    </view>
                  </view>

                </view>
              </block>

              <block v-if="item.goodsList && item.goodsList.length > 0">
                <scroll-view
                    class="scroll-goods-list"
                    :scroll-x="true"
                    :show-scrollbar="false">
                  <view class="center-horizontally">

                    <view class="goods-detail" v-for="(it,index2) in item.goodsList"
                          @click.stop="goGoodsDetail(it,item)" :key="index2">
                      <image :src="it.goodsImg?it.goodsImg:gDefaultImg" mode="aspectFill"/>
                      <view class="goods-name">{{ it.goodsTitle }}</view>
<!--                      <view class="goods-prize bottom-align">-->
<!--                        <view>￥</view>-->
<!--                        <view :style="{fontSize:it.goodsPrice.toString().length > 6 ? '19rpx' : '26rpx'}">-->
<!--                          {{ it.goodsPrice }}-->
<!--                        </view>-->
<!--                        <view>元</view>-->
<!--                      </view>-->
                    </view>


                  </view>


                </scroll-view>
              </block>
            </view>

          </view>
        </view>
        <no-more v-if="total >= 0" :title="'暂无搜索结果，请重试'" :total="total" :pageNum="pageParams.pageNum"
                 :pageSize="pageParams.pageSize"/>

      </view>

    </scroll-view>
  </view>
</template>

<script>
import {searchGoodsList} from "@/common/requestUtil/api";

export default {
  name: "searchDetail",
  data() {
    return {
      locationLat: "", //当前定位纬度
      locationLng: "", //当前定位经度
      typeId: "", //服务分类id
      serviceArea: "", //商品查询字段
      cityCode: "", //城市编码
      defaultImg: 'https://jtminio.chudaoyi.com/hbjt-prod/fn0hfvz70ig69e047jlc.png',
      pageParams: {
        pageNum: 1,
        pageSize: 20,
      },//分类列表请求参数
      serviceListAll: [],
      total: undefined,
      indexNow: 0,
      gDefaultImg: this.$defaultImg
    }
  },
  methods: {
    nicknameInput(event) {
      let value = event.target.value
      let regStr = /[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF][\u200D|\uFE0F]|[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF]|[0-9|*|#]\uFE0F\u20E3|[0-9|#]\u20E3|[\u203C-\u3299]\uFE0F\u200D|[\u203C-\u3299]\uFE0F|[\u2122-\u2B55]|\u303D|[\A9|\AE]\u3030|\uA9|\uAE|\u3030/ig;
      this.$nextTick(function () {
            this.serviceArea = value.replace(/\s+/g, '').replace(regStr, '');
          }
      )
    },
    //触底加载
    listScrollLower() {
      this.getList(1)

    },
    selectService(item) {
      uni.navigateTo({
        url: `/pages/shop/shopDetails?shopId=${item.id}&goodsType=${this.indexNow}&shopName=${item.shopName}&serviceAreaName=${item.serviceAreaName}&serviceAreaWay=${item.serviceAreaWay}&tel=${item.phone}`
      })
    },
    /**
     * @description: 去商品详情
     * @date: 2023-08-14 14:04:30
     * @params:
     */
    goGoodsDetail(goods, shop) {
      uni.navigateTo({
        url: `/pages/shop/goodsDetail?goodsId=${goods.id}&shopId=${shop.id}&shopType=${this.indexNow}`
      })
    },
    //点击键盘完成按钮
    async findService() {
      if (this.serviceArea === '') {
        return
      }
      this.pageParams.pageNum = 1;
      this.getList();
    },
    clearInput() {
      this.serviceArea = '';
      // this.pageParams.pageNum = 1;
      // this.getList();
    },
    openLoc(item) {
      uni.openLocation({
        latitude: parseFloat(item.lat),
        longitude: parseFloat(item.lng),
        name: item.serviceAreaName,
        address: item.address,
        success: function () {
        }
      });
    },

    /**
     * @description: 获取列表
     * @date: 2023-08-02 16:53:51
     * @params:
     */
    getList(type) {
      const _this = this;
      if (type !== 1) {
        uni.showLoading();
      }
      // locationLat: uni.getStorageSync('latitude'), //当前定位纬度
      //     locationLng: uni.getStorageSync('longitude'), //当前定位经度
      searchGoodsList({
        shopType: 5, //商店类型 2：便利店 5：餐饮 6：住宿
        locationLat: uni.getStorageSync('latitude'), //当前定位纬度
        locationLng: uni.getStorageSync('longitude'), //当前定位经度
        goodsTitle: this.serviceArea, //商品名称
        ..._this.pageParams,
      }).then((res) => {
        if (res.errno === 0) {
          // _this.serviceIcons = res.data.serviceList;
          _this.total = res.data.total;
          if (type === 1) {
            if (res.data.records.length > 0) {
              _this.serviceListAll = [..._this.serviceListAll, ...res.data.records];
            } else {
              _this.pageParams.pageNum--;
            }
          } else {
            _this.serviceListAll = res.data.records;
          }
          _this.pageParams.pageNum++;

        }

      }).finally(() => {
        uni.hideLoading();
      })
    }

  },
  onLoad(options) {
    if (Object.hasOwn(options, 'indexNow')) {
      this.indexNow = options.indexNow;
    }
    this.locationLat = uni.getStorageSync('latitude'); //当前定位纬度
    this.locationLng = uni.getStorageSync('longitude');
  },
}
</script>

<style lang="scss" scoped>
.search-detail-body {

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
    margin: 0 20rpx;
  }

  .f1 {
    flex: 1;
  }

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

      .input-icon {
        position: relative;
        width: 26rpx;
        height: 26rpx;
        border: 3rpx solid #C5C5C5;
        border-radius: 50%;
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


      .input-icon:after {
        position: absolute;
        content: '';
        width: 7rpx;
        height: 7rpx;
        border: 2rpx solid #C5C5C5;
        border-radius: 2rpx;
        right: -7rpx;
        bottom: -7rpx;
        box-sizing: border-box;
      }

      input {
        margin-left: 20rpx;
        width: 615rpx;
      }
    }
  }

  .search-detail-scroll {
    width: 100vw;
    height: calc(100vh - 95rpx);

    .service-area-list {
      padding: 30rpx 20rpx;

      .service-item {
        background: #FFFFFF;
        border-radius: 20rpx;
        padding: 30rpx 30rpx 0;
        margin-bottom: 20rpx;

        .item-top {
          width: 100%;
          display: flex;
          position: relative;
          padding-bottom: 30rpx;

          .service-img {
            width: 140rpx;
            height: 140rpx;
            border-radius: 15rpx;
          }

          .service-info {
            margin-left: 24rpx;
            max-width: calc(100% - 164rpx);

            .service-info-title {
              display: flex;

              .service-title {
                view:first-child {
                  font-size: 32rpx;
                  font-weight: 700;
                  color: #131313;
                }

                view:last-child {
                  color: #666666;
                }
              }

            }

            .service-g {
              color: #666666;
              font-size: 26rpx;
              margin-top: 10rpx;
            }

            .discount-card-coupon {
              display: inline-flex;
              height: 38rpx;
              //min-width: 157rpx;
              background: #FFFFFF;
              border: 1rpx solid #F34242;
              border-radius: 6rpx;
              margin-top: 15rpx;
              margin-right: 10rpx;

              view:first-child {
                width: 36rpx;
                height: 36rpx;
                background: #F34242;
                border-radius: 6rpx;
                font-size: 22rpx;
                color: #FFFFFF;
              }

              view:last-child {
                font-size: 22rpx;
                color: #F34242;
                padding: 9rpx 7rpx;
              }
            }

            .scroll-goods-list {
              width: 486rpx;
              margin-top: 20rpx;

              .goods-detail {
                width: 154rpx;
                display: flex;
                flex-direction: column;
                margin-right: 12rpx;

                image {
                  width: 154rpx;
                  height: 140rpx;
                  border-radius: 5rpx;
                  background: #F1F1F1;
                }

                .goods-name {
                  width: 154rpx;
                  font-size: 22rpx;
                  line-height: 24rpx;
                  color: #131313;
                  margin: 16rpx auto 0;
                  height: 49rpx;
                  overflow: hidden;
                  text-overflow: ellipsis;
                  display: -webkit-box;
                  word-break: break-all;
                  -webkit-line-clamp: 2;
                  -webkit-box-orient: vertical;
                }

                .goods-prize {
                  view:first-child {
                    font-size: 20rpx;
                  }

                  view:nth-child(2) {
                    font-size: 26rpx;
                    font-weight: bold;
                    margin-left: 5rpx;
                  }

                  view:last-child {
                    font-size: 20rpx;
                    margin-left: 2rpx;
                  }
                }
              }


            }

          }
        }
      }

      .none-all-body {
        width: 100vw;
        height: 80vh;
        display: flex;
        align-items: center;
        justify-content: center;
      }
    }

  }

  .coupon-list {
    display: flex;
    flex-wrap: wrap;
    overflow: hidden;
    height: 53rpx;
  }
}

</style>
