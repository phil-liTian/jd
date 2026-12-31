export const columns = [
    {
        label: '订单编号',
        prop: 'orderNo',
        width: 120
    },
    {
        label: '服务区',
        prop: 'serviceAreaName',
        width: 180
    },
    {
        label: '物品分类',
        prop: 'categoryName',
        width: 120
    },
    {
        label: '物品描述',
        prop: 'desc',
        width: 250
    },
    {
        label: '物品图片',
        prop: 'photos',
        width: 200,
        type: 'slot'
    },
    {
        label: '遗失日期',
        prop: 'createTime',
        width: 180
    },
    {
        label: '遗失地点',
        prop: 'address',
        width: 250
    },
    {
        label: '联系人',
        prop: 'userName',
        width: 120
    },
    {
        label: '联系人手机',
        prop: 'mobile',
        width: 120
    },
    {
        label: '登记时间',
        prop: 'createTime',
        width: 180
    },
    {
        label: '失物状态',
        prop: 'lostArticleStatus',
        width: 120,
        type:'slot'
    },
    {
        label: '订单状态',
        prop: 'orderStatus',
        width: 120,
        type:'slot'
    },
    {
        label: '更新人',
        prop: 'updator',
        width: 180
    },
    {
        label: '更新时间',
        prop: 'updateTime',
        width: 180
    },
    {
        label: '操作',
        width: 270,
        prop: 'operate',
        fixed: 'right',
        btnList: [{
            type: 'primary',
            label: '查看详情',
            code:'detail'
        },
        {
            type: 'primary',
            label: '状态变更',
            code:'update',
            authCode:'lo_status'
        },
        {
            type: 'primary',
            label: '取消',
            code:'cancel',
            authCode: 'lo_cancel'
        },
        {
            type: 'primary',
            label: '取消原因',
            code:'cancelReason'
        }]
    }
]

export const useSiteSearchFormItems = (wupinClass) => [
  {
    label: '服务区',
    prop: 'serviceAreaId',
    type: 'slot',
    labelWidth: '100',
    // options: fuwuArr
  },
  {
    label: '物品分类',
    labelWidth: '100',
    prop: 'categoryId',
    type: 'select',
    options: wupinClass,
  },
  { label: '联系人手机', prop: 'mobile', type: 'input', labelWidth: '100' },
  {
    label: '领取状态',
    prop: 'recruitmentStatus',
    labelWidth: '100',
    type: 'select',
    options: [
      {
        label: '全部',
        value: '',
      },
      {
        label: '未领取',
        value: 1,
      },
      {
        label: '已领取',
        value: 2,
      },
    ],
  },
  {
    label: '订单状态',
    prop: 'orderStatus',
    labelWidth: '100',
    type: 'select',
    options: [
      {
        label: '全部',
        value: '',
      },
      {
        label: '正常',
        value: 1,
      },
      {
        label: '关闭',
        value: 2,
      },
      {
        label: '管理员取消',
        value: -2,
      },
      {
        label: '已取消',
        value: -1,
      },
    ],
  },
  {
    label: '登记日期',
    prop: 'times',
    labelWidth: '100',
    type: 'date-picker',
    componentProps: {
      type: 'daterange',
      startPlaceholder: '开始日期',
      endPlaceholder: '结束日期',
      format: 'YYYY-MM-DD',
      valueFormat: 'YYYY-MM-DD',
    },
  },
]

export const addFormItems = (wupinClass) => [
  {
    label: '服务区',
    prop: 'serviceAreaId',
    type: 'slot',
    // options: fuwuArr,
    labelWidth: '100',
  },
  {
    label: '物品分类',
    prop: 'categoryId',
    type: 'select',
    options: wupinClass,
    labelWidth: '100',
  },
  {
    label: '捡拾日期',
    prop: 'time',
    type: 'date-picker',
    labelWidth: '100',
    componentProps: {
      format: 'YYYY-MM-DD',
      valueFormat: 'YYYY-MM-DD',
    },
  },
  { label: '拾捡地点', prop: 'address', type: 'input', labelWidth: '100' },
  { label: '拾捡地点', prop: 'desc', type: 'input', componentProps: { type: 'textarea' }, labelWidth: '100' },
  {
    label: '物品图片',
    prop: 'photos',
    type: 'slot',
    labelWidth: '100',
  },
  {
    label: 'C端显示图片',
    labelWidth: '100',
    prop: 'displayPicture',
    type: 'radio',
    options: [
      {
        label: '不显示',
        value: 1,
      },
      {
        label: '显示',
        value: 2,
      },
    ],
  },
  { label: '联系人', prop: 'userName', type: 'input', labelWidth: '100' },
  { label: '联系人手机', prop: 'mobile', type: 'input', labelWidth: '100' },
]
