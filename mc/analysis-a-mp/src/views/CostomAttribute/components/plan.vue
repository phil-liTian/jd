<template>
  <div class="condition">
    <div class="label">执行时间：</div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
import _ from 'lodash'

export default {
  name: 'plan',
  data() {
    return {}
  },
  computed: {
    ...mapState({}),
  },
  created() {},
  methods: {},
  mounted() {
    const _this = this
  },
}
</script>

<style lang="scss" scoped>
.condition {
  display: flex;
  font-size: 14px;
  line-height: 32px;
  margin-top: 15px;
  padding-right: 10px;

  .label {
    flex-shrink: 0;
    width: 130px;
    font-size: 14px;
    text-align: right;
    margin-right: 10px;
  }
  > .label {
    font-weight: bold;
  }
}
</style>
