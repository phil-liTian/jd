export const useSearchFormItems = (options) => [
  {
    label: '清算期间',
    prop: 'time1',
    type: 'slot',
    labelWidth: '100',
    componentProps: {
      type: 'daterange',
      format: 'YYYY-MM-DD',
      valueFormat: 'YYYY-MM-DD',
    },
  },
  {
    label: '状态',
    prop: 'exportType',
    type: 'select',
    options: [
      {
        label: '全部',
        value: '',
      },
      {
        label: '待生成',
        value: 1,
      },
      {
        label: '生成中',
        value: 2,
      },
      {
        label: '已生成',
        value: 3,
      },
      {
        label: '生成失败',
        value: 4,
      },
    ],
    labelWidth: '100',
  },
  {
    label: '清算主体',
    prop: 'psuId',
    type: 'select',
    options,
    labelWidth: '100',
    componentProps: {
      maxlength: 10,
    },
  },
  {
    label: '清算时间',
    prop: 'time2',
    type: 'slot',
    labelWidth: '100',
    componentProps: {
      type: 'daterange',
      format: 'YYYY-MM-DD',
      valueFormat: 'YYYY-MM-DD',
    },
  },
]

export const columns = [
  {
    label: '清算单编号',
    prop: 'settlementOrder',
  },
  {
    label: '清算主体',
    prop: 'unitName',
  },
  {
    label: '清算期间',
    prop: 'startAndEnd',
    width: 300,
  },
  {
    label: '清算时间',
    prop: 'settlementTime',
    width: 160,
  },
  {
    label: '状态',
    prop: 'exportType',
    type: 'slot',
  },
  {
    label: '操作',
    prop: 'operate',
    width: 120,
    btnList: [
      {
        type: 'primary',
        label: '下载',
        code: 'upload',
      },
      {
        type: 'primary',
        label: '重新生成',
        code: 'reset',
        authCode: 'SettlementResetExportType',
      },
    ],
  },
]
