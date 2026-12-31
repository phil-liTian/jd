<template>
  <view>
    <!-- 列表模式一 图文列表-->
    <view v-if="shopListDisplayType == 1">
      <!-- 搜索列表 -->
      <view class="shoplist" id="thelist">
        <template v-for="(item, index) in shopList">
          <view v-if="shopList.length > 0" :key="index" class="s_item_wrap">
            <view class="s_item dis_flex" @tap="gotoPage" :data-url="item.dataHref">
              <view class="pic">
                <image :src="item.logoURL"></image>
                <view v-if="item.FloorName" class="floor-tag">{{ item.FloorName }}</view>
                <view v-if="item.OpStatus && item.OpStatus != '营业中'" class="mark">
                  <text class="mark-tag">{{ item.OpStatus }}</text>
                </view>
              </view>
              <view class="caption box_flex">
                <view class="tit">
                  <text class="shopname font16">{{ item.Name }}</text>
                </view>
                <view class="infor">
                  <text v-if="item.SubCommercialTypeName" class="type">
                    {{ item.SubCommercialTypeName }}
                  </text>
                  <text class="address">{{ item.AddressExt }}</text>
                </view>
                <view class="sicons">
                  <text v-if="item.HasGroupon" class="shopicon shopicon1">团购</text>
                  <text v-if="item.HasPromotion" class="shopicon shopicon3">优惠</text>
                  <text v-if="item.HasActivity" class="shopicon shopicon2">活动</text>
                  <text v-if="item.HasResv" class="shopicon shopicon4">买单</text>
                </view>
                <view v-if="item.mapURL" class="uiconfont" :class="item.iconAddress" @tap.stop="gotoPage" :data-url="item.mapURL"></view>
              </view>
              <view class="tag1" :style="'background:' + item.ConerColor + ' !important'" v-if="item.Corner">
                {{ item.Corner }}
              </view>
            </view>
            <view v-if="item.pInfo && item.pInfo.length > 0" class="coupon"> <text class="coupon_style">卡优惠</text> {{ item.pInfo }} </view>
            <view v-if="item.ResvDes && item.ResvDes.length > 0" class="coupon"> <text class="pay_style">买单</text> {{ item.ResvDesInfo }} </view>
          </view>
        </template>
        <view v-if="sloaddata.hasLoadingText" class="loadnew">{{ sloaddata.loadText }}</view>
        <view v-if="sloaddata.hasNoDataText" class="nodata">暂无数据</view>
      </view>
    </view>

    <!-- 列表模式二 照片墙-->
    <view v-if="shopListDisplayType == 2">
      <!-- 列表 -->
      <view class="blist">
        <template v-for="(item, index) in shopList">
          <view class="item" @tap="gotoPage" :data-url="item.dataHref" :key="index" v-if="shopList.length > 0">
            <image :src="item.logoURL"></image>
            <view class="bname">{{ item.Name }}</view>
          </view>
        </template>
      </view>
      <view v-if="sloaddata.hasLoadingText" class="loadnew">{{ sloaddata.loadText }}</view>
      <view v-if="sloaddata.hasNoDataText" class="nodata">暂无数据</view>
    </view>
  </view>
</template>
<script>
  import Bus from '@/libs/utils/bus.js'
  export default {
    data() {
      return {
        shopList: [], //列表数据
        sloaddata: {
          loadText: '', //加载提醒文案
          loading: true, //是否开启加载
          pageIndex: 1,
          pageSize: 10,
          hasLoadingText: true, //显示加载提示文案
          hasNoDataText: false, //显示无数据文案
        },
        mapInfoCopy: {
          hasMapShow: false,
          mapbarStyle: '',
          mapUrl: '',
        },
      }
    },
    props: ['searchdata', 'mapInfo', 'shopListDisplayType'],
    mounted() {
      Bus.$on('getresetEvent', () => {
        this.resetDataStatus()
      })
    },
    destroyed() {
      Bus.$off('getresetEvent')
    },
    methods: {
      /**
       * 加载商户数据
       */
      async getData() {
        uni.showLoading({
          mask: true,
          title: '加载中...',
        })
        const res = await this.$axios({
          url: 'api/home/shop/GetList',
          data: {
            MallID: this.$store.getters.mid,
            BlockID: this.searchdata.blockID,
            FloorID: this.searchdata.floorID,
            CategoryID: this.searchdata.categoryID,
            Key: this.searchdata.key,
            OrderField: this.searchdata.orderField,
            pageIndex: this.sloaddata.pageIndex,
            pageSize: this.ShopListDisplayType === 1 ? 10 : 28,
          },
        })
        this.sloaddata.loading = false
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const hasMap = res.d.HasMap

          if (hasMap) {
            this.mapInfoCopy.hasMapShow = true
            this.mapInfoCopy.mapbarStyle = 'margin-right: 120rpx'
          } else {
            this.mapInfoCopy.mapbarStyle = 'margin-right: 32rpx'
          }

          this.mapInfoCopy.mapUrl = this.$store.getters.domain + 'a/map/' + this.$store.getters.mid //设置默认分类

          const result = res.d.ShopList //商户数据
          this.sloaddata.pageSize = this.ShopListDisplayType === 1 ? 10 : 28 //根据type不能修改每页加载数目

          if (result != null && result.length > 0) {
            if (result.length < this.sloaddata.pageSize) {
              this.sloaddata.loading = false
              this.sloaddata.loadText = '以上为全部'
            } else {
              this.sloaddata.loading = true
              this.sloaddata.loadText = '正在加载中...'
            }

            for (let i = 0; i < result.length; i++) {
              if (hasMap) {
                result[i].iconAddress = 'uicon-location'
                const floorID = result[i].FloorID == null ? 0 : result[i].FloorID
                result[i].mapURL = this.$store.getters.domain + 'a/map/' + this.$store.getters.mid + '/shop/p0#p=p1&mode=shop&fid=' + floorID + '&searchType=3&searchVal=' + result[i].ID
              }

              if (result[i].ShopMode === 2) {
                result[i].iconAddress = ''
              }

              result[i].dataHref = `/v/shop/detail/detail?id=${result[i].ID}`

              if (result[i].PromotionInfo && result[i].PromotionInfo.length > 0) {
                result[i].pInfo = result[i].PromotionInfo.split('<br />')
              }

              if (result[i].Logo) {
                result[i].logoURL = this.$common.formatImgUrl(result[i].Logo, 160, 160)
              } else {
                result[i].logoURL = 'https://i1.mallcoo.cn/sp_mall/77u6lae2-598b-474c-87f5-e85cc08cbe2f.png'
              }

              if (result[i].ResvDes && result[i].ResvDes.length > 0) {
                result[i].ResvDesInfo = result[i].ResvDes.split('<br />')
              }
            }

            this.shopList = this.shopList.concat(result)
            const pageIndex = ++this.sloaddata.pageIndex
            this.sloaddata.pageIndex = pageIndex
            uni.hideLoading()
          } else {
            this.sloaddata.hasLoadingText = false
            this.sloaddata.hasNoDataText = true
            this.sloaddata.loading = false
            uni.hideLoading()
          }
          Bus.$emit('getmapinfo', this.mapInfoCopy)
        } else {
          this.sloaddata.hasNoDataText = true
          this.sloaddata.loading = false
          uni.hideLoading()
          uni.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
        }
      },

      loadMore() {
        if (this.sloaddata.loading) {
          this.getData()
        }
      },

      /**
       * 初始数据状态
       */
      resetDataStatus() {
        this.sloaddata.pageIndex = 1
        this.sloaddata.loadText = ''
        this.sloaddata.loading = true
        this.shopList = []
        this.sloaddata.hasLoadingText = true
        this.sloaddata.hasNoDataText = false
      },
    },
    onReachBottom() {
      this.loadMore()
    },
  }
</script>
<style lang="scss" scoped>
  /* 商户列表 */
  /* 主内容 */
  .shoplist {
    padding: 25rpx $padlr_normal $padlr_normal;
    .s_item_wrap {
      border-radius: 16rpx;
      margin-bottom: 24rpx;
      background-color: $block-bg-white;
      box-shadow: 0 2rpx 28rpx 0rpx rgba(0, 0, 0, 0.06);

      &:first-child {
        margin-top: 0;
      }
    }

    .s_item {
      position: relative;
      padding: 24rpx;

      .pic {
        border: 1rpx $border-gray-color solid;
        width: 128rpx;
        height: 128rpx;
        position: relative;
        margin-right: 24rpx;
        border-radius: 12rpx;
        overflow: hidden;

        image {
          width: 100%;
          height: 100%;
        }
      }

      .floor-tag {
        position: absolute;
        top: 0;
        right: 0;
        z-index: 2;
        padding: 4rpx 2rpx 4rpx 6rpx;
        border-bottom-left-radius: 24rpx;
        font-size: 20rpx;
        color: $white;
        background-image: $btn-bg;
      }

      .uicon-location {
        position: absolute;
        top: 50%;
        right: 0;
        transform: translate(0, -50%);

        &:before {
          font-size: 48rpx;
          color: #ddd;
        }
      }

      .tag1 {
        display: inline-block;
        position: absolute;
        top: 0;
        right: 0;
        padding: 5rpx 10rpx;
        height: 40rpx;
        background-image: linear-gradient(-139deg, #ff9397 0%, #ffc397 100%);
        background-color: transparent !important;
        color: $white;
        border-top-right-radius: 16rpx;
        border-bottom-left-radius: 16rpx;
        @include flexform();
      }

      .mark {
        position: absolute;
        bottom: 0;
        width: 100%;
        text-align: center;
        display: block;
        line-height: 28rpx;
        background-color: #ccc;
        color: $white;
        border-radius: 0 0 6rpx 6rpx;

        .mark-tag {
          display: block;
          transform: scale(0.8);
          font-size: $font-size-base;
        }
      }
    }

    .caption {
      position: relative;
      min-width: 0;

      .shopname {
        color: $level1-font-color;
      }

      .infor {
        color: $level2-font-color;
        margin-bottom: 16rpx;
        padding-right: 40rpx;
        @extend %ellipsis;

        .type {
          display: inline-block;
          vertical-align: top;
          margin-right: 24rpx;
        }

        .address {
          max-width: 58%;
        }
      }

      .tit {
        margin-bottom: 15rpx;
        @extend %ellipsis;
        max-width: 90%;
      }
    }
  }
  .coupon .coupon_style,
  .coupon .pay_style {
    margin-right: 16rpx;
    display: inline-block;
    font-size: $h5-font-size;
    line-height: 24rpx;
    color: $white;
    padding: 4rpx 10rpx;
    border-radius: 16rpx;
    text-align: center;
  }
  .coupon {
    font-size: $h5-font-size;
    color: $level2-font-color;
    @extend %ellipsis;
    padding: 0 24rpx 24rpx;
    .coupon_style {
      background: $lg-btn-bg;
    }
    .pay_style {
      background: linear-gradient(to right, #58ab2e, #7ad24d);
    }
  }
  .shopicon {
    display: inline-block;
    padding: 4rpx 0 2rpx;
    width: 72rpx;
    border-radius: 4rpx;
    margin-right: 18rpx;
    border: 1rpx solid;
    text-align: center;
    vertical-align: middle;
    font-size: $h5-font-size;
  }
  .shopicon1 {
    border-color: #f5a064;
    color: #f5a064;
    background-color: rgba(245, 160, 100, 0.1);
  }
  .shopicon2 {
    border-color: #eb9d9c;
    color: #eb9d9c;
    background-color: rgba(245, 160, 100, 0.1);
  }
  .shopicon3 {
    border-color: #4a90e2;
    color: #4a90e2;
    background-color: #ecf3fc;
  }
  .shopicon4 {
    border-color: #67c239;
    color: #67c239;
    background-color: rgba(103, 194, 57, 0.1);
  }

  //照片墙
  .blist {
    display: flex;
    flex-wrap: wrap;
    flex-direction: row;
    justify-content: flex-start;
    padding-top: 22rpx;
    .item {
      width: 25%;
      text-align: center;
      margin-bottom: 22rpx;
      image {
        display: block;
        margin: 0 auto;
        width: 120rpx;
        height: 120rpx;
        border: 1rpx $bg-gray-color solid;
        border-radius: 10rpx;
      }
      .bname {
        display: inline-block;
        font-size: $font-size-base;
        color: #444;
        font-weight: bold;
        padding: 12rpx 0 2rpx;
        max-width: 8em;
        @extend %ellipsis;
        text-align: center;
      }
    }
  }
</style>
