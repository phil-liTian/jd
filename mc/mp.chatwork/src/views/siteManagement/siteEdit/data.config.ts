/*
 * @Author: phil
 * @Date: 2025-05-23 20:41:24
 */

import { ref } from 'vue'

export const initFormItems = ({ areaData, formRef, allHightwayList }) => {
  const areaType = ref(areaData?.areaType || 1)
  return [
    {
      label: '地点类型',
      type: 'select',
      prop: 'areaType',
      rules: [{ required: true, message: '请选择地点类型', trigger: 'change' }],
      options: [
        // { label: '服务区', value: 1 },
        { label: '收费站', value: 2 },
        { label: '文旅景区', value: 3 },
      ],
      componentProps: {
        disabled: !!areaData.id,
        onChange: (value: any) => {
          areaType.value = value
          formRef.value?.clear()
        },
      },
    },
    {
      title: '基础信息',
      type: 'title',
      span: 24,
      labelWidth: '0px',
    },
    {
      type: 'divider',
      labelWidth: '0px',
    },
    {
      label: '地点名称',
      type: 'input',
      prop: 'serviceAreaName',
      rules: [{ required: true, message: '请输入地点名称', trigger: 'blur' }],
      componentProps: {
        showWordLimit: true,
        maxlength: '25',
      },
    },
    {
      label: '主数据系统ID',
      type: 'input',
      prop: 'serviceAreaCode',
      rules: [{ required: areaType.value === 1, message: '请输入主数据系统ID', trigger: 'blur' }],
    },
    {
      label: 'Logo',
      type: 'upload',
      prop: 'mainPicture',
      componentProps: {
        uploadType: 'topBottom',
        content: '请上传宽、高1:1，最小宽度200PX，大小在4M以内的图片，仅支持上传png/jpg/jpeg格式',
        maxSize: 1,
        autoCrop: true,
        autoCropWidth: 200,
        autoCropHeight: 200,
        fixedNumber: [200, 200],
        initImgUrl: '',
        imgTypesLimit: '.png,.jpg,.jpeg',
      },
    },
    {
      label: '宣传图',
      type: 'upload',
      prop: 'publicizePicture',
      componentProps: {
        uploadType: 'topBottom',
        content: '请上传宽、高125:94，最小宽度750PX，大小在4M以内的图片，仅支持上传png/jpg/jpeg格式',
        maxSize: 1,
        autoCrop: true,
        autoCropWidth: 750,
        autoCropHeight: 576,
        fixedNumber: [750, 576],
        initImgUrl: '',
        imgTypesLimit: '.png,.jpg,.jpeg',
      },
    },
    {
      label: '地址',
      type: 'input',
      prop: 'serviceAreaAddress',
      rules: [{ required: true, message: '请输入地址', trigger: 'blur' }],
    },
    {
      label: '位置坐标',
      prop: 'coordinates',
      type: 'slot',
      rules: [{ required: true, message: '请选择位置坐标', trigger: 'change' }],
    },
    {
      label: '负责人',
      type: 'input',
      prop: 'linkman',
      // rules: [{ required: true, message: '请输入负责人', trigger: 'blur' }],
    },
    {
      label: '负责人电话',
      type: 'input',
      prop: 'contactNumber',
      rules: [
        // { required: true, message: '请输入负责人电话', trigger: 'blur' },
        { pattern: /^1[3-9]\d{9}$/, message: '请输入正确的11位手机号', trigger: 'blur' },
      ],
    },
    {
      label: '办公电话',
      type: 'input',
      prop: 'officePhone',
    },
    {
      label: '介绍说明',
      type: 'slot',
      prop: 'serviceAreaBrief',
      span: 16,
      rules: [{ required: true, message: '请输入介绍说明', trigger: 'blur' }],
    },
    {
      label: '排序权重',
      type: 'input',
      prop: 'sortWeight',
      rules: [
        { required: true, message: '请输入排序权重', trigger: 'blur' },
        { pattern: /^\d{1,9}$/, message: '请输入1-9位的非负整数', trigger: 'blur' },
      ],
    },
    {
      label: '营业时间',
      type: 'timePicker',
      prop: 'businessHours',
      // rules: [{ required: true, message: '请输入营业时间', trigger: 'blur' }],
      componentProps: {
        type: 'datetimerange',
        isRange: true,
        valueFormat: 'HH:mm',
      },
    },
    ...{
      1: [
        {
          label: '高速名称',
          type: 'select',
          options: allHightwayList.value || [],
          prop: 'highWaySimpleName',
          rules: [{ required: true, message: '请输入高速名称', trigger: 'blur' }],
          componentProps: {
            emitKeys: ['highWaySimpleName', 'highWayCode'],
          },
        },
        {
          label: '高速编号',
          prop: 'highWayCode',
          // rules: [{ required: true, message: '请输入高速编号', trigger: 'change' }],
          componentProps: {
            disabled: true,
          },
        },
        { label: '高速方向', prop: 'highWayDirection', rules: [{ required: true, message: '请输入高速方向', trigger: 'blur' }] },
        { label: '结对编号', prop: 'serviceAreaSimpleCode', rules: [{ required: true, message: '请输入结对编号', trigger: 'blur' }] },
        { label: '服务区级别', prop: 'serviceAreaType', rules: [{ required: true, message: '请输入服务区级别', trigger: 'blur' }] },
        { type: 'slot', prop: 'facilityStatus', span: 16 },
      ],
      2: [
        {
          label: '高速名称',
          type: 'select',
          options: allHightwayList.value || [],
          prop: 'highWaySimpleName',
          rules: [{ required: true, message: '请输入高速名称', trigger: 'blur' }],
          componentProps: {
            emitKeys: ['highWaySimpleName', 'highWayCode'],
          },
        },
        {
          label: '高速编号',
          prop: 'highWayCode',
          rules: [{ required: true, message: '请输入高速编号', trigger: 'blur' }],
          componentProps: {
            disabled: true,
          },
        },
        {
          label: '出入标记',
          prop: 'inOutFlag',
          type: 'select',
          rules: [{ required: true, message: '请选择出入标记', trigger: 'change' }],
          options: [
            { label: '出', value: 1 },
            { label: '入', value: 2 },
            { label: '出/入', value: 3 },
          ],
        },
      ],
      3: [
        {
          label: '景区购票跳转小程序Appid',
          prop: 'scenicTicketAppletAppid',
          // rules: [{ required: true, message: '请输入景区购票跳转小程序Appid', trigger: 'blur' }],
        },
        {
          label: '景区购票跳转小程序path',
          prop: 'scenicTicketAppletPath',
          // rules: [{ required: true, message: '请输入景区购票跳转小程序path', trigger: 'blur' }],
        },
        {
          label: '景区起售价格（元）',
          prop: 'scenicStartingPrice',
          rules: [
            { required: true, message: '请输入景区起售价格（元）', trigger: 'blur' },
            { pattern: /^([1-9]\d*|0)(\.\d{1,2})?$/, message: '请输入正确的价格格式（最多两位小数）', trigger: 'blur' },
          ],
        },
        { label: '景区评分', prop: 'scenicScore', rules: [{ required: true, message: '请输入景区评分', trigger: 'blur' }] },
        { label: '景区标签', prop: 'scenicTags', type: 'slot', rules: [{ required: true, message: '请输入景区标签', trigger: 'blur' }] },
      ],
    }[areaType.value],
  ]
}

export const facilityTableColumns = [
  { label: '服务项', prop: 'name' },
  { label: '信息维护方式', prop: 'maintenance' },
  { label: '状态', prop: 'status' },
]
