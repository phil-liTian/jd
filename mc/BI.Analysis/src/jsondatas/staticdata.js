const datajs = {
  allColor: {
    color0: [
      ['#3AA0FF', '#45BB44', '#FACC15', '#FF6054', '#3DC2C2', '#FF8500', '#8543E0', '#5B8EE6', '#9ADE62', '#D141D9', '#3D3FCD', '#A080E6', '#DDDDDD'],
      ['#0B2766', '#143A8C', '#1D50B3', '#286DD9', '#3490FF', '#40A9FF', '#69C0FF', '#91D5FF', '#BAE7FF ', '#E6F7FF'],
    ],
    color1: [
      ['#FF8500', '#81A650', '#F78CB2', '#505BDA', '#C36DCC', '#F1655A', '#76A7F5', '#53C4E8', '#A998CA', '#EDC160', '#8FCAD6', '#85CF37', '#DDDDDD'],
      ['#613400', '#874D00', '#AD6800', '#D47105', '#FF8500', '#FFA400', '#FBD667', '#FCE58F', '#FDF1B8', '#FEFBE6'],
    ],
    color2: [
      ['#5CDBD3', '#FF94FA', '#FAF464', '#94DBFF', '#939CFF', '#FF7D72', '#7DAFFF', '#B0DD73', '#FFA4C4', '#8EE1F2', '#9BE94A', '#C48EFF', '#DDDDDD'],
      ['#00232A', '#00474F', '#006D75', '#08979C', '#12C2C1', '#36CFC9', '#5CDBD3', '#87E8DE', '#B5F5EC', '#E6FFFB'],
    ],
    color3: [
      ['#F759AB', '#67C2E3', '#C4E272', '#3AA0FF', '#505BDA', '#F1655A', '#76A7F5', '#81A650', '#F78CB2', '#8FCAD6', '#85CF37', '#B37FEB', '#DDDDDD'],
      ['#520239', '#780650', '#9E1068', '#C41D7F', '#EB2F96', '#F759AB', '#FF85C0', '#FFADD2', '#FFD6E7', '#FFF0F6'],
    ],
    color4: [
      ['#B37FEB', '#F1655A', '#EDC160', '#53C4E8', '#505BDA', '#F1655A', '#76A7F5', '#81A650', '#F78CB2', '#8FCAD6', '#85CF37', '#3AA0FF', '#DDDDDD'],
      ['#120337', '#22065E', '#391085', '#531DAB', '#722ED1', '#9255DE', '#B37FEB', '#D3ADF7', '#EFDBFF', '#F9F0FF'],
    ],
    color5: [
      ['#4472C4', '#F4B183', '#FFE699', '#C5E0B4', '#000000', '#C00000', '#00B050', '#0E2841', '#000066', '#B59143', '#85CF37', '#3AA0FF', '#DDDDDD'],
      ['#08102B', '#102252', '#1E3978', '#2F549E', '#4472C4', '#6B94D1', '#95B4DE', '#C3D5EB', '#E9F0F7', '#F0F8FF'],
    ],
  },
  bridgeImgs: [
    {
      name: '内部',
      join: 'inner',
      url: require('../assets/images/icon/combineinner.png'),
    },
    {
      name: '左侧',
      join: 'left',
      url: require('../assets/images/icon/combineleft.png'),
    },
    {
      name: '右侧',
      join: 'right',
      url: require('../assets/images/icon/combineright.png'),
    },
    {
      name: '完全外部',
      join: 'full',
      url: require('../assets/images/icon/combinefull.png'),
    },
  ],
  // 单位枚举
  unitDicts: [
    { label: '跟随系统', value: 'none' },
    { label: '万', value: 'tenthousand' },
    { label: '百万', value: 'million' },
    { label: '亿', value: 'billion' },
    { label: 'K', value: 'thousand' },
    { label: 'M', value: 'trillion' },
    { label: '不显示', value: 'display' },
  ],
  unitDictsLabel: {
    tenthousand: '万',
    million: '百万',
    billion: '亿',
    thousand: 'K',
    trillion: 'M',
  },
  // 数据过滤枚举
  filterDicts: [
    { label: '小于', value: '<' },
    { label: '小于等于', value: '<=' },
    { label: '大于', value: '>' },
    { label: '大于等于', value: '>=' },
    { label: '区间', value: '[]' },
  ],
  // 字段类型icon枚举 // 文本，日期，数值
  dataTypeIconDicts: {
    String: 'iconAa',
    Date: 'iconshijianzhongbiao',
    ID: 'iconhashjinghao',
    Int: 'iconhashjinghao',
    Double: 'iconhashjinghao',
  },
  // TOP枚举
  topDicts: [
    {
      value: 'TOP',
      label: 'TOP',
    },
    {
      value: 'TOP_RANGE',
      label: 'TOP区间',
    },
    {
      value: 'PERCENT',
      label: 'TOP占比',
    },
    {
      value: 'PERCENT_RANGE',
      label: 'TOP占比区间',
    },
  ],
  // 排序类型枚举 // 文本，日期，数值
  sortTypeIconDicts: {
    String_asc: 'icon-string-asc',
    String_desc: 'icon-string-desc',
    Date_asc: 'icon-date-asc',
    Date_desc: 'icon-date-desc',
    Number_asc: 'icon-number-asc',
    Number_desc: 'icon-number-desc',
  },

  // 切换新版文案
  checkV3Ins: [
    {
      label: '1. 新增数据集视图区域',
      desc: '页面左侧新增数据集（事件）视图区域，所选事件属性字段直观可见。',
      imgurl: '1.gif',
    },
    {
      label: '2. 指标、分组改为拖拉拽添加',
      desc: '指标、分组（维度）支持拖拉拽选择，所选字段可灵活单独配置。',
      imgurl: '2.gif',
    },
    {
      label: '3. 排序支持多条件设置',
      desc: '分组排序按照多个分组指标设置，支持不同字段类型（文本、时间、数值等）设定。',
      imgurl: '3.gif',
    },
    {
      label: '4. 筛选条件同时支持设置且、或关系',
      desc: '筛选条件同时支持“且”、“或” 设置，可满足复杂条件的数据筛选过滤。',
      imgurl: '4.gif',
    },
    {
      label: '5. 卡片标题、备注编辑方式优化',
      desc: '点击卡片标题后边的编辑标识可直接修改卡片标题、添加备注。',
      imgurl: '5.gif',
    },

    {
      label: '6. 其它细节优化',
      desc:
        '点击卡片标题右侧编辑图表，即可编辑卡片标题、添加卡片备注，卡片中若只有单事件，则默认分组、指标的前缀（事件名称）默认不显示，页面左侧菜单改为顶部导航下拉悬浮显示，用户可直接下拉选择具体分析模型',
      imgurl: '6.png',
    },
  ],
}

export default datajs
