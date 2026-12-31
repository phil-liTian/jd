<template name="empltyCCode">
  <!--空白组件-->
  <view :style="'margin-top:' + datas.MarginTop + 'px; padding-left:' + datas.MarginLeft + 'px; padding-right:' + datas.MarginRight + 'px; background-color:' + datas.BgColor + ' !important; height:' + datas.Height + 'px;'"> </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  export default {
    mixins: [mixinTemplate],
  }
</script>
