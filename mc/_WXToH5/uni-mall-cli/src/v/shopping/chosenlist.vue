<template>
  <view>
    <mc-head :title="parentName" backdelta="1" homeurl="123"></mc-head>
    <!-- 列表 -->
    <mescroll-uni ref="mescrollRef" @init="mescrollInit" @up="upCallback" @down="downCallback" :top="navigationBarHeight + 'px'">
      <view class="list-area">
        <view class="list-type1">
          <!-- list-type1 矩阵模式 -->
          <view v-for="(item, index) in shopList" :key="index" :class="'shop-item ' + (item.StoreCount == 0 && !item.SysfunctionResUrl ? 'disabled' : '')">
            <view @click="gotoPage" :data-url="item.pageurl">
              <view
                :class="'shop-img ' + (item.showExtantLabel ? 'extanttips' : '')"
                :style="
                  'background:' +
                  (item.Photo_Decorate ? 'url(' + item.Photo_Decorate + ') no-repeat center / 100% 100%' : '') +
                  (item.Photo_Decorate && item.img ? ',' : '') +
                  (item.img ? 'url(' + item.img + ') no-repeat center / 100% 100%' : ';')
                "
              >
                <view class="soldout">已售罄</view>
                <view v-if="!!item.goodsLable" class="goodslable">
                  <image class="goodslabelimage" :src="item.goodsLable" mode="aspectFit"></image>
                </view>
              </view>
              <view class="shop-inner">
                <view class="tit font14">{{ item.Title }}</view>
                <view class="integral font15" v-if="!item.SysfunctionResUrl">
                  <text class="cleft">
                    <text v-if="item.Point > 0"
                      >{{ item.Point }}<text class="font12">{{ jifen }}</text></text
                    >
                    <text class="money" v-if="item.Price > 0 && item.Point > 0">+{{ item.Price }}<text class="font12">元</text></text>
                    <text class="money" v-if="item.Price >= 0 && item.Point <= 0">{{ item.Price }}<text class="font12">元</text></text>
                  </text>
                  <view class="oldprice" v-if="item.MarketPrice > 0 && item.MarketPrice > item.Price"> {{ item.MarketPrice }}元</view>
                </view>
                <view class="freetags" v-if="item.PromotionTypeList != null && !item.SysfunctionResUrl"
                  ><text v-for="(promotionItem, index2) in item.PromotionTypeList" :key="index2" class="tag">{{ promotionItem.PromotionName }}</text></view
                >
              </view>
            </view>
          </view>
        </view>
      </view>
    </mescroll-uni>
  </view>
</template>

<script>
  import MescrollMixin from '@/components/mc-pull-refresh/mescroll-uni/mescroll-mixins.js'
  import MescrollUni from '@/components/mc-pull-refresh/mescroll-uni/mescroll-uni.vue'
  export default {
    mixins: [MescrollMixin],
    data() {
      return {
        parentName: '',
        cid: 0,
        shopList: [],
        jifen: '',
        upOption: {},
      }
    },
    components: { MescrollUni },
    props: {},
    onLoad: function () {
      const option = this.$Route.query
      this.cid = option.cID || option.cid || 0
      this.jifen = this.$store.getters.ext.jifen
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return Object.assign({}, this.shareData, {
        title: this.parentName,
      })
    },
    methods: {
      downCallback() {
        this.mescroll.resetUpScroll()
      },
      /*上拉加载的回调: 其中page.num:当前页 从1开始, page.size:每页数据条数,默认10 */
      upCallback(page) {
        //联网加载数据
        this.getShops(page)
      },
      // 商品列表
      async getShops(page) {
        uni.showLoading({
          title: '',
        })
        const res = await this.$axios({ url: `api/shopping/Chosen/GetList?_mid=${this.$store.getters.mid}&cid=${this.cid}`, data: {} })
        if (res.m === 1) {
          uni.hideLoading()
          let Photo_Decorate = null
          if (!this.$common.isNullOrEmpty(res.d?.ProductCategoryList[0]?.Name)) {
            Photo_Decorate = res.d.ProductCategoryList[0].Photo_Decorate
          }
          this.parentName = !this.$common.isNullOrEmpty(res?.d?.ProductCategoryList[0]?.Name) ? res.d.ProductCategoryList[0].Name : '分类列表'
          this.mescroll.endSuccess(res.d?.ProductList?.length, false)
          if (page?.num == 1) this.shopList = []
          const listN = this.shopList
          if (res.d?.ProductList?.length) {
            const goodsIds = []
            res.d.ProductList.forEach((data, index) => {
              goodsIds.push(data.ItemID)
              data.ProductId = data.ItemID
              data.img = this.$common.formatImgUrl(data.Photo, 165 * 2, 165 * 2, 1, 100, 'png')
              if (!this.$common.isNullOrEmpty(Photo_Decorate)) {
                data.Photo_Decorate = this.$common.formatImgUrl(Photo_Decorate, 165 * 2, 165 * 2, 1, 100, '_raw')
              }
              data.pageurl = `/v/shopping/detail/detail?id=${data.ItemID}`
              if (!this.$common.isNullOrEmpty(data.SysfunctionResUrl)) {
                data.pageurl = data.SysfunctionResUrl
              }
              listN.push(data)
            })
            this.$common
              .handleOrignalData(
                {
                  goodsMark: 'imageLabal',
                  goodsIds: goodsIds,
                  dataType: '',
                },
                res.d.ProductList
              )
              .then((res) => {
                this.shopList = listN
              })
          }
        } else {
          uni.hideLoading()
          uni.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
          this.mescroll.endErr()
        }
      },
    },
  }
</script>
<style>
  page {
    background: #fff;
    min-height: 100vh;
  }
</style>
<style lang="scss" scoped>
  @import './asset/common.scss';

  //列表
  .list-area {
    // margin-top: 190rpx;
    background: #fff;
    padding: 0 32rpx;

    .list-h3 {
      color: #000;
      line-height: 40rpx;
      padding: 20rpx 0;

      text {
        float: right;
      }
    }

    .list-type1 {
      overflow: hidden;

      .shop-item {
        width: 330rpx;
        float: left;
        margin-bottom: 40rpx;

        &:nth-of-type(odd) {
          margin-right: 26rpx;
        }

        .shop-img {
          width: 330rpx;
          height: 330rpx;
          border: 1px solid rgba(151, 151, 151, 0.1);
          border-radius: 16rpx;
          display: flex;
          align-items: center;
          justify-content: center;
          position: relative;
        }
        &.disabled .shop-img:before {
          content: '';
          position: absolute;
          top: 0;
          background: rgba(255, 255, 255, 0.5);
          display: block;
          width: 100%;
          height: 100%;
          z-index: 1;
        }

        .shop-inner {
          .tit {
            color: $gray-500;
            margin-top: 10rpx;
            display: -webkit-box;
            -webkit-line-clamp: 2;
            line-clamp: 2;
            -webkit-box-orient: vertical;
            text-overflow: ellipsis;
            overflow: hidden;
            height: 64rpx;
            margin-bottom: 5rpx;
          }

          .integral {
            color: $theme-color;

            .cleft {
              margin-right: 12rpx;
              font-weight: bold;
              .font12 {
                display: inline-block;
                line-height: 32rpx;
                vertical-align: middle;
              }
            }
            .money {
              display: inline-block;
              margin-right: 6rpx;
            }
          }
          .oldprice {
            color: #999;
            opacity: 0.8;
            text-decoration: line-through;
            display: inline-block;
            font-size: 24rpx;
            font-weight: normal;
          }
        }
      }
    }

    .list-type2 {
      margin-top: 20rpx;

      .shop-item {
        margin-bottom: 30rpx;
        padding-bottom: 30rpx;
        overflow: hidden;
        border-bottom: 1rpx solid $bg-gray-color;

        .shop-img {
          float: left;
          width: 180rpx;
          height: 180rpx;
          border: 1px solid rgba(151, 151, 151, 0.1);
          border-radius: 16rpx;
          display: flex;
          align-items: center;
          justify-content: center;
          position: relative;
        }
        &.disabled .shop-img:before {
          content: '';
          position: absolute;
          top: 0;
          background: rgba(255, 255, 255, 0.5);
          display: block;
          width: 100%;
          height: 100%;
          z-index: 1;
        }
        .shop-inner {
          float: left;
          width: 460rpx;
          height: 180rpx;
          margin-left: 32rpx;
          display: flex;
          align-items: center;

          .tit {
            color: $gray-500;
            line-height: 34rpx;
          }

          .integral {
            color: $theme-color;
            margin-top: 10rpx;

            text {
              margin-left: 6rpx;
            }

            .money {
              display: inline-block;
            }
          }
        }
      }
    }
    .soldout {
      background: rgba(0, 0, 0, 0.5);
      border-radius: 32px;
      width: 144rpx;
      line-height: 64rpx;
      text-align: center;
      color: #fff;
      position: absolute;
      left: 50%;
      top: 50%;
      transform: translate(-50%, -50%);
      display: none;
      z-index: 1;
    }

    .disabled {
      .shop-img image {
        opacity: 0.2;
      }
      .soldout {
        display: block !important;
      }
    }
  }
  .font15 {
    font-size: 30rpx;
  }
  .freetags {
    margin-top: 8rpx;
    .tag {
      color: #f76a49;
      border-radius: 4rpx;
      font-weight: bold;
      text-align: center;
      padding: 3rpx 5rpx 2rpx;
      display: inline-block;
      margin-right: 8rpx;
      font-size: 20rpx;
      position: relative;
      vertical-align: middle;
      line-height: 22rpx;
      &:before {
        border: 1rpx solid #f76a49;
        content: '';
        position: absolute;
        top: 0;
        left: 0;
        width: 200%;
        height: 200%;
        transform: scale(0.5);
        transform-origin: 0 0;
        box-sizing: border-box;
        border-radius: 16rpx;
      }
    }
  }
</style>
