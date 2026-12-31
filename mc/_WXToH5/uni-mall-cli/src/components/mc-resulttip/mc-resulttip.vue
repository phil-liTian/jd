<template>
  <!--components/mc-resulttip/mc-resulttip.wxml-->
  <view class="mc-result-inner">
    <icon :type="iconType" :size="iconSize" :color="iconColor"></icon>
    <view v-if="statusText" class="status" :style="'color: ' + iconColor">{{ statusText }}</view>
    <view v-if="describeText" class="describe"
      ><text>{{ describeText }}</text></view
    >
    <block v-if="!isCustomSlot">
      <view :class="'mc-result-dbbtn ' + (describeText ? '' : 'mt164')" v-if="btnCount == 2">
        <button class="mc-result-btn--default" @tap="defaultBtnClick">{{ defaultBtnText }}</button>
        <button class="mc-result-btn--primary" @tap="primaryBtnClick">{{ primaryBtnText }}</button>
      </view>
      <view :class="'mc-result-onebtn mc-onebtn ' + (describeText ? '' : 'mt164')" v-if="btnCount == 1">
        <button class="mc-result-btn--primary" @tap="primaryBtnClick">{{ primaryBtnText }}</button>
      </view>
    </block>
    <block v-else>
      <slot name="btnSlot">
        <!-- 按钮slot -->
      </slot>
    </block>
  </view>
</template>

<script>
  export default {
    data() {
      return {}
    },

    components: {},
    props: {
      isCustomSlot: {
        //是否为用户自定义slot按钮
        type: Boolean,
        default: false,
      },
      btnCount: {
        //展示的按钮个数
        type: [String, Number],
        default: '2',
      },
      //icon类型, 成功：success ,失败: warn
      iconType: {
        type: String,
        default: 'success',
      },
      iconColor: {
        //icon颜色, 成功：#45bb44, 失败：#fd6a5f
        type: String,
        default: '#45bb44',
      },
      iconSize: {
        //icon大小
        type: Number,
        default: 64,
      },
      statusText: {
        //一级提示文案
        type: String,
        default: '',
      },
      describeText: {
        //二级提示文案
        type: String,
        default: '',
      },
      defaultBtnText: {
        //按钮文案1
        type: String,
        default: '',
      },
      primaryBtnText: {
        //按钮文案2
        type: String,
        default: '',
      },
    },
    externalClasses: ['mc-onebtn'],
    options: {
      multipleSlots: true, // 在组件定义时的选项中启用多slot支持
    },
    methods: {
      defaultBtnClick: function () {
        this.$emit('defaultevent')
      },
      primaryBtnClick: function () {
        this.$emit('primaryevent')
      },
    },
  }
</script>
<style lang="scss">
  .mt164 {
    margin-top: 164rpx !important;
  }
  .mc-result-inner {
    padding-top: 144rpx;
    icon {
      display: block;
      text-align: center;
    }
    .status {
      font-size: $h2-font-size;
      text-align: center;
      margin-top: 32rpx;
      word-break: break-all;
      padding: 0 48rpx;
    }
    .describe {
      font-size: $h4-font-size;
      text-align: center;
      color: $gray-300;
      margin-top: 32rpx;
      word-break: break-all;
      padding: 0 48rpx;
      line-height: 1.44;
    }
  }

  /* 结果页单-双按钮样式 */
  .mc-result-dbbtn,
  .mc-result-onebtn {
    margin-top: 64rpx;
    overflow: hidden;
    padding: 0 49rpx;
  }
  .mc-result-dbbtn button,
  .mc-result-onebtn button {
    height: 96rpx;
    line-height: 96rpx;
    text-align: center;
    font-size: $h2-font-size;
    border-radius: 48rpx;
  }
  .mc-result-dbbtn button {
    float: left;
    width: 310rpx;
  }
  .mc-result-onebtn button {
    width: 100%;
  }
  .mc-result-dbbtn button.mc-result-btn--primary,
  .mc-result-onebtn button.mc-result-btn--primary {
    background: $btn-bg;
    color: $white;
  }
  .mc-result-dbbtn button.mc-result-btn--default {
    border: 1rpx solid rgba(5, 5, 5, 0.1);
    color: $gray-500;
    margin-right: 32rpx;
    background-color: #f9f9f9;
  }
</style>
