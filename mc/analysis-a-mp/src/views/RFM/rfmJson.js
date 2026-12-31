const rfmModeOptions = [
  {
    label: '平均值',
    value: 'average',
  },
  {
    label: '中位数',
    value: 'median',
  },
  {
    label: '固定值',
    value: 'raw_value',
  },
  {
    label: 'TOP',
    value: 'top',
  },
  {
    label: 'TOP占比',
    value: 'top_percent',
  },
]

const rfmJson = {
  layerModeList: [
    {
      mode: 'R',
      operator: '<=',
      tips: '为高活跃度客户',
      aggregation: 'average',
      options: rfmModeOptions,
      values: [],
      direction: '',
    },
    {
      mode: 'F',
      operator: '>=',
      tips: '为高忠诚度客户',
      aggregation: 'average',
      options: rfmModeOptions,
      values: [],
      direction: '',
    },
    {
      mode: 'M',
      operator: '>=',
      tips: '为高消费客户',
      aggregation: 'average',
      options: rfmModeOptions,
      values: [],
      direction: '',
    },
  ],
  layerOctantsList: [
    {
      name: '高价值用户',
      position: '111',
    },
    {
      name: '重点保持用户',
      position: '011',
    },
    {
      name: '重点发展用户',
      position: '101',
    },
    {
      name: '重点挽留用户',
      position: '001',
    },
    {
      name: '一般价值用户',
      position: '110',
    },
    {
      name: '一般保持用户',
      position: '010',
    },
    {
      name: '一般发展用户',
      position: '100',
    },
    {
      name: '一般挽留用户',
      position: '000',
    },
  ],
}
export default rfmJson
