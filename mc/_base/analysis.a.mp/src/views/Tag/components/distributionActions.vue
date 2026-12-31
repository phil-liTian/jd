<template>
  <div class="distribution-actions">
    <!-- <el-select size="mini" v-model="chartType" @change="changeChartType" style="width: 120px;margin-right: 10px;">
      <el-option
        v-for="(item, index) in chartTypeOptions"
        :value="item.value"
        :label="item.label"
        :key="index"
        :disabled="item.value == 'else_chart'"
      ></el-option>
    </el-select> -->
    <el-select size="mini" v-model="pagingTop" @change="pagingChange" style="width: 120px;margin-right: 10px;">
      <el-option v-for="(item, index) in pagingOptions" :value="item.value" :label="item.label" :key="index"></el-option>
    </el-select>

    <el-select size="mini" v-model="aliasDirection" @change="pagingChange" style="width: 120px;margin-right: 10px;">
      <el-option v-for="(item, index) in aliasDirectionOptions" :value="item.value" :label="item.label" :key="index"></el-option>
    </el-select>
    <i class="el-icon-download" v-if="$commonJs._point('BI_F1008')" title="导出" @click="downExcel"></i>
  </div>
</template>

<script>
import { selectChartTypes } from './staticData'
import { downloadExcel_tagDetail } from '@/components/chartBox/downExcel.js'
export default {
  props: ['propinfo'],
  data() {
    return {
      chartTypeOptions: [],
      chartType: 'bar_horizontal',

      pagingOptions: [],
      pagingTop: 25,

      aliasDirectionOptions: [],
      aliasDirection: 'value_asc',
    }
  },
  created() {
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
          label: '环图',
          value: 'pie_ring',
          type: 'pie',
          styleSet: selectChartTypes['pie_ring'],
        },
        {
          label: '其它',
          value: 'else_chart',
          type: 'else_chart',
        },
      ]

      this.pagingOptions = [5, 10, 15, 20, 25, 30, 35, 40, 45, 50].map(x => {
        return {
          label: `前 ${x} 项`,
          value: x,
        }
      })

      this.aliasDirectionOptions = [
        {
          label: '按人数降序',
          value: 'count_desc',
        },
        {
          label: '按人数升序',
          value: 'count_asc',
        },
        {
          label: '按标签值降序',
          value: 'value_desc',
        },
        {
          label: '按标签值升序',
          value: 'value_asc',
        },
      ]
    },
    changeChartType() {
      if (this.chartType == 'else_chart') return
      this.$emit('chartTypeChange', this.chartType)
    },
    pagingChange() {
      const paging = {
        top: this.pagingTop,
        alias: this.aliasDirection.split('_')[0],
        direction: this.aliasDirection.split('_')[1],
      }
      this.$emit('pagingChange', paging)
    },
    downExcel() {
      // downloadExcel_tagDetail('用户人数分布', this.showTableData, this.showColumns, '用户人数分布')
      this.$emit('downExcel')
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.distribution-actions {
  width: 100%;
  height: 100%;
  i {
    background: #f4f6f9;
    border-radius: 4px;
    font-size: 14px;
    padding: 6px;
    display: inline-block;
    @include high_color1($highcolor-cheng);
    cursor: pointer;
  }
}
</style>
