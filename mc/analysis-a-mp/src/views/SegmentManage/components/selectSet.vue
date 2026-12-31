<template>
  <div class="select-set">
    <el-select size="small" v-model="selectSets.type" @change="changeSelect">
      <el-option v-for="(item, index) in chartTypeOptions" :value="item.value" :label="item.label" :key="index"></el-option>
    </el-select>
    <el-select size="small" v-model="selectSets.first" @change="changeSelect">
      <el-option v-for="(item, index) in firstOptions" :value="item" :label="'前' + item + '项'" :key="index"></el-option>
    </el-select>
    <el-select size="small" v-model="selectSets.liftAndLow" @change="changeSelect">
      <el-option v-for="(item, index) in liftAndLowOptions" :value="item.value" :label="item.label" :key="index"></el-option>
    </el-select>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import { selectChartTypes } from './staticData'

export default {
  name: 'selectSet',
  data() {
    return {
      selectSets: {
        type: 'bar_vertical',
        first: 10,
        liftAndLow: 'default',
      },
      chartTypeOptions: [],
      firstOptions: [],
      liftAndLowOptions: [],
    }
  },
  components: {},
  computed: {
    ...mapState({}),
  },
  async created() {
    this.init()
  },
  methods: {
    init() {
      this.chartTypeOptions = [
        {
          label: '表格',
          value: 'table',
          type: 'table',
          styleSet: selectChartTypes['table'],
        },
        {
          label: '柱图（横向）',
          value: 'bar_horizontal',
          type: 'bar',
          styleSet: selectChartTypes['bar_horizontal'],
        },
        {
          label: '柱图（竖向）',
          value: 'bar_vertical',
          type: 'bar',
          styleSet: selectChartTypes['bar_vertical'],
        },
        {
          label: '饼图',
          value: 'pie',
          type: 'pie',
          styleSet: selectChartTypes['pie'],
        },
        {
          label: '热力图',
          value: 'table_hotmap',
          type: 'table_hotmap',
          styleSet: selectChartTypes['table_hotmap'],
        },
      ]

      this.firstOptions = Array.from({ length: 10 }, (_, index) => (index + 1) * 5)

      this.liftAndLowOptions = [
        {
          label: '默认排序',
          value: 'default',
        },
        {
          label: '按人数降序',
          value: 'user_low',
        },
        {
          label: '按人数升序',
          value: 'user_lift',
        },
      ]
    },
    changeSelect() {
      this.$emit('selectChange', this.selectSets)
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.select-set {
  .el-select {
    width: 115px;
    margin-right: 10px;
  }
}
</style>
