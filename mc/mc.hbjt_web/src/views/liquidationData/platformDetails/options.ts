export const useSearchFormItems = (options) => [
  {
    label: '',
    prop: 'time1',
    type: 'slot',
    labelWidth: '150',
    componentProps: {
      type: 'daterange',
      format: 'YYYY-MM-DD',
      valueFormat: 'YYYY-MM-DD',
    },
  },
  {
    label: '清算主体',
    prop: 'psuId',
    type: 'select',
    options,
    labelWidth: '100',
    componentProps: {
      maxlength: 10,
      clearable: true,
      placeholder: '请选择清算主体(若不选择默认为全部主体)',
    },
  },
]

export const columns = [
  {
    label: '手续费明细编号',
    prop: 'commissionOrder',
  },
  {
    label: '手续费发生时间',
    prop: 'startAndEnd',
    width: 300,
  },
  {
    label: '明细表获取时间',
    prop: 'createTime',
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
        authCode: 'CommissionExportList',
      },
    ],
  },
]
