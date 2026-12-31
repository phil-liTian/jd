<template>
  <view class="s-view">
    <block v-if="info">
      <uv-parse :content="info"/>
    </block>
  </view>
</template>

<script>
import {getSelectInfo} from "@/common/requestUtil/api";

export default {
  components: {},
  data() {
    return {
      info: ''
    }
  },

  onLoad() {
    this.getInfo()
  },

  methods: {
    getInfo() {
      getSelectInfo({
        dictType: 'member_level'
      }).then((res) => {
        if (res.errno === 0) {
          this.info = res.data[0].remark
        }
      })
    }
  }
}
</script>

<style lang="scss" scoped>
.s-view {
  padding: 30rpx 45rpx;
  padding-bottom: calc(constant(safe-area-inset-bottom) + 30rpx);
  padding-bottom: calc(env(safe-area-inset-bottom) + 30rpx);
}

</style>
