<template>
  <el-dialog
    class="custom-el-dialog"
    :title="title"
    v-model="dialogVisible"
    width="1200px"
    top="5vh"
    :close-on-click-modal="false"
    :close-on-press-escape="false"
    @closed="handleClosed"
  >
    <el-form ref="formRef" :model="formData" :rules="rules" label-width="100px" size="default">
      <!-- 权益Code -->
      <el-form-item label="权益Code：" prop="benefitCode">
        <el-input v-model="formData.benefitCode" :disabled="formData.id > 0" maxlength="30" show-word-limit clearable style="width: 320px"></el-input>
      </el-form-item>

      <!-- 权益名称 -->
      <el-form-item label="权益名称：" prop="benefitName">
        <el-input v-model="formData.benefitName" :disabled="formData.id > 0" maxlength="30" show-word-limit clearable style="width: 320px"></el-input>
      </el-form-item>

      <!-- 权益名称 -->
      <el-form-item label="权益分组：" prop="group">
        <el-input v-model="formData.group" maxlength="-1" clearable style="width: 320px"></el-input>
      </el-form-item>

      <!-- 适用项目 -->
      <el-form-item label="适用项目：" prop="supportType">
        <SelectProject
          :supportTypeIds="[0, 1, 2]"
          v-model:supportType="formData.supportType"
          v-model:supportProjectIds="formData.supportProjectIds"
          @change="handleProjectChange"
        />
      </el-form-item>

      <el-form-item label="发放类型：" prop="marketingTypes">
        <el-checkbox-group v-model="formData.marketingTypes">
          <el-checkbox v-for="item in optionsMarketingTypes" :key="item.value" :label="item.label" :value="item.value"></el-checkbox>
        </el-checkbox-group>
      </el-form-item>

      <!-- 权益接口 -->
      <el-form-item label="权益接口：" prop="url">
        <div style="width: 100%">
          <el-input v-model="formData.url" maxlength="-1" clearable style="width: 100%"></el-input>
          <div class="input-tip">接口调用超时，暂不支持重试</div>
        </div>
      </el-form-item>

      <!-- 调用类型 -->
      <el-form-item label="调用类型：" prop="requestType">
        <div style="width: 100%">
          <el-radio-group v-model="formData.requestType">
            <el-radio v-for="method in httpMethods" :key="method.value" :label="method.label" :value="method.value"> </el-radio>
          </el-radio-group>
        </div>
      </el-form-item>

      <!-- 发送数据 -->
      <el-form-item label="发送数据：">
        <el-table :data="formData.requestMap" style="width: 100%" border striple>
          <el-table-column label="内部参数" prop="innerName">
            <template #default="scope">
              <el-form-item :prop="`requestMap.${scope.$index}.innerName`" :rules="tableRules.innerName">
                <el-input v-model="scope.row.innerName" maxlength="-1" clearable></el-input>
              </el-form-item>
            </template>
          </el-table-column>

          <el-table-column label="第三方参数" prop="thirdName">
            <template #default="scope">
              <el-form-item :prop="`requestMap.${scope.$index}.thirdName`" :rules="tableRules.thirdName">
                <el-input v-model="scope.row.thirdName" maxlength="-1" clearable></el-input>
              </el-form-item>
            </template>
          </el-table-column>

          <el-table-column label="字段类型" prop="valType">
            <template #default="scope">
              <el-form-item :prop="`requestMap.${scope.$index}.valType`" :rules="tableRules.valType">
                <el-select v-model="scope.row.valType" placeholder="请选择" clearable>
                  <el-option label="string" value="string"></el-option>
                  <el-option label="datetime" value="datetime"></el-option>
                  <el-option label="long" value="long"></el-option>
                  <el-option label="double" value="double"></el-option>
                  <el-option label="bool" value="bool"></el-option>
                </el-select>
              </el-form-item>
            </template>
          </el-table-column>

          <el-table-column label="参数描述" prop="desc">
            <template #default="scope">
              <el-form-item :prop="scope.row.behavior === 1 ? `requestMap.${scope.$index}.desc` : ''" :rules="tableRules.desc">
                <el-input v-model="scope.row.desc" maxlength="-1" clearable></el-input>
              </el-form-item>
            </template>
          </el-table-column>

          <el-table-column label="是否透传" prop="behavior">
            <template #default="scope">
              <el-form-item :prop="`customParams.${scope.$index}.behavior`">
                <el-select v-model="scope.row.behavior">
                  <el-option label="true" :value="1"></el-option>
                  <el-option label="false" :value="0"></el-option>
                </el-select>
              </el-form-item>
            </template>
          </el-table-column>

          <el-table-column label="操作" width="100">
            <template #default="scope">
              <el-button type="primary" link @click="handleDeleteRow(scope.$index)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>

        <div style="margin-top: 10px; text-align: center">
          <el-button type="primary" link @click="handleAddRow">
            <el-icon><i-ep-Plus /></el-icon>
            配置参数
          </el-button>
        </div>
      </el-form-item>

      <!-- 自定义头 -->
      <el-form-item label="自定义头：">
        <el-table :data="formData.requestHeaderList" style="width: 100%" border stripe>
          <el-table-column label="参数名" prop="key">
            <template #default="scope">
              <el-form-item :prop="`requestHeaderList.${scope.$index}.key`" :rules="keyValueRules.key">
                <el-input v-model="scope.row.key" maxlength="-1" clearable></el-input>
              </el-form-item>
            </template>
          </el-table-column>

          <el-table-column label="参数值" prop="value">
            <template #default="scope">
              <el-form-item :prop="`requestHeaderList.${scope.$index}.value`" :rules="keyValueRules.value">
                <el-input v-model="scope.row.value" maxlength="-1" clearable></el-input>
              </el-form-item>
            </template>
          </el-table-column>

          <el-table-column label="操作" width="100">
            <template #default="scope">
              <el-button type="primary" link @click="handleDeleteHeaderRow(scope.$index)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>

        <div style="margin-top: 10px; text-align: center">
          <el-button type="primary" link @click="handleAddHeaderRow">
            <el-icon><i-ep-Plus /></el-icon>
            配置参数
          </el-button>
        </div>
      </el-form-item>

      <!-- 自定义参数 -->
      <el-form-item label="自定义参数：">
        <el-table :data="formData.customParams" style="width: 100%" border stripe>
          <el-table-column label="参数名" prop="name">
            <template #default="scope">
              <el-form-item :prop="`customParams.${scope.$index}.name`" :rules="keyValueRules.name">
                <el-input v-model="scope.row.name" maxlength="-1" clearable></el-input>
              </el-form-item>
            </template>
          </el-table-column>

          <el-table-column label="参数值" prop="value">
            <template #default="scope">
              <el-form-item :prop="`customParams.${scope.$index}.value`" :rules="keyValueRules.value">
                <el-input v-model="scope.row.value" maxlength="-1" clearable></el-input>
              </el-form-item>
            </template>
          </el-table-column>

          <el-table-column label="参数描述" prop="desc">
            <template #default="scope">
              <el-form-item :prop="scope.row.behavior === 1 ? `customParams.${scope.$index}.desc` : ''" :rules="keyValueRules.desc">
                <el-input v-model="scope.row.desc" maxlength="-1" clearable></el-input>
              </el-form-item>
            </template>
          </el-table-column>

          <el-table-column label="是否透传" prop="behavior">
            <template #default="scope">
              <el-form-item :prop="`customParams.${scope.$index}.behavior`">
                <el-select v-model="scope.row.behavior">
                  <el-option label="true" :value="1"></el-option>
                  <el-option label="false" :value="0"></el-option>
                </el-select>
              </el-form-item>
            </template>
          </el-table-column>

          <el-table-column label="操作" width="100">
            <template #default="scope">
              <el-button type="primary" link @click="handleDeleteParamsRow(scope.$index)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>

        <div style="margin-top: 10px; text-align: center">
          <el-button type="primary" link @click="handleAddParamsRow">
            <el-icon><i-ep-Plus /></el-icon>
            配置参数
          </el-button>
        </div>
      </el-form-item>
    </el-form>

    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleCancel" round>取消</el-button>
        <el-button type="primary" @click="handleConfirm" round :loading="isLoading">保存</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import SelectProject from '@/components/SelectProject/index.vue'

interface Props {
  title?: string
}

const props = withDefaults(defineProps<Props>(), {
  title: '第三方权益编辑',
})

const emit = defineEmits<{
  (e: 'confirm', value: any): void
  (e: 'cancel'): void
}>()

const dialogVisible = ref(false)
const isLoading = ref(false)
const formRef = ref()
const httpMethods = reactive([
  { label: 'GET', value: 'GET' },
  { label: 'POST', value: 'POST' },
  { label: 'PUT', value: 'PUT' },
  { label: 'DELETE', value: 'DELETE' },
  { label: 'PATCH', value: 'PATCH' },
  { label: 'HEAD', value: 'HEAD' },
  { label: 'OPTIONS', value: 'OPTIONS' },
])
const optionsMarketingTypes = reactive([
  { label: '主动营销', value: 1 },
  { label: '周期营销', value: 3 },
  { label: '事件营销', value: 2 },
])

const defaultData = reactive({
  id: 0,
  benefitCode: '',
  benefitName: '',
  customParams: [],
  requestHeader: {},
  requestHeaderList: [],
  requestMap: [],
  requestType: '',
  supportProjectIds: [],
  supportType: 1,
  marketingTypes: [],
  url: '',
  group: '',
})

const formData = reactive({
  ...defaultData,
})

// 表单校验规则
const rules = {
  benefitCode: [
    { required: true, message: '请输入权益Code', trigger: 'blur' },
    { max: 30, message: '长度不能超过30个字符', trigger: 'blur' },
  ],
  benefitName: [{ required: true, message: '请输入权益名称', trigger: 'blur' }],
  group: [{ required: true, message: '请输入权益分组', trigger: 'blur' }],
  requestType: [{ required: true, message: '请选择调用类型', trigger: 'change' }],
  supportProjectIds: [
    {
      required: true,
      message: '请选择项目',
      trigger: ['change', 'blur'],
      validator: (rule: any, value: string, callback: Function) => {
        if ((formData.supportType === 1 || formData.supportType === 2) && value?.length === 0) {
          callback(new Error(rule.message))
        } else {
          callback()
        }
      },
    },
  ],
  marketingTypes: [{ type: 'array', required: true, message: '请选择发放类型', trigger: 'change' }],
  url: [{ required: true, message: '请输入权益接口', trigger: 'blur' }],
}

// 表格字段校验规则
const tableRules = {
  innerName: [{ required: true, message: '', trigger: 'blur' }],
  thirdName: [{ required: true, message: '', trigger: 'blur' }],
  valType: [{ required: true, message: '', trigger: 'blur' }],
  desc: [{ required: true, message: '', trigger: 'blur' }],
}

const keyValueRules = {
  key: [{ required: true, message: '', trigger: 'blur' }],
  name: [{ required: true, message: '', trigger: 'blur' }],
  value: [{ required: true, message: '', trigger: 'blur' }],
  desc: [{ required: true, message: '', trigger: 'blur' }],
}

// 初始化方法
const init = (data?: { formData?: any; dataList?: any[] }) => {
  dialogVisible.value = true

  // 初始化表单数据
  if (data?.formData) {
    Object.assign(formData, data.formData)

    // 将对象形式的自定义头转换为数组形式
    if (data.formData.requestHeader && typeof data.formData.requestHeader === 'object') {
      if (data.formData.requestHeader === null) {
        formData.requestHeaderList = []
      } else {
        formData.requestHeaderList = Object.entries(data.formData.requestHeader).map(([key, value]) => ({
          key,
          value: String(value),
        }))
      }
    }
  }

  // 重置表单校验状态
  nextTick(() => {
    formRef.value?.clearValidate()
  })
}

// 创建空行数据
const createEmptyRow = () => {
  return {
    innerName: '',
    thirdName: '',
    valType: '',
    desc: '',
    behavior: 0,
  }
}

// 添加一行
const handleAddRow = () => {
  formData.requestMap.push(createEmptyRow())
}

// 删除一行
const handleDeleteRow = (index: number) => {
  formData.requestMap.splice(index, 1)
}

// 创建空的 key-value 对
const createEmptyKeyValue = () => {
  return {
    key: '',
    value: '',
  }
}

const createEmptCustomParamsValue = () => {
  return {
    name: '',
    value: '',
    desc: '',
    behavior: 0,
  }
}

// 添加自定义头行
const handleAddHeaderRow = () => {
  formData.requestHeaderList.push(createEmptyKeyValue())
}

// 删除自定义头行
const handleDeleteHeaderRow = (index: number) => {
  formData.requestHeaderList.splice(index, 1)
}

// 添加自定义参数行
const handleAddParamsRow = () => {
  formData.customParams.push(createEmptCustomParamsValue())
}

// 删除自定义参数行
const handleDeleteParamsRow = (index: number) => {
  formData.customParams.splice(index, 1)
}

// 确认按钮
const handleConfirm = () => {
  formRef.value?.validate((valid: boolean) => {
    if (valid) {
      // 将数组形式的 key-value 对转换为对象
      const submitData = { ...formData }

      // 转换自定义头
      const requestHeader = {}
      formData.requestHeaderList.forEach((item) => {
        if (item.key && item.value) {
          requestHeader[item.key] = item.value
        }
      })
      submitData.requestHeader = requestHeader

      const { requestHeaderList, ...params } = submitData

      isLoading.value = true
      emit('confirm', params)
    }
  })
}

// 取消按钮
const handleCancel = () => {
  emit('cancel')
  dialogVisible.value = false
}

// 关闭弹窗
const handleClosed = () => {
  // 重置表单数据
  Object.assign(formData, {
    ...defaultData,
  })

  // 重置表单校验状态
  nextTick(() => {
    formRef.value?.clearValidate()
  })
}

// 项目选择变化处理
const handleProjectChange = (e: any) => {
  setTimeout(() => {
    formRef.value?.clearValidate(['supportProjectIds', 'supportType'])
  }, 50)
}

const submitEnd = (isSuccess: boolean) => {
  if (isSuccess) {
    dialogVisible.value = false
  }
  isLoading.value = false
}

defineExpose({
  init,
  submitEnd,
})
</script>

<style lang="scss">
.custom-el-dialog {
  .el-dialog__body {
    max-height: 75vh;
    overflow-y: auto;
  }
}
</style>

<style lang="scss" scoped>
.input-limit {
  text-align: right;
  color: #999;
  font-size: 12px;
  margin-top: 5px;
}

.input-tip {
  color: #999;
  font-size: 12px;
  margin-top: 5px;
}
</style>
