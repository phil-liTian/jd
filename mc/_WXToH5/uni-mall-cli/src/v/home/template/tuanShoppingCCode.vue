<template name="tuanShoppingCCode">
  <view :style="'margin-top: ' + (datas.attr && datas.attr['margin-top'] ? datas.attr['margin-top'] : '') + ';'">
    <mc-shopping-tuan :BgColor="datas.BgColor"></mc-shopping-tuan>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  import mcShoppingTuan from '../components/mc-shopping-tuan/mc-shopping-tuan.vue'
  export default {
    mixins: [mixinTemplate],
    components: {
      mcShoppingTuan,
    },
  }
</script>
