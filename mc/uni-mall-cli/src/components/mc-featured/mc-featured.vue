<template>
  <!--components/mc-featured/mc-featured.wxml-->
  <view class="featured-tpl" v-if="_imgUrl || _imgUrlList.length > 0" :style="_customStyle">
    <view v-if="_imgUrlList.length > 0">
      <swiper class="intswiper" :indicator-dots="_indicatorDots" circular="true" @change="mcwxSwiperChage" :autoplay="_autoplay">
        <block v-for="(item, index) in _imgUrlList" :key="index">
          <swiper-item @tap="gotoPage" :data-url="item.ResUrl">
            <image :src="item.Photo" @load="triggerLoadEvent" @error="triggerLoadEvent"></image>
          </swiper-item>
        </block>
      </swiper>
      <view class="mcwx-swiper-pg" v-if="_imgUrlList && _imgUrlList.length > 1">
        <view v-for="(item, index) in _imgUrlList" :key="index" :class="'mcwx-pg-item ' + (index == currentIndex ? 'mcwx-pg-item--active' : '')"> </view>
      </view>
    </view>
    <view v-else>
      <image class="img" :src="_imgUrl" mode="widthFix" :data-url="_linkUrl" :style="_imgcustomStyle" @tap="gotoPage" @load="triggerLoadEvent" @error="triggerLoadEvent"></image>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        _customStyle: '',
        //外部自定义样式（用于设置边距）
        _imgcustomStyle: '',
        //外部自定义图片样式
        _imgUrl: '',
        //图片url
        _imgUrlList: '',
        _linkUrl: '',
        //推荐位链接
        _needReLaunch: false,
        //跳转是否需要ReLaunch
        _indicatorDots: false,
        //是否显示点
        _autoplay: true,
        //是否自动轮播
        currentIndex: 0,
      }
    },

    components: {},
    props: {
      customStyle: {
        type: String,
        default: '',
      },
      imgCustomStyle: {
        type: String,
        default: '',
      },
      imgUrl: {
        type: String,
        default: '',
      },
      imgUrlList: {
        type: Array,
        default: () => [],
      },
      linkUrl: {
        type: String,
        default: '',
      },
      needReLaunch: {
        type: Boolean,
        default: false,
      },
    },
    watch: {
      customStyle: {
        handler: function (val) {
          this._customStyle = val
        },
        immediate: true,
      },
      imgCustomStyle: {
        handler: function (val) {
          this._imgcustomStyle = val
        },
        immediate: true,
      },
      imgUrl: {
        handler: function (val) {
          this._imgUrl = val
        },
        immediate: true,
      },
      imgUrlList: {
        handler: function (val) {
          this._imgUrlList = []
        },
        immediate: true,
        deep: true,
      },
      linkUrl: {
        handler: function (val) {
          this._linkUrl = val
        },
        immediate: true,
      },
      needReLaunch: {
        handler: function (val) {
          this._needReLaunch = val
        },
        immediate: true,
      },
    },
    methods: {
      triggerLoadEvent() {
        this.$emit('load')
      },
      gotoPage(e) {
        if (e.currentTarget.dataset.url) {
          this.$common.goRoutePage({ url: e.currentTarget.dataset.url, routeType: this._needReLaunch ? 'replaceAll' : 'push' })
        }
      },

      mcwxSwiperChage: function (e) {
        this.currentIndex = e.detail.current
      },
    },
  }
</script>
<style>
  .featured-tpl {
    background: #fff;
    position: relative;
    z-index: 10;
  }
  .featured-tpl .img {
    width: 100%;
    border-radius: 8rpx;
    height: auto;
  }

  .intswiper {
    height: 200rpx;
  }
  .intswiper image {
    width: 100%;
    border-radius: 8rpx;
    height: 200rpx;
  }

  .mcwx-swiper-pg {
    position: absolute;
    left: 0;
    width: 100%;
    bottom: 39rpx;
    text-align: center;
    height: 12rpx;
  }

  .mcwx-swiper-pg .mcwx-pg-item {
    display: inline-block;
    vertical-align: top;
    height: 10rpx;
    width: 14rpx;
    background: #e5eaee;
    margin: 0 5rpx;
    border-radius: 12rpx;
  }

  .mcwx-swiper-pg .mcwx-pg-item--active {
    width: 24rpx;
    background-color: #f5a623;
    opacity: 1;
  }
</style>
