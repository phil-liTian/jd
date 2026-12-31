<template name="shopWaterfallCCode">
  <!-- 瀑布流布局 -->
  <view :style="'margin-top: ' + (datas.attr && datas.attr['margin-top'] ? datas.attr['margin-top'] : '') + ';'">
    <mc-shop-waterfall :id="datas.ProductShowType == 3 ? '' : 'shop-wf'" :datas="datas"></mc-shop-waterfall>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  import mcShopWaterfall from '../components/mc-shop-waterfall/mc-shop-waterfall.vue'
  export default {
    mixins: [mixinTemplate],
    components: {
      mcShopWaterfall,
    },
  }
</script>
