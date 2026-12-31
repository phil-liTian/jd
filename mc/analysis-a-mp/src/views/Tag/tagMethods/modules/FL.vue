<template>
  <div class="custom-tag">
    <div class="condition-item">
      <div class="item-label">编辑规则</div>
      <div class="ruleset">
        <flBehavior ref="basicBehaviorRef" :behavior="parameter" :tagid="tagid" :metadata="metadata" />
      </div>
    </div>
  </div>
</template>

<script>
import _ from 'lodash'
import flBehavior from './components/flBehavior'

export default {
  props: ['parameter', 'metadata', 'tagid'],
  data() {
    return {}
  },
  components: { flBehavior },
  async created() {},
  methods: {
    exportParam() {
      const filter = this.$refs['basicBehaviorRef'].exportParamBehavior()
      const param = {
        category: 'user',
        hasMoment: true,
        filter,
      }
      return param
    },
  },
}
</script>

<style lang="scss" scoped>
.custom-tag {
  .condition-item {
    display: flex;
    .item-label {
      width: 73px;
      margin-right: 10px;
      text-align: right;
    }
    .ruleset {
      flex: 1;
    }
  }
}
</style>
<style lang="scss"></style>
