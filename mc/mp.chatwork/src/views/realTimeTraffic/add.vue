<template>
  <el-dialog
    v-model="dialogFormVisible"
    title="添加路况信息"
    width="800"
  >
    <el-form
      ref="formRef"
      :model="form"
      label-width="120px"
    >
      <formItemComponent
        v-for="item in formItems"
        :key="item.key"
        v-bind="getAdditionalProps(item)"
        v-model="form[item.key]"
        :label="item.label"
        :prop="item.key"
        :type="item.type"
        :placeholder="item.placeholder"
        :rules="item.rules"
      />
    </el-form>
    <template #footer>
      <div class="dialog-footer">
        <el-button @click="closeDialog">
          取消
        </el-button>
        <el-button
          type="primary"
          @click="submitForm"
        >
          确认
        </el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, watch, reactive, defineProps, defineEmits } from 'vue'
import { type FormInstance, ElMessage } from 'element-plus'
import { FormItemType, type FormItem } from '@/components/formItem/types'
import { createFormItemWithDefaultRules, createFormItem, getAdditionalProps } from '@/components/formItem/utils'
import formItemComponent from '@/components/formItem/index.vue'
import { requestGetAreaList } from '@/api/area'
import { IArea } from '@/api/types/area'
import { saveSaveRealTimeTraffic, type RealTimeTrafficDto } from '@/api/realTimeTraffic'
import { getHighwayList } from '@/api/highway'
import type { HighwayDTO } from '@/api/types/highway'
import type { ErrorResult } from '@/api/types'

interface Props {
  tabValue: number
}

interface FormData {
  roadConditionType: number | string
  highway: string
  roadSection: string
  direction: string
  tollStation: string
  serviceArea: string
  details: string
  maintenancePeriod: string[]
  id?: number
}

const emit = defineEmits<{
  (e: 'refresh'): void
}>()

type Option = {
  label: string
  value: string | number
  [key: string]: unknown
}

const props = withDefaults(defineProps<Props>(), {
  tabValue: 1,
})

const dialogFormVisible = ref(false)
const formRef = ref<FormInstance>()
const form = reactive<FormData>({
  roadConditionType: '',
  highway: '',
  roadSection: '',
  direction: '',
  tollStation: '',
  serviceArea: '',
  details: '',
  maintenancePeriod: [],
  id: undefined,
})

const loading = ref(false)
const formItems = ref<FormItem[]>([])
const optionsMap = reactive<Record<string, Option[]>>({
  highway: [],
  serviceArea: [],
  tollStation: [],
})

const searchArea = async (query: string, key: string) => {
  if (!query) {
    return []
  }
  loading.value = true
  try {
    const res = await requestGetAreaList(
      {
        areaId: query,
        pageSize: 30,
        pageIndex: 1,
        areaType: key === 'serviceArea' ? IArea.ServiceArea : IArea.TollStation,
      },
      {
        showLoading: false,
      }
    )
    return (
      res.data.map((n) => ({
        label: n.serviceAreaName,
        value: n.areaNo,
        highWaySimpleName: n.highWaySimpleName,
      })) || []
    )
  } catch (err) {
    console.error('获取区域列表失败:', err)
    return []
  } finally {
    loading.value = false
  }
}
const initHighway = async () => {
  const result = await getHighwayList({ highwayKey: '' })
  optionsMap.highwayOrigin = result.map((item: HighwayDTO) => ({
    label: item.highWaySimpleName,
    value: item.highWaySimpleName,
    highWayCode: item.highWayCode,
    highWaySimpleName: item.highWaySimpleName,
  }))
}

initHighway()

const remoteMethodStrategies = {
  highway: async (query: string) => {
    if (!optionsMap.highwayOrigin || optionsMap.highwayOrigin.length === 0) {
      // 如果缓存中没有数据，则请求新数据
      const result = await getHighwayList({ highwayKey: '' })
      optionsMap.highwayOrigin = result.map((item: HighwayDTO) => ({
        label: item.highWaySimpleName,
        value: item.highWaySimpleName,
        highWayCode: item.highWayCode,
        highWaySimpleName: item.highWaySimpleName,
      }))
    }
    // 过滤并返回列表
    return optionsMap.highwayOrigin.filter(
      (item) => item.label.toLowerCase().includes(query.toLowerCase()) || String(item.highWayCode).toLowerCase().includes(query.toLowerCase())
    )
  },
  serviceArea: async (query: string) => {
    return await searchArea(query, 'serviceArea')
  },
  tollStation: async (query: string) => {
    return await searchArea(query, 'tollStation')
  },
}

const createSelectFormItem = (label: string, key: string, placeholder: string): FormItem => {
  return createFormItemWithDefaultRules({
    label,
    key,
    type: FormItemType.Select,
    placeholder,
    options: optionsMap[key],
    selectProps: {
      filterable: true,
      remote: true,
      options: optionsMap[key],
      remoteMethod: async (query: string) => {
        if (query || key === 'highway') {
          loading.value = true
          try {
            optionsMap[key] = await remoteMethodStrategies[key as keyof typeof remoteMethodStrategies](query)
          } catch (error) {
            console.error('获取选项数据失败:', error)
            optionsMap[key] = []
          } finally {
            loading.value = false
          }
        } else {
          optionsMap[key] = []
        }
        updateFormItems()
      },
      loading: loading,
      onChange: (value: string | number) => {
        if (key === 'tollStation' || key === 'serviceArea') {
          const selectedStation = optionsMap[key].find((option) => option.value === value)
          if (selectedStation) {
            form.highway = selectedStation.highWaySimpleName as string
          }
        }
      },
    } as Record<string, unknown>,
  })
}

const createHighway = (placeholder: string, label = '所属高速') => createSelectFormItem(label || '所属高速', 'highway', placeholder)

const createServiceArea = () => createSelectFormItem('服务区', 'serviceArea', '请输入服务区关键字')

const createTollStation = () => createSelectFormItem('收费站', 'tollStation', '请输入收费站关键字')

const tabStrategies: Record<number, () => FormItem[]> = {
  1: () => [
    createFormItemWithDefaultRules({
      label: '路况类型',
      key: 'roadConditionType',
      type: FormItemType.Radio,
      placeholder: '请选择路况类型',
      options: [
        { label: '事故', value: 1 },
        { label: '管制', value: 2 },
        { label: '养护', value: 3 },
        { label: '其它', value: 4 },
      ],
      radioProps: {},
    }),
    createHighway('请输入高速编号、名称关键字', '高速公路'),
    createFormItemWithDefaultRules({ label: '所在路段', key: 'roadSection', type: FormItemType.Input, placeholder: '如：嘉鱼-通城' }),
    createFormItemWithDefaultRules({
      label: '方向',
      key: 'direction',
      type: FormItemType.Input,
      placeholder: '如：去通城方向',
      inputProps: {
        maxlength: 10,
        showWordLimit: true,
        type: 'text',
      },
    }),
  ],
  2: () => [
    createFormItemWithDefaultRules({
      label: '路况类型',
      key: 'roadConditionType',
      type: FormItemType.Radio,
      placeholder: '请选择路况类型',
      options: [
        { label: '正常', value: 5 },
        { label: '关闭', value: 6 },
        { label: '管制', value: 2 },
        { label: '其它', value: 4 },
      ],
      radioProps: {},
    }),

    createTollStation(),
    createFormItemWithDefaultRules({
      label: '方向',
      key: 'direction',
      type: FormItemType.Radio,
      placeholder: '请选择方向',
      options: [
        { label: '出口', value: 1 },
        { label: '入口', value: 2 },
        { label: '出入口', value: 3 },
      ],
      radioProps: {},
    }),
    createFormItem({
      label: '所属高速',
      key: 'highway',
      type: FormItemType.Input,
      placeholder: '根据收费站自动匹配',
      inputProps: { disabled: true },
    }),
    // createFormItemWithDefaultRules({ label: '所在路段', key: 'roadSection', type: FormItemType.Input, placeholder: '如：嘉鱼-通城' }),
  ],
  3: () => [
    createFormItemWithDefaultRules({
      label: '路况类型',
      key: 'roadConditionType',
      type: FormItemType.Radio,
      placeholder: '请选择路况类型',
      options: [
        { label: '正常', value: 5 },
        { label: '关闭', value: 6 },
        { label: '管制', value: 2 },
      ],
      radioProps: {},
    }),
    createServiceArea(),
    createFormItem({
      label: '所属高速',
      key: 'highway',
      type: FormItemType.Input,
      placeholder: '根据服务区自动匹配',
      inputProps: { disabled: true },
    }),
  ],
}

const getFormItems = (): FormItem[] => {
  const strategy = tabStrategies[props.tabValue] || (() => [])
  const items = strategy()
  // if (props.tabValue === 1 && form.roadConditionType === 3) {
  //   items.push(
  //     createFormItemWithDefaultRules({
  //       label: '养护时段',
  //       key: 'maintenancePeriod',
  //       type: FormItemType.DateTimePicker,
  //       placeholder: '请选择养护时段',
  //       datePickerProps: {
  //         type: 'datetimerange',
  //         format: 'YYYY-MM-DD HH:mm',
  //         valueFormat: 'YYYY-MM-DD HH:mm:ss',
  //         rangeSeparator: '~',
  //         startPlaceholder: '开始时间',
  //         endPlaceholder: '结束时间',
  //       },
  //     })
  //   )
  // }

  items.push(createFormItemWithDefaultRules({ label: '路况详情', key: 'details', type: FormItemType.Input, placeholder: '请输入路况详情' ,
    inputProps: {
      maxlength: 300,
      showWordLimit: true,
      type: 'textarea',
    }
  }))
  return items
}

const updateFormItems = () => {
  formItems.value = getFormItems()
}

// 初始化 formItems
updateFormItems()

// 监听 tabValue 的变化
watch(
  () => props.tabValue,
  () => {
    updateFormItems()
  }
)

// 监听 form.roadConditionType 的变化
watch(
  () => form.roadConditionType,
  () => {
    updateFormItems()
  }
)

const initForm = () => {
  formRef.value?.resetFields()
  Object.keys(form).forEach((key) => {
    if (Array.isArray(form[key])) {
      form[key] = []
    } else {
      form[key] = ''
    }
  })
  updateFormItems()
}

const closeDialog = () => {
  dialogFormVisible.value = false
}

const submitForm = () => {
  const formEl = formRef.value
  if (!formEl) {
    return
  }
  formEl.validate((valid, fields) => {
    if (valid) {
      const getLabel = (key: string, value: string | number): string => {
        if (Array.isArray(value)) {
          return value.join(', ')
        }
        const option = optionsMap[key].find((opt) => opt.value === value)
        return option ? option.label : String(value)
      }
      const getValue = (key: string, value: string | number, key2: string): string => {
        if (Array.isArray(value)) {
          return value.join(', ')
        }
        const option = optionsMap[key].find((opt) => opt.value === value)
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', optionsMap[key], value,option)
        return option?.[key2] as string
      }

      const requestData = {
        id: form.id,
        type: props.tabValue,
        roadConditionType: form.roadConditionType,
        expresswayName: props.tabValue === 1 ? getLabel('highwayOrigin', form.highway) : form.highway,
        expresswayCode: getValue('highwayOrigin', form.highway, 'highWayCode'),
        expresswaySection: form.roadSection,
        destination: props.tabValue !== 2 ? form.direction : undefined,
        serviceAreaCode: form.serviceArea || form.tollStation,
        direction: props.tabValue === 2 ? form.direction : undefined,
        roadConditionDetails: form.details,
        maintainTimeStart: form.maintenancePeriod[0],
        maintainTimeEnd: form.maintenancePeriod[1],
      }

      saveSaveRealTimeTraffic(requestData)
        .then(() => {
          ElMessage.success('路况信息保存成功')
          emit('refresh')
          closeDialog()
        })
        .catch((error: ErrorResult) => {
          console.error('保存路况信息时发生错误:', error)
          ElMessage.error(error.d.msg || '保存失败，请稍后重试')
        })
    } else {
      console.error('表单验证失败:', fields)
      ElMessage.error('请填写所有必填项')
    }
  })
}

// 暴露方法给父组件调用
defineExpose({
  openDialog: (data?: RealTimeTrafficDto) => {
    dialogFormVisible.value = true
    if (data) {
      const {
        roadConditionType,
        expresswaySection,
        destination,
        direction,
        serviceAreaCode,
        roadConditionDetails,
        maintainTimeStart,
        maintainTimeEnd,
        type,
        serviceAreaName,
        expresswayName,
        id,
      } = data

      Object.assign(form, {
        id,
        roadConditionType,
        highway: expresswayName,
        roadSection: expresswaySection,
        direction: props.tabValue === 2 ? direction : destination,
        tollStation: serviceAreaCode,
        serviceArea: serviceAreaCode,
        details: roadConditionDetails,
        maintenancePeriod: maintainTimeStart && maintainTimeEnd ? [maintainTimeStart, maintainTimeEnd] : [],
      })
      if (props.tabValue !== 1) {
        optionsMap[type === 2 ? 'tollStation' : 'serviceArea'] = [
          {
            label: serviceAreaName,
            value: serviceAreaCode,
            highWaySimpleName: expresswayName,
          },
        ]
      }
      updateFormItems()
      formRef.value?.clearValidate()
    } else {
      initForm()
    }
  },
})

// 初始化表单
initForm()
</script>

<style lang="scss" scoped>
.dialog-footer {
  display: flex;
  justify-content: flex-end;
}
.el-form {
  padding-right: 100px;
}
</style>
