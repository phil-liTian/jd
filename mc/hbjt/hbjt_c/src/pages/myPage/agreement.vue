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

  onLoad(options) {
    let type = options.type
    if (type == 'user_agreement') {
      uni.setNavigationBarTitle({title: '用户协议'});
    } else {
      uni.setNavigationBarTitle({title: '隐私政策'});
    }
    this.getInfo(type)
  },

  methods: {
    getInfo(type) {
      getSelectInfo({
        dictType: type,
      }).then((res) => {
        if (res.errno === 0) {
          this.info = res.data[0]?.remark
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
