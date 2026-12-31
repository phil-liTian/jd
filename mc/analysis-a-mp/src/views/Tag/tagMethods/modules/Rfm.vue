<template>
  <div class="custom-tag">
    <div class="condition-item">
      <div class="item-label">指标定义</div>
      <div class="ruleset">
        <layerDefinition ref="definition" :propRule="searchParam" :metadata="metadata" source="labelbehavior" :ignoreFields="['_usersegment_name']" />
      </div>
    </div>
    <div class="condition-item">
      <div class="item-label">分层方式</div>
      <div class="ruleset">
        <layerMode ref="layer" :propRule="searchParam" />
      </div>
    </div>
    <div class="condition-item">
      <div class="item-label">分层结果</div>
      <div class="ruleset">
        <layerOctants ref="octants" :propRule="searchParam" />
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import layerDefinition from '@/views/RFM/layerDefinition'
import layerMode from '@/views/RFM/layerMode'
import layerOctants from '@/views/RFM/layerOctants'
import rfmJson from '@/views/RFM/rfmJson'

export default {
  props: ['parameter', 'metadata'],
  data() {
    return {
      searchParam: null,
    }
  },
  components: { layerDefinition, layerMode, layerOctants },
  computed: {
    ...mapState({
      operator: state => state.operator,
    }),
  },
  async created() {
    if (this.parameter && this.parameter.events) {
      this.searchParam = this.rectifySegment(JSON.parse(JSON.stringify(this.parameter)))
    } else {
      this.resetSegment()
    }
  },
  methods: {
    resetSegment() {
      this.searchParam = {
        category: 'user',
        events: [],
        octants: _.cloneDeep(rfmJson.layerOctantsList),
      }
    },
    rectifySegment(searchParam) {
      return searchParam || {}
    },

    mapToSegment() {
      let definition = this.$refs.definition.exportDefinition()
      let layer = this.$refs.layer.exportLayer()
      if (!layer) return
      let octants = this.$refs.octants.exportOctants()
      const events = definition.map(x => {
        return {
          ...x,
          layer: layer[x.mode],
        }
      })
      return {
        category: this.searchParam.category,
        events,
        octants,
      }
    },

    exportParam() {
      let searchParam = this.mapToSegment()
      if (!searchParam) {
        this.$message.warning('配置规则不完整')
        return
      }
      return searchParam
    },
  },
}
</script>

<style lang="scss" scoped>
.custom-tag {
  flex: 1;
  .condition-item {
    width: 100%;
    display: flex;
    margin-top: 5px;
    margin-bottom: 15px;
    .item-label {
      width: 73px;
      text-align: right;
      margin-right: 10px;
    }
    .el-select,
    .el-input {
      width: 500px;
    }
  }
}
</style>
<style lang="scss">
.custom-tag {
  .paging {
    .ruleitem {
      margin-left: -80px;
    }
  }
}
</style>
