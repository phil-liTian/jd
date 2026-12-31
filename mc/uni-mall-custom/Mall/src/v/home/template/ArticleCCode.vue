<template name="ArticleCCode">
  <mc-richtext class="xheditorReset" :text="datas.Content"></mc-richtext>
</template>

<script>
  import { mixinTemplate } from './mixin'
  export default {
    mixins: [mixinTemplate],
  }
</script>
