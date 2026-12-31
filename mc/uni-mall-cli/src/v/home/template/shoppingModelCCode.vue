<template name="shoppingModelCCode">
  <view :style="'margin-top: ' + (datas.attr && datas.attr['margin-top'] ? datas.attr['margin-top'] : '') + ';'">
    <mc-shopping-model :datas="datas"></mc-shopping-model>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  import mcShoppingModel from '../components/mc-shopping-model/mc-shopping-model.vue'
  export default {
    mixins: [mixinTemplate],
    components: {
      mcShoppingModel,
    },
  }
</script>
