/*
 * @Author: phil
 * @Date: 2025-05-23 11:44:04
 */
export const initSiteColumns = () => [
  {
    label: '地点ID',
    prop: 'id',
    width: '100',
    align: 'center',
  },
  {
    label: '地点名称',
    prop: 'serviceAreaName',
    width: '180',
    align: 'center',
  },
  {
    label: '地点类型',
    prop: 'areaTypeStr',
    width: '100',
    align: 'center',
  },
  {
    label: '状态',
    prop: 'areaStatusStr',
    width: '80',
    align: 'center',
  },
  {
    label: '主数据系统ID',
    prop: 'serviceAreaCode',
    width: '160',
    align: 'center',
  },
  // {
  //   label: '所属省市区',
  //   prop: 'region',
  //   width: '180',
  //   align: 'center',
  // },
  {
    label: '地址',
    prop: 'serviceAreaAddress',
    width: '200',
    align: 'center',
  },
  {
    label: '经度',
    prop: 'longitude',
    align: 'center',
  },
  {
    label: '纬度',
    prop: 'latitude',
    align: 'center',
  },
  {
    label: '排序权重',
    prop: 'sortWeight',
    width: '100',
    align: 'center',
  },
  {
    label: '更新时间',
    prop: 'updateTime',
    width: '160',
    align: 'center',
  },
  {
    label: '更新人',
    prop: 'updator',
    width: '100',
    align: 'center',
  },
  {
    label: '操作',
    prop: 'operate',
    width: '180',
    fixed: 'right',
    btnList: [
      {
        label: '编辑',
        code: 'edit',
        authCode: 'sa_edit',
      },
      {
        label: '查看',
        code: 'detail',
      },
      {
        label: '开启',
        code: 'open',
      },
      {
        label: '关闭',
        code: 'close',
      },
      // {
      //   label: '服务配置',
      //   code: 'serviceConfig',
      // },
    ],
  },
]

export const siteSearchFormItems = [
  {
    label: '地点类型',
    prop: 'areaType',
    type: 'select',
    options: [
      { label: '全部', value: '' },
      {
        label: '服务区',
        value: 1,
      },
      { label: '收费站', value: 2 },
      { label: '文旅景区', value: 3 },
    ],
  },
  {
    label: '状态',
    prop: 'areaStatus',
    type: 'select',
    options: [
      { label: '全部', value: '' },
      { label: '启用', value: '1' },
      { label: '停用', value: '0' },
    ],
  },
  { label: '关键字/地点ID搜索', prop: 'areaId', options: [] },
]

export const toolBarBtnList = [
  {
    label: '新增',
    code: 'add',
    authCode: 'sa_add',
  },
  {
    label: '导出',
    code: 'export',
    authCode: 'sa_export'
  },
]
