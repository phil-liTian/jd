<template>
  <div class="layered-mode">
    <div class="layered-mode-item" v-for="(item, index) in rfmList" :key="index">
      <span class="rfm-type">{{ item.mode }}</span>
      <el-select v-model="item.operator" size="small" disabled placeholder="请选择" style="width:60px;">
        <el-option label="≤" value="<=" />
        <el-option label="≥" value=">=" />
      </el-select>
      <el-select v-model="item.aggregation" size="small" placeholder="请选择" @change="changeAggregation(item)" style="width:100px;">
        <el-option v-for="(optitem, optidx) in item.options" :key="optidx" :label="optitem.label" :value="optitem.value" />
      </el-select>

      <template v-if="['raw_value', 'top', 'top_percent'].includes(item.aggregation)">
        <el-input v-if="['raw_value'].includes(item.aggregation)" v-model.number="item.values[0]" size="small" type="number" style="width: 100px;" />
        <el-input v-if="['top_percent'].includes(item.aggregation)" v-model.number="item.values[0]" size="small" type="number" :min="0" style="width: 100px;" />
        <el-input
          v-if="['top'].includes(item.aggregation)"
          v-model.number="item.values[0]"
          size="small"
          type="number"
          :min="0"
          style="width: 100px;"
          @input="val => handleInput(item, val)"
        />

        <span class="mar_10" v-if="['top_percent'].includes(item.aggregation)">%</span>
        <el-select
          v-if="['top', 'top_percent'].includes(item.aggregation)"
          v-model="item.direction"
          size="small"
          disabled
          placeholder="请选择"
          style="width:80px;"
        >
          <el-option value="asc" label="升序"></el-option>
          <el-option value="desc" label="降序"></el-option>
        </el-select>
      </template>

      <span class="tips">{{ item.tips }}</span>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import rfmJson from './rfmJson'

export default {
  props: ['propRule'],
  data() {
    return {
      rfmList: [],
    }
  },

  computed: {
    ...mapState({
      operator: state => state.operator,
    }),
  },
  methods: {
    init() {
      this.rfmList = _.cloneDeep(rfmJson.layerModeList)
      if (this.propRule?.events.length) {
        this.rfmList = this.rfmList.map(x => {
          const findItem = this.propRule.events.find(c => {
            return x.mode == c.mode
          })
          return {
            ...x,
            ...findItem.layer,
          }
        })
      }
    },
    changeAggregation(item) {
      this.$set(item, 'values', [])
      if (['top', 'top_percent'].includes(item.aggregation)) {
        item.direction = ['R'].includes(item.mode) ? 'asc' : 'desc'
      } else {
        item.direction = ''
      }
    },
    handleInput(item, value) {
      // 如果输入的是空字符串或者正整数，则允许；否则恢复之前的值。
      if (/^\d*$/.test(value) || value === '') {
        item.values[0] = value ? parseInt(value, 10) : ''
      } else {
        // 如果需要的话，可以在这里添加错误提示逻辑
        item.values[0] = this.toPositiveInteger(item.values[0]) // 恢复原来的值
      }
    },
    toPositiveInteger(value) {
      // 首先尝试将值转换为数字
      let num = Number(value)
      // 检查是否为 NaN 或者是负数
      if (isNaN(num) || num < 0) {
        return 0 // 或者抛出错误，取决于你的需求
      }
      // 返回绝对值并且向下取整
      return Math.floor(Math.abs(num))
    },

    exportLayer() {
      let isempty = false
      const param = {}
      this.rfmList.forEach(x => {
        if (['raw_value', 'top', 'top_percent'].includes(x.aggregation)) {
          if (!x.values.length) {
            isempty = true
          }
        }
        param[x.mode] = {
          operator: x.operator,
          aggregation: x.aggregation,
          values: x.values || [],
          direction: x.direction,
        }
      })
      if (isempty) {
        return
      } else {
        return param
      }
    },
  },
  async created() {
    this.init()
  },
}
</script>

<style lang="scss" scoped>
.layered-mode {
  .layered-mode-item {
    display: flex;
    align-items: center;
    margin-bottom: 10px;
    .rfm-type {
      display: block;
      width: 32px;
      height: 32px;
      line-height: 32px;
      text-align: center;
      background: #5f99ff;
      color: #fff;
      font-weight: bold;
      margin-right: 10px;
      border-radius: 5px;
    }
    > .el-select,
    > .el-input,
    .mar_10 {
      margin-right: 10px;
    }
  }
}
</style>
