export const useSearchFormItems = (options) => [
  {
    label: '清算期间',
    prop: 'Period',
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
    prop: 'LdStatus',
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
    prop: 'LdSubjectId',
    type: 'select',
    options,
    labelWidth: '100',
    componentProps: {
      maxlength: 10,
    },
  },
  {
    label: '清算时间',
    prop: 'OrderTime',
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
    prop: 'No',
  },
  {
    label: '清算主体',
    prop: 'LdSubjectName',
  },
  {
    label: '清算期间',
    prop: 'startAndEnd',
    width: 300,
  },
  {
    label: '清算时间',
    prop: 'CreateTime',
    width: 160,
  },
  {
    label: '状态',
    prop: 'LdStatus',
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
export const fileTag = {
  1: '券清算表',
  2: '券清算明细表',
}
