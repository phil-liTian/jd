<template name="shoppingLimitCCode">
  <view :style="'margin-top: ' + (datas.attr && datas.attr['margin-top'] ? datas.attr['margin-top'] : '') + ';'">
    <mc-shopping-limit></mc-shopping-limit>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  import mcShoppingLimit from '../components/mc-shopping-limit/mc-shopping-limit.vue'
  export default {
    mixins: [mixinTemplate],
    components: {
      mcShoppingLimit,
    },
  }
</script>
