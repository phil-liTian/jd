<template>
  <div class="search" v-if="searchParam">
    <div class="condition">
      <div class="label">基础信息：</div>
      <div class="basicinfo" v-if="basicinfors">
        <div class="rowlist">
          <div class="label"><span class="required">*</span>中文标题：</div>
          <el-input size="small" v-model="basicinfors.nameCN" @input="onNameChanged"></el-input>
        </div>
        <div class="rowlist">
          <div class="label">英文标题：</div>
          <el-input size="small" v-model="basicinfors.nameEN" @input="onNameChanged"></el-input>
        </div>
      </div>
    </div>
    <div class="condition" v-if="behaviorMeta">
      <div class="label rulelabel">模型规则：</div>
      <div class="condition-r">
        <div class="condition-item">
          <div class="label">指标定义：</div>
          <div class="ruleset">
            <layerDefinition ref="definition" :propRule="searchParam" source="behavior" />
          </div>
        </div>
        <div class="condition-item">
          <div class="label">分层方式：</div>
          <div class="ruleset">
            <layerMode ref="layer" :propRule="searchParam" />
          </div>
        </div>
        <div class="condition-item">
          <div class="label">分层结果：</div>
          <div class="ruleset">
            <layerOctants ref="octants" :propRule="searchParam" />
          </div>
        </div>
      </div>
    </div>
    <div class="search-button" v-if="system == 'bi'">
      <el-button type="primary" size="small" @click="onSearch">查询</el-button>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import layerDefinition from '@/views/RFM/layerDefinition'
import layerMode from '@/views/RFM/layerMode'
import layerOctants from '@/views/RFM/layerOctants'
import rfmJson from './rfmJson'

export default {
  props: ['basicinfors', 'parameter'],
  data() {
    return {
      searchParam: null,
    }
  },
  components: { layerDefinition, layerMode, layerOctants },
  computed: {
    ...mapState({
      operator: state => state.operator,
      behaviorMeta: state => state.behaviorMeta,
      system: state => state.system,
    }),
  },
  async created() {
    if (this.parameter) {
      this.searchParam = this.rectifySegment(JSON.parse(JSON.stringify(this.parameter)))
    } else {
      this.resetSegment()
    }
  },
  methods: {
    onNameChanged() {
      this.$emit('onNameChanged', this.basicinfors)
    },
    onSearch() {
      let searchParam = this.mapToSegment()
      if (!searchParam) {
        this.$message.warning('配置规则不完整')
        return
      }
      this.$emit('onSearch', searchParam)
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
    mapToFilter(filter) {
      if (filter == null) return null
      let conditions = this.mapToConditions(filter.conditions)
      if (conditions.length == 0) return null
      return {
        operator: filter.operator,
        conditions: conditions,
      }
    },
    mapToBehavior(behavior) {
      let events = behavior.events
      if (events.length == 0) return null

      events = events.map(x => {
        return {
          id: x.id,
          mode: x.mode,
          filter: this.mapToFilter(x.filter),
          groups: x.groups,
          measure: x.measure,
          hasDone: x.done == 'done',
          timeRange: x.timeRange,
        }
      })
      return {
        operator: behavior.operator,
        events: events,
      }
    },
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
  },
  mounted() {
    const self = this
    self.Event &&
      self.Event.$on('rfmSearch', function() {
        self.onSearch()
      })
  },
  destroyed() {
    this.Event.$off('rfmSearch')
  },
}
</script>

<style lang="scss" scoped>
.condition {
  display: flex;
  font-size: 14px;
  line-height: 32px;
  margin-top: 15px;
  .condition-r {
    flex: 1;
  }
  .condition-item {
    flex: 1;
    display: flex;
    padding-top: 5px;
    padding-bottom: 20px;
    margin-bottom: 20px;
    border-bottom: 1px solid #f2f2f2;
    &:last-of-type {
      border-bottom: 0;
      padding-bottom: 0;
      margin-bottom: 0;
    }
    > label {
      line-height: 32px;
    }
  }
  .eventName {
    width: 180px;
    input {
      cursor: pointer;
    }
  }
  > .label {
    flex-shrink: 0;
    width: 110px;
    font-size: 14px;
    text-align: right;
    margin-right: 10px;
    font-weight: bold;
  }
  > .label.rulelabel {
    line-height: 40px;
  }
  .basicinfo {
    flex: 1;
    padding-bottom: 5px;
    .rowlist {
      flex: 1;
      display: flex;
      margin-bottom: 10px;
      .label {
        width: 80px;
        text-align: right;
        margin-right: 10px;
        > span.required {
          color: red;
        }
      }
      .el-input,
      .el-select,
      .el-cascader {
        width: 300px;
      }
      .el-textarea {
        width: 506px;
      }
    }
  }
  .ruleset {
    flex: 1;
    width: calc(100% - 110px);
    .ruletitle {
      height: 40px;
      font-size: 14px;
      line-height: 40px;
      background: #f5f7fa;
      padding-left: 15px;
      border-bottom: 1px solid #ebeef5;
    }
    .ruleentity {
      padding: 15px 0 0 50px;
    }
    .rulebehavior {
      padding: 15px 0 0 25px;
    }
    .ruleitem {
      border: 1px solid #e9ecef;
      border-radius: 4px;
      margin-bottom: 20px;
      padding-bottom: 15px;
    }
  }
}
.search-button {
  margin-top: 15px;
  margin-bottom: 10px;
  .el-button {
    width: 64px;
    margin-left: 190px;
    border-radius: 20px;
  }
}
</style>
