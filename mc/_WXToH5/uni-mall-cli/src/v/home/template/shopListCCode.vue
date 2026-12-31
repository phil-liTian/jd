<template name="shopListCCode">
  <view class="mallhome" :style="'margin-top: ' + (datas.attr && datas.attr['margin-top'] ? datas.attr['margin-top'] : 0) + ';'">
    <mc-shopping-list></mc-shopping-list>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  import mcShoppingList from '../components/mc-shopping-list/mc-shopping-list.vue'
  export default {
    mixins: [mixinTemplate],
    components: {
      mcShoppingList,
    },
  }
</script>
