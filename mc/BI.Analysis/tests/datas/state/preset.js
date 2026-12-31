export const preset = [
  {
    groupRemark:
      '如果选择的是具体时间，则按照具体时间段进行分组，比如2016-09-15~2016-09-17按小时就会分成72组（因为三天共有72小时）；如果选择了叠加时间，如2016-09-15~2016-09-17选择小时就会将这些天的24小时数据叠加在一起分成24组。以此类推，叠加时间选择星期则只会分成七组。',
    dataTypes: ['Date'],
    modes: [
      {
        modeCode: 'Normal',
        modeName: '具体时间',
        presets: [
          { code: 'hour', name: '按小时', remark: '' },
          { code: 'day', name: '按天', remark: '' },
          { code: 'week', name: '按周', remark: '' },
          { code: 'month', name: '按月', remark: '' },
          { code: 'quarter', name: '按季度', remark: '' },
          { code: 'year', name: '按年', remark: '' },
          { code: 'hour_range', name: '按小时区间', remark: '' },
          { code: 'datediff_range', name: '自定义', remark: '按照事件发生时间距离当前时间天数划分' },
        ],
      },
      {
        modeCode: 'Aggregation',
        modeName: '叠加时间',
        presets: [
          { code: 'agg_hour', name: '小时', remark: '' },
          { code: 'agg_week', name: '星期', remark: '' },
        ],
      },
    ],
  },
  {
    groupRemark: '',
    dataTypes: ['Int', 'Double'],
    modes: [{ modeCode: '', modeName: '', presets: [{ code: 'number_range', name: '自定义', remark: '' }] }],
  },
]
