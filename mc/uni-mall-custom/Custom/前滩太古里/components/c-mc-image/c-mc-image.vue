<template>
  <view style="height: 100%">
    <image v-if="!showError && localSrc && !loading" class="image" lazy-load :src="localSrc" :mode="mode" :style="height ? 'height:' + height + ';' : ''"></image>
    <image v-else-if="loading && defaultSrc" class="image" :src="defaultSrc" mode="aspectFit" :style="height ? 'height:' + height + ';' : ''"></image>
    <view v-else-if="loading" class="error-image">
      <view class="error-image-text">正在加载</view>
    </view>

    <view v-if="showError && !loading" class="error-image">
      <view class="error-image-text">加载失败</view>
    </view>

    <image class="no-show-image" v-if="loading" :src="localSrc" @load="bindload" @error="errorHandler"></image>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        showError: false,
        localSrc: '',
        loading: false,
      }
    },
    props: {
      src: {
        type: String,
        default: '',
      },
      mode: {
        type: String,
        default: 'aspectFill',
      },
      height: {
        type: String,
        default: '',
      },
      defaultSrc: {
        type: String,
        default: '',
      },
    },
    watch: {
      src: {
        handler(value) {
          this.loading = true
          this.localSrc = this.dealWidthImage(value)
        },
        immediate: true,
      },
    },
    methods: {
      errorHandler() {
        this.showError = true
        this.loading = false
      },

      bindload(e) {
        this.$emit('load', {
          detail: e.detail,
        })
        this.loading = false
      },
      dealWidthImage(src = '') {
        if (src && src.indexOf('http') < 0) {
          return this.$common.formatImgUrl(src, undefined, undefined, 1, 100, '_raw')
        }
        return src
      },
    },
  }
</script>
<style lang="scss" scoped>
  .image {
    width: 100%;
    height: 100%;
  }
  .error-image {
    width: 100%;
    height: 100%;
    color: #969799;
    font-size: 14px;
    background-color: #f7f8fa;
    position: relative;
    vertical-align: middle;
    text-align: center;
    .error-image-text {
      top: 50%;
      transform: translateY(-50%);
      position: relative;
    }
  }

  .no-show-image {
    display: none;
  }
</style>
