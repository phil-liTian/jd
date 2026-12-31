<template name="shoppingLimitNormalCCode">
  <view :style="'margin-top: ' + (datas.attr && datas.attr['margin-top'] ? datas.attr['margin-top'] : '') + ';'">
    <mc-shopping-limitnormal></mc-shopping-limitnormal>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  import mcShoppingLimitnormal from '../components/mc-shopping-limitnormal/mc-shopping-limitnormal.vue'
  export default {
    mixins: [mixinTemplate],
    components: {
      mcShoppingLimitnormal,
    },
  }
</script>
