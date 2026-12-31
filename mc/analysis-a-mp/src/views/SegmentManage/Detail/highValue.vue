<template>
  <div class="high-value">
    <div class="title">
      <i class="iconfont iconwodequnzhong"></i>
      <h2>{{ detailInfo.name }}</h2>
    </div>
    <div class="temp-main" v-if="detailInfo.executionResult">
      <div class="num">{{ detailInfo.executionResult.count }}</div>
      <span>更新时间：{{ detailInfo.updateTime }}</span>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'

export default {
  props: ['detailInfo'],
  name: 'highValue',
  data() {
    return {}
  },
  computed: {
    ...mapState({}),
  },
  async created() {},
  methods: {},
  mounted() {},
}
</script>

<style lang="scss" scoped>
.high-value {
  margin-bottom: 20px;
  .title {
    display: flex;
    align-items: center;
    i {
      margin-right: 5px;
      color: #c0c4cc;
      font-size: 22px;
    }
    h2 {
      font-size: 18px;
      color: #244159;
    }
  }
  .temp-main {
    padding-left: 20px;
    .num {
      @include high_color1($highcolor-cheng);
      font-size: 20px;
      line-height: 50px;
    }
    span {
      color: #7b829e;
      font-size: 12px;
    }
  }
}
</style>
