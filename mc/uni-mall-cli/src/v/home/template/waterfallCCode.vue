<template name="waterfallCCode">
  <!-- 瀑布流布局 -->
  <view class="wf-content" :style="'margin-top: ' + datas.attr['margin-top'] + '; padding-left: ' + datas.attr['padding-left'] + ';padding-right: ' + datas.attr['padding-right']">
    <view class="left" :style="'padding-right:' + datas.attr['between']">
      <view
        v-for="(item, index) in datas.leftArr"
        :key="index"
        :data-url="item.Url"
        @click="gotoPage"
        :style="'border-radius: ' + datas.attr['sub-border-radius'] + ';margin-top:' + datas.attr['margin-between'] + ';border:' + datas.attr['sub-border']"
        class="list"
      >
        <image mode="widthFix" :src="item.Photo"></image>
      </view>
    </view>
    <view class="right" :style="'padding-left:' + datas.attr['between']">
      <view
        v-for="(item, index) in datas.rightArr"
        :key="index"
        :data-url="item.Url"
        @click="gotoPage"
        :style="'border-radius: ' + datas.attr['sub-border-radius'] + ';margin-top:' + datas.attr['margin-between'] + ';border:' + datas.attr['sub-border']"
        class="list"
      >
        <image mode="widthFix" :src="item.Photo"></image>
      </view>
    </view>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  export default {
    mixins: [mixinTemplate],
  }
</script>
