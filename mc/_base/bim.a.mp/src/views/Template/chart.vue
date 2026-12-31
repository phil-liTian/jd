<template>
  <div class="chartbox">
    <ul v-if="chartTypes">
      <li
        v-for="(t, tidx) in chartTypes"
        :key="tidx"
        :title="t.text + '：' + t.tips"
        :style="{
          backgroundPositionX: t.selected ? 0 : '-63px',
          backgroundPositionY: -63 * (t.iconindex - 1) + 'px',
        }"
        class="dis_flex_center"
        :class="{ selected: t.selected, hideicon: t.iconindex == 21 }"
        @click="changeType(t.type)"
      />
    </ul>
  </div>
</template>

<script>
let list = [
  {
    type: 'table',
    iconindex: 1,
    text: '普通表格',
    tips: '',
    rule: {
      prop: { len: 0, limit: false },
    },
  },
  {
    type: 'table_more',
    iconindex: 2,
    text: '多表表格',
    tips: '漏斗表格',
    rule: {
      prop: { len: 1, limit: false },
    },
  },
  {
    type: 'table_hotmap',
    iconindex: 3,
    text: '热力图表格',
    tips: '热力图表格',
    rule: {
      prop: { len: 1, limit: false },
    },
  },
  {
    type: 'table_path',
    iconindex: 1,
    text: '路径表格',
    tips: '路径表格',
    rule: {
      prop: { len: 1, limit: false },
    },
  },
  {
    type: 'pie',
    iconindex: 4,
    text: '饼图',
    tips: '只能选择一个指标，不限分组数量',
    rule: {
      prop: { len: 1, limit: true },
    },
  },
  {
    type: 'line',
    iconindex: 5,
    text: '线图',
    tips: '至少选择一个指标，不限分组数量',
    rule: {
      prop: { len: 1, limit: false },
    },
  },
  {
    type: 'bar',
    iconindex: 6,
    text: '柱图',
    tips: '至少选择一个指标，不限分组数量',
    rule: {
      prop: { len: 1, limit: false },
    },
  },
  {
    type: 'biaxial_graph',
    iconindex: 7,
    text: '双轴图',
    tips: '至少选择两个指标，不限分组数量',
    rule: {
      prop: { len: 2, limit: false },
    },
  },
  {
    type: 'multiaxialBar',
    iconindex: 8,
    text: '多轴柱图',
    tips: '至少选择两个指标，不限分组数量',
    rule: {
      prop: { len: 2, limit: false },
    },
  },
  {
    type: 'multiaxialLine',
    iconindex: 9,
    text: '多轴线图',
    tips: '至少选择两个指标，不限分组数量',
    rule: {
      prop: { len: 2, limit: false },
    },
  },
  {
    type: 'bubble',
    iconindex: 10,
    text: '气泡图',
    tips: '只能选择三个指标，不限分组数量',
    rule: {
      prop: { len: 3, limit: true },
    },
  },
  {
    type: 'scatter',
    iconindex: 11,
    text: '散点图',
    tips: '只能选择两个指标，不限分组数量',
    rule: {
      prop: { len: 2, limit: true },
    },
  },
  {
    type: 'funnel',
    iconindex: 12,
    text: '漏斗图',
    tips: '只能选择漏斗组件',
    rule: {
      prop: {},
    },
  },
  {
    type: 'radar',
    iconindex: 13,
    text: '雷达图',
    tips: '至少选择三个指标，不限分组数量',
    rule: {
      prop: { len: 3, limit: false },
    },
  },
  {
    type: 'gauge',
    iconindex: 14,
    text: '计量图',
    tips: '只能选择一个指标，不能分组',
    rule: {
      prop: { len: 1, limit: true },
      group: { len: 0, limit: true },
    },
  },
  // {
  //   type: 'map',
  //   iconindex: 15,
  //   text: '店铺热力图',
  //   tips: '只能选择一个指标，按店铺名分组，按项目ID和楼层ID筛选',
  //   rule: {
  //     prop: { len: 1, limit: true },
  //     group: { id: ['shopname'] },
  //     filter: { id: ['sid', 'fid'] },
  //   },
  // },
  {
    type: 'relation',
    iconindex: 16,
    text: '关系图',
    tips: '只能选择一个指标，不能分组',
    rule: {
      prop: { len: 1, limit: true },
      group: { len: 0, limit: true },
    },
  },
  {
    type: 'sankey',
    iconindex: 17,
    text: '桑基图',
    tips: '只能选择一个指标，不能分组',
    rule: {
      prop: { len: 1, limit: true },
      group: { len: 0, limit: true },
    },
  },
  {
    type: 'card',
    iconindex: 18,
    text: '指标卡',
    tips: '只能选择一个指标，不能分组',
    rule: {
      prop: { len: 1, limit: true },
      group: { len: 0, limit: true },
    },
  },
  {
    type: 'wordcloud',
    iconindex: 19,
    text: '词云',
    tips: '只能选择一个指标，一个分组',
    rule: {
      prop: { len: 1, limit: true },
      group: { len: 1, limit: true },
    },
  },
  {
    type: 'treemap',
    iconindex: 20,
    text: '矩形树图',
    tips: '只能选择一个指标，一个分组',
    rule: {
      prop: { len: 1, limit: true },
      group: { len: 1, limit: true },
    },
  },
  {
    type: 'chinamap',
    iconindex: 21,
    text: '中国地图',
    tips: '适用于“区域”或“省份”或“城市”分组的单指标数据分析',
    rule: {
      prop: { len: 1, limit: true },
      group: { len: 1, limit: false },
    },
  },
  {
    type: 'sunburst',
    iconindex: 23,
    text: '旭日图',
    tips: '旭日图：只能选择一个指标，两个或两个以上分组',
    rule: {
      prop: { len: 1, limit: true },
      group: { len: 2, limit: false, type: 'atleast' },
    },
  },
]
export default {
  props: {
    charts: {
      type: Array,
      default: function() {
        return []
      },
    },
  },
  data() {
    var vm = this
    return {
      get chartTypes() {
        return list.map(x => {
          x.selected = vm.charts.includes(x.type) ? true : false
          return x
        })
      },
    }
  },
  created() {},
  mounted() {},
  methods: {
    changeType(type) {
      if (this.charts.includes(type)) {
        let idx = this.charts.indexOf(type)
        this.charts.splice(idx, 1)
        this.chartTypes.map(x => {
          if (x.type == type) {
            x.selected = false
          }
          return x
        })
      } else {
        let selectedCharts = this.chartTypes.filter(x => {
          if (x.type == type) {
            x.selected = true
          }
          return x.selected
        })
        this.charts.splice(0)
        selectedCharts.forEach(x => {
          this.charts.push(x.type)
        })
      }
    },
  },
}
</script>

<style lang="scss" scoped>
.chartbox {
  ul {
    display: flex;
    flex-wrap: wrap;
    margin-left: -5px;
    margin-right: -5px;
    padding-left: 7px;
    li {
      margin: 5px 5px;
      border: 1px solid #ebeef5;
      border-radius: 6px;
      width: 51px;
      height: 51px;
      cursor: pointer;
      background: url('../../assets/images/spirit0.png');
      background-size: 112px 1436px;
      &.selected {
        border: 1px solid #ff8500;
      }
      &.hideicon {
        display: none;
      }
      &.disabled {
        cursor: no-drop;
      }
    }
  }
}
</style>
