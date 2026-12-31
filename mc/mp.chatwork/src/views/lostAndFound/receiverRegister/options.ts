import { ref } from 'vue'
import http from '@/api/lostProperty'
export const columns = [
  {
    label: '订单编号',
    prop: 'orderNo',
    width: 120,
  },
  {
    label: '服务区',
    prop: 'serviceAreaName',
    width: 180,
  },
  {
    label: '物品分类',
    prop: 'categoryName',
    width: 120,
  },
  {
    label: '物品描述',
    prop: 'desc',
    width: 280,
  },
  {
    label: '物品图片',
    prop: 'photos',
    width: 200,
    type: 'slot',
  },
  {
    label: '拾捡日期',
    prop: 'time',
    width: 120,
  },
  {
    label: '提交人',
    prop: 'userName',
    width: 120,
  },
  {
    label: '联系人手机',
    prop: 'mobile',
    width: 120,
  },
  {
    label: '登记人',
    prop: 'creator',
    width: 120,
  },
  {
    label: '登记时间',
    prop: 'createTime',
    width: 180,
  },
  {
    label: '领取状态',
    prop: 'recruitmentStatus',
    type: 'slot',
    width: 120,
  },
  {
    label: '订单状态',
    prop: 'orderStatus',
    type: 'slot',
    width: 120,
  },
  {
    label: '更新时间',
    prop: 'updateTime',
    width: 180,
  },
  {
    label: '操作',
    width: 220,
    prop: 'operate',
    fixed: 'right',
    btnList: [
      {
        type: 'primary',
        label: '查看详情',
        code: 'info',
      },
      {
        type: 'primary',
        label: '状态变更',
        code: 'updateStatus',
        authCode: 'cs_status',
      },
      {
        type: 'primary',
        label: '编辑',
        code: 'update',
        authCode: 'cs_edit',
      },
    ],
  },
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
    label: '捡拾日期',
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
      style:{width:'100%'}
    },
  },
  { label: '拾捡地点', prop: 'address', type: 'input', labelWidth: '100',componentProps:{'show-word-limit':true,maxlength:"100"} },
  { label: '物品描述', prop: 'desc', type: 'input', componentProps: { type: 'textarea','show-word-limit':true,maxlength:"200" }, labelWidth: '100' },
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

export const displayPictureMap = {
  1: '不显示',
  2: '显示',
}

const orderList = ref([])
const test = /^1[3-9]\d{9}$/
export const useUpdateStatusFormItems = (recStatus,RawRecStatus) => {
  const status = ref(recStatus)
  return [
    {
      label: '领取状态',
      prop: 'recruitmentStatus',
      labelWidth: '150',
      type: 'select',
      options: [
        {
          label: '未领取',
          value: 1,
        },
        {
          label: '已领取',
          value: 2,
        },
      ],
      componentProps: {
        onChange: (value) => {
          status.value = value
        },
      },
    },
    ...(status.value === 2
      ? [
          {
            label: '领取人手机号',
            prop: 'recipientMobile',
            type: 'input',
            labelWidth: '150',
            componentProps: {
              disabled:RawRecStatus === 2,
              onBlur: async (e) => {
                const mobile = e.target.value
                if (test.test(mobile)) {
                  try{
                    const data = await http.requestPostLostParameter({ mobile })
                    orderList.value = Array.isArray(data)
                      ? data.map((i) => ({
                          label: i.orderNo,
                          value: i.orderNo,
                        }))
                      : ([] as any)
                  }catch(e){
                    console.log(e)
                  }

                }
              },
            },
          },
          { label: '领取人', labelWidth: '150', prop: 'recipient', type: 'input',componentProps:{disabled:RawRecStatus === 2,} },
          { label: '身份证号', labelWidth: '150', prop: 'recipientNo', type: 'input',componentProps:{disabled:RawRecStatus === 2,} },
          {
            label: '匹配失物订单',
            prop: 'recruitmentOrderNo',
            labelWidth: '150',
            type: 'select',
            options: orderList.value,
            componentProps:{disabled:RawRecStatus === 2,}
          },
        ]
      : []),
  ]
}

export enum orderMap {
  '正常' = 1,
  '关闭' = 2,
  '管理员取消' = -2,
  '已取消' = -1,
}
export enum recruitmentMap {
  '未领取' = 1,
  '已领取' = 2,
}

export enum lostArticleStatusMap {
  '未找到' = -1,
  '已找到' = 1,
}
