<template>
  <!-- 有详情时 鼠标悬浮 2s 显示 -->
  <div>
    <div @mouseover="handleMouseover">Hover me</div>
    <div v-if="showTips">Detail box</div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'

export default {
  props: ['item'],
  data() {
    return {
      showTips: false,
    }
  },
  async created() {},
  methods: {
    handleMouseover() {
      setTimeout(() => {
        this.showTips = true
      }, 2000)
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped></style>
