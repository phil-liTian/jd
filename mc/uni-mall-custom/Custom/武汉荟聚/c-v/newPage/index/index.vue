<template>
  <view :style="wrapStyle">
    <mc-head title="新页面"></mc-head>
    我爱你中国
    亲爱的母亲
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import { formatTime } from '@/c-extra/util'
  export default {
    data() {
      return {}
    },
    onLoad() {
      const completeDate = formatTime(new Date()).completeDate
      console.log(completeDate)
    },
    onShow() {},
    computed: {
      ...mapGetters(['mid']),
    },
    methods: {},
  }
</script>

<style lang="scss" scoped>
</style>
