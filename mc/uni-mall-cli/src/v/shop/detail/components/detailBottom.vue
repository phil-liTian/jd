<template>
  <view class="shop-footer">
    <view class="item">
      <view class="item-inner">
        <view :class="isLaud ? 'uiconfont uicon-yidianzan cur swingNew animated' : 'uiconfont uicon-dianzan'" @click="toLaud">
          <view :class="'circle ' + (isLaud ? 'animated showNew' : '')"></view>
        </view>
        <text class="bill-num">{{ laudCount }}</text>
      </view>
    </view>
    <view class="item" v-if="shopDetailData.IsComment != ''" :data-url="commentListData.addCommentUrl" @click="gotoPage">
      <view class="item-inner">
        <view class="uiconfont uicon-pinglun"></view>
        <text class="bill-num">{{ commentListData.Count }}</text>
      </view>
    </view>
    <view class="item">
      <view class="item-inner">
        <view :class="isCancel ? 'uiconfont uicon-yishoucang cur' : 'uiconfont uicon-shoucang'" @click="collection" id="cellect"></view>
        <text class="bill-num"></text>
      </view>
    </view>
    <view class="item">
      <view class="item-inner">
        <!--分享好友弹框-->
        <mc-share btntype="1" shareType="nativeShare" :shareDataGlobal="shareData"></mc-share>
      </view>
    </view>
  </view>
</template>
<script>
  import Bus from '@/libs/utils/bus.js'
  export default {
    props: {
      shopDetailData: {
        type: Object,
        default: () => {},
      },
      sid: {
        type: String,
        default: '',
      },
      shareData: {
        type: Object,
        default: () => {},
      },
    },
    data() {
      return {
        laudCount: 0, //点赞数
        isCancel: false, //是否取消收藏，true：取消；false：收藏
        isLaud: '', //点赞高亮class
        cellectClass: '', //收藏高亮class
        commentListData: {},
      }
    },
    watch: {
      sid: {
        immediate: true,
        handler(newVal) {
          if (this.token) {
            if (newVal !== '') {
              this.laudCountFun()
              this.favourite()
            }
          }
        },
      },
    },
    mounted() {
      //拿评论数据
      Bus.$on('getcommentdata', (val) => {
        this.commentListData = val
      })
    },
    destroyed() {
      Bus.$off('getcommentdata')
    },
    methods: {
      //点赞数
      async laudCountFun() {
        const res = await this.$axios({
          url: `api/home/shop/IsLaud`,
          data: {
            RID: this.sid,
            MID: this.$store.getters.mid,
            Type: 1,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const count = res.d.LaudCount

          if (count > 0 && count < 1000) {
            this.laudCount = count
          } else if (count >= 1000) {
            this.laudCount = '999+'
          }

          if (res.d.IsLaud) {
            this.isLaud = true
          }
        }
      },

      //点赞
      async toLaud() {
        if (!this.token) {
          const pageUrl = encodeURIComponent(this.$Route.fullPath)
          this.$common.goAuthPage({ url: pageUrl }) // 去登陆界面
        } else {
          const res = await this.$axios({
            url: `api/home/shop/LaudInsertAsy`,
            data: {
              RID: this.sid,
              MID: this.$store.getters.mid,
              Type: 1,
            },
          })
          if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
            this.isLaud = true //更新点赞数

            const count = res.d
            if (count > 0 && count < 1000) {
              this.laudCount = count
            } else if (count >= 1000) {
              this.laudCount = '999+'
            }
          }
        }
      },

      //是否收藏
      async favourite() {
        const res = await this.$axios({
          url: `api/home/shop/IsCollection`,
          data: {
            RID: this.sid,
            MID: this.$store.getters.mid,
            Type: 3,
          },
        })
        if (res.d) {
          //true 收藏
          this.isCancel = true
        } else {
          //false 未收藏
          this.isCancel = false
        }
      },

      //收藏
      async collection() {
        if (!this.token) {
          // 去登陆界面
          const pageUrl = this.pageUrl
          this.$common.goAuthPage({ url: pageUrl })
        } else {
          const res = await this.$axios({
            url: `api/home/shop/Favourite`,
            data: {
              RID: this.sid,
              MID: this.$store.getters.mid,
              Type: 3,
              IsCancel: this.isCancel,
            },
          })
          if (res.d) {
            this.isCancel = true
          } else {
            this.isCancel = false
          }
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  /* -固底菜单 */
  .shop-footer {
    background-color: $block-bg-white;
    position: fixed;
    bottom: 0;
    padding: 10rpx 32rpx;
    @include iphoneBottom(padding-bottom, 10rpx);
    left: 0;
    width: 100%;
    border-top: 1rpx $border-gray-color solid;
    z-index: 3;
    @include flexform(2);
    overflow: hidden;

    .item {
      text-align: center;
      font-size: $h4-font-size;

      button {
        padding: 0;
      }

      .uiconfont {
        &::before {
          font-size: 44rpx;
          color: $level1-font-color;
        }
        &.cur::before {
          color: $theme-color;
        }
      }
      .uicon-shoucang::before,
      .uicon-yishoucang::before {
        font-size: 50rpx;
      }
      .circle {
        opacity: 0;
        position: absolute;
        right: -8rpx;
        top: -8rpx;
        content: '';
        width: 8rpx;
        height: 8rpx;
        border-radius: 100%;
        background: $theme-color;
      }
    }
    .animated {
      animation-duration: 1s;
      animation-fill-mode: both;
    }
    @keyframes swingNew {
      20% {
        transform: rotate(-20deg);
      }
      to {
        transform: rotate(0deg);
      }
    }
    .swingNew {
      animation-name: swingNew;
    }
    @keyframes showNew {
      50% {
        opacity: 1;
      }
      to {
        opacity: 0;
      }
    }
    .showNew {
      animation-name: showNew;
    }
    .item-inner {
      position: relative;
    }

    .bill-num {
      font-size: $h4-font-size;
      color: $level2-font-color;
      position: absolute;
      top: -10rpx;
      left: 125%;
    }
  }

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
        color: $level1-font-color;
        font-weight: bold;
        padding: 12rpx 0 2rpx;
        max-width: 8em;
        @extend %ellipsis;
        text-align: center;
      }
    }
  }
  @keyframes zoomIn {
    0% {
      opacity: 0;
    }
    50% {
      opacity: 1;
    }
  }
  @keyframes zoomOut {
    0% {
      opacity: 1;
    }
    50% {
      opacity: 0;
      -webkit-transform: scale3d(0.3, 0.3, 0.3);
      transform: scale3d(0.3, 0.3, 0.3);
    }
    to {
      opacity: 0;
    }
  }
  .zoomIn {
    animation-name: zoomIn;
  }
  .zoomOut {
    animation-name: zoomOut;
  }
  .animated {
    animation-duration: 1s;
    animation-fill-mode: both;
  }
</style>
