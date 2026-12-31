<template>
  <div class="custom-tag">
    <div class="condition-item">
      <div class="item-label">编辑规则</div>
      <div class="ruleset">
        <preferenceBehavior v-if="preMetadata" ref="basicBehaviorRef" :behavior="parameter" :tagid="tagid" :metadata="preMetadata" />
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import preferenceBehavior from './components/preferenceBehavior'
import { getLabelmodelMetadata } from '@/api/bi'

export default {
  props: ['parameter', 'tagid'],
  data() {
    return {
      preMetadata: null,
      metadata: null,
      isGroupLabel: this.$route.query.isGroupLabel == 'true', //是否集团
    }
  },
  components: { preferenceBehavior },
  computed: {
    ...mapState({
      labelmodelMeta: state => state.labelmodelMeta,
    }),
  },
  async created() {
    let actors = ['user', 'shop']
    // 事件偏好属性 元数据
    if (this.labelmodelMeta && this.labelmodelMeta.length) {
      this.preMetadata = _.cloneDeep(this.labelmodelMeta)
    } else if (!this.labelmodelMeta.length) {
      this.metadata = await getLabelmodelMetadata()
      this.$store.commit('setlabelmodelMeta', this.metadata.data)
      this.preMetadata = _.cloneDeep(this.metadata.data)
    }
    if (!this.isGroupLabel) {
      this.metadata.data.eventGroups = this.metadata.data.eventGroups
        .map(x => {
          x.events = x.events.filter(
            c => !c.projectIDs || !c.projectIDs.length || (c.projectIDs && c.projectIDs.length && c.projectIDs.includes(Number(this.$route.params.projectID)))
          )
          return x
        })
        .filter(x => x.events.length)
      this.preMetadata = _.cloneDeep(this.metadata.data)
    }
    this.preMetadata.categories = this.preMetadata.categories.filter(x => actors.includes(x.code))
  },
  methods: {
    exportParam() {
      const param = this.$refs['basicBehaviorRef'].exportParamBehavior()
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
