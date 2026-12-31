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
  },
  bridgeImgs: [
    {
      name: '内部',
      join: 'inner',
      url: '../assets/images/icon/combineinner.png',
    },
    {
      name: '左侧',
      join: 'left',
      url: '../assets/images/icon/combineleft.png',
    },
    {
      name: '右侧',
      join: 'right',
      url: '../assets/images/icon/combineright.png',
    },
    {
      name: '完全外部',
      join: 'full',
      url: '../assets/images/icon/combinefull.png',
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
}

export default datajs
