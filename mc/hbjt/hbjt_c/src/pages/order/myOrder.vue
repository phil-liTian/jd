<template>
  <view class="my-order">
    <scroll-view class="scroll-h" :scroll-x="true" :show-scrollbar="false">
      <view v-for="(tab,index) in tabLists" :key="index" class="tab-item" :id="index"
            @tap="chooseTab(index,tab.status)">
        <text class="tab-item-title" :class="tabIndex==index ? 'tab-item-title-active' : ''">
          {{ tab.serviceName }}
        </text>
        <view :class="tabIndex==index ? 'line-view' : ''"></view>
      </view>
    </scroll-view>

    <scroll-view class="order-list" scroll-y="true" @scrolltolower="listScrollLower">
      <view class="order-item" v-for="(item,index) in myOrderList " :key="index" @tap.stop="toOrderDetail(item.id)">
        <view class="title">{{ item.shopName }}
          <view class="status">{{ statusMap[item.status] }}</view>
        </view>

        <view class="service-name">{{ item.serviceAreaName }}</view>

        <view class="o-goods-view">
          <scroll-view
              class="scroll-goods-list"
              :scroll-x="true"
              :show-scrollbar="false">
            <view class="goods-list">
              <view class="img-view" v-for="(item0,index) in item.goodsList" :key="index">
                <image class="img" mode="aspectFill" :src="item0.mainPic?item0.mainPic:defaultImg"></image>
                <view class="g-num">X{{ item0.goodsCount }}</view>
              </view>
            </view>
          </scroll-view>
          <view class="all-num">
            共{{ item.goodsList|getCount }}件
            <view class="arrow-right"/>
          </view>
        </view>

        <view class="o-line"></view>

        <view class="order-time">
          下单时间：{{ item.createTime }}
          <view class="order-price">
            <text>￥</text>
            {{ item.payAmt }}
          </view>
        </view>

        <view class="buy-view">
          <button class="buy-again cu-btn" @tap.stop="toBuyAgain(item)">
            继续购买
          </button>
        </view>

      </view>
      <no-more :total="total" :pageNum="listPage.pageNum" :pageSize="listPage.pageSize"/>
    </scroll-view>
  </view>
</template>

<script>
import {orderList} from "@/common/requestUtil/api";

export default {
  data() {
    return {
      tabIndex: 0,
      status: '',
      tabLists: [
        {serviceName: '全部', status: ''},
        {serviceName: '待使用', status: 3},
        {serviceName: '已完成', status: 4},
        {serviceName: '售后退款', status: 5},
      ],

      total: 10,

      listPage: {
        pageNum: 1,
        pageSize: 20,
      },
      myOrderList: [],

      ifRefresh: false,

      statusMap: {
        0: '待支付',
        1: '已关闭',
        2: '已付款',
        3: '待使用',
        4: '已完成',
        5: '待退款',
        6: '已退款',
        7: '已拒绝退款'
      },
      defaultImg: this.$defaultImg
    }
  },
  methods: {

    getGoodsList(ifClean) {
      if (ifClean) {
        this.listPage.pageNum = 1
      }
      if (this.listPage.pageNum === 1) {
        uni.showLoading();
      }
      const that = this;
      orderList({
        orderStatus: this.status,
        ...this.listPage
      }).then((res) => {
        if (res.errno === 0) {
          that.total = res.data.total;
          if (ifClean) {
            that.myOrderList = res.data.records;
          } else {
            that.myOrderList = [...that.myOrderList, ...res.data.records];
          }
          if (res.data.records.length <= 0) {
            that.listPage.pageNum--;
          }
        }
      }).catch((res) => {
      }).finally(() => {
        uni.hideLoading();
      })
    },


    chooseTab(index, status) {
      this.tabIndex = index
      this.status = status
      this.getGoodsList(true)
    },

    listScrollLower() {
      this.listPage.pageNum++;
      this.getGoodsList(false)
    },

    toBuyAgain(item) {
      // uni.navigateTo({
      //   url: `/pages/shop/shopDetails?shopId=${id}`
      // })

      let goodsType = item.type == 0 ? 2 : item.type == 2 ? 5 : 6

      uni.navigateTo({
        url: `/pages/shop/shopDetails?shopId=${item.shopId}&goodsType=${goodsType}&shopName=${item.shopName}&serviceAreaName=${item.serviceAreaName}&serviceAreaWay=${item.serviceAreaWay}&tel=${item.shopPhone}`
      })
    },

    toOrderDetail(id) {
      uni.navigateTo({
        url: `/pages/order/orderDetails?orderId=${id}`
      })
    },
  },

  filters: {
    getCount(list) {
      let goodsCount = 0
      list.forEach(item => {
        goodsCount += item.goodsCount
      })
      return goodsCount
    }
  },

  onLoad(options) {
    this.tabIndex = options.tabIndex
    this.status = options.tabIndex == 1 ? 3 : options.tabIndex == 3 ? 5 : ''
    this.getGoodsList(true)
  },
  onShow() {
    if (this.ifRefresh) {
      this.getGoodsList(true)
    }
  },

  onHide() {
    this.ifRefresh = false
  },

}
</script>

<style lang="scss" scoped>
.my-order {
  padding: 0 20rpx;

  .scroll-h {
    width: 710rpx;
    height: 96rpx;
    flex-direction: row;
    white-space: nowrap;

    .tab-item {
      display: inline-block;
      flex-wrap: nowrap;
      width: 25%;
      height: 100%;
      padding-top: 18rpx;
      text-align: center;
    }

    .tab-item-title {
      color: #666666;
      font-size: 26rpx;
      height: 56rpx;
      line-height: 56rpx;
      flex-wrap: nowrap;
      white-space: nowrap;
    }

    .tab-item-title-active {
      color: #131313;
      font-weight: 700;
      font-size: 30rpx;

    }

    .line-view {
      background: #3388ff;
      height: 4rpx;
      width: 28rpx;
      border-radius: 2rpx;
      margin: 0 auto;
    }
  }


  .order-list {
    height: calc(100vh - 96rpx);

    .order-item {
      background: white;
      padding: 30rpx;
      border-radius: 20rpx;
      margin-bottom: 20rpx;

      .title {
        font-size: 32rpx;
        font-weight: bold;
        display: flex;
        align-items: center;
        justify-content: space-between;

        .status {
          color: #f2270c;
          font-weight: normal;
          font-size: 26rpx;
        }
      }

      .service-name {
        color: #2d2d2d;
        margin-top: 15rpx;
      }


      .o-goods-view {
        margin: 20rpx 0 25rpx;
        display: flex;
        align-items: center;
        justify-content: space-between;

        .scroll-goods-list {
          width: 525rpx;

          .goods-list {
            display: flex;

            .img-view {
              background: #f2f2f2;
              width: 120rpx;
              height: 120rpx;
              margin-right: 13rpx;
              border-radius: 20rpx;
              position: relative;

              .img {
                width: 120rpx;
                height: 120rpx;
                border-radius: 20rpx;
              }

              .g-num {
                height: 20rpx;
                min-width: 36rpx;
                line-height: 20rpx;
                padding: 0 10rpx;
                background: #999999;
                color: white;
                font-size: 14rpx;
                text-align: center;
                position: absolute;
                left: 0;
                bottom: 0;
                border-bottom-left-radius: 20rpx;
                border-top-right-radius: 14rpx;
              }
            }
          }


        }


        .all-num {
          position: relative;
          display: flex;
          align-items: center;
          height: 100rpx;
          color: #2d2d2d;

          .arrow-right {
            width: 10rpx;
            height: 17rpx;
            background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/79m7veg7pnt9szv64n0a.png");
            background-repeat: no-repeat;
            background-size: 100% 100%;
            margin-left: 9rpx;
          }
        }


      }

      .o-line {
        background: #e6e6e6;
        height: 1rpx;
        width: 100%;
      }

      .order-time {
        margin-top: 25rpx;
        color: #999999;
        display: flex;
        align-items: center;
        justify-content: space-between;

        .order-price {
          color: #2d2d2d;
          font-size: 30rpx;
          font-weight: bold;

          text {
            font-size: 22rpx;
          }
        }
      }

      .buy-view {
        margin-top: 35rpx;
        display: flex;
        justify-content: flex-end;

        .buy-again {
          width: 140rpx;
          height: 50rpx;
          padding: 0;
          font-size: 22rpx;
          font-weight: bold;
          background: #3388ff;
          color: white;
          border-radius: 10rpx;
        }

      }


    }


  }

}
</style>
