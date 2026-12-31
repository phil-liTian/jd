<template name="floatNaviCCode">
  <mc-float-navi :buoy="datas.BuoyMenuItem"></mc-float-navi>
</template>

<script>
  import { mixinTemplate } from './mixin'
  import mcFloatNavi from '../components/mc-float-navi/mc-float-navi.vue'
  export default {
    mixins: [mixinTemplate],
    components: {
      mcFloatNavi,
    },
  }
</script>
