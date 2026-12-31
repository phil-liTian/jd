const allCharts = [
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
    text: '路径表格',
    tips: '至少选择一个指标，不限分组数量',
    rule: {
      prop: { len: 1, limit: false },
    },
  },
  {
    type: 'pie',
    iconindex: 4,
    text: '饼图',
    tips: '只能选择一个指标，一个分组',
    rule: {
      prop: { len: 1, limit: true },
      group: { len: 1, limit: true },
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
      prop: { len: 1, limit: false },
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
  {
    type: 'map',
    hidden: true,
    iconindex: 15,
    text: '店铺热力图',
    tips: '只能选择一个指标，必须按店铺ID、店铺名称分组，同时筛选条件需要设置 “ 项目ID（店铺）、楼层ID ”',
    rule: {
      prop: { len: 1, limit: true },
      group: { len: 2, limit: true, id: ['_shop_name', '_shop_id'] },
      filter: { len: 2, limit: true, id: ['_mall_id', '_floor_id'] },
    },
  },
  {
    type: 'relation',
    iconindex: 16,
    text: '关系图',
    tips: '关系图',
    rule: {
      prop: { len: 1, limit: false },
      group: { len: 1, limit: false },
    },
  },
  {
    type: 'sankey',
    iconindex: 17,
    text: '桑基图',
    tips: '桑基图',
    rule: {
      prop: { len: 1, limit: false },
      group: { len: 0, limit: false },
    },
  },
  {
    type: 'card',
    iconindex: 18,
    text: '指标卡',
    tips: '只能选择一个指标，至多选择一个分组',
    rule: {
      prop: { len: 1, limit: true },
      group: { len: 1, limit: false, type: 'atmost' },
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
    type: 'map3d',
    iconindex: 22,
    text: '3D地图',
    tips: '不限指标数量，分组方式有且只有‘店铺ID’，多商场项目须筛选‘商场ID’',
    rule: {
      prop: { len: 1, limit: false },
      group: { len: 1, limit: true, id: ['_shop_id'] },
    },
  },
  {
    type: 'sunburst',
    iconindex: 23,
    text: '旭日图',
    tips: '只能选择一个指标，两个或两个以上分组',
    rule: {
      prop: { len: 1, limit: true },
      group: { len: 2, limit: false, type: 'atleast' },
    },
  },
  {
    type: 'customrectangle',
    iconindex: 24,
    text: '矩形堆积图',
    tips: '只能选择一个指标，不限分组数量',
    rule: {
      prop: { len: 1, limit: true },
    },
  },
  // {
  //   type: 'table_segment',
  //   iconindex: 1,
  //   text: '分群明细',
  //   tips: '仅适用于分群分析模型，方便查询分群用户明细',
  //   rule: {
  //     prop: { len: 0, limit: false },
  //   },
  // },
]
let chartTypeData = {
  allCharts: allCharts,
}

export default chartTypeData
