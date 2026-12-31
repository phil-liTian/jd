<template>
  <el-dialog title="添加菜单" v-model="showModel" width="800px">
    <el-form ref="formDataRef" :model="form.formData" :rules="formDataRules" label-width="150px" size="large">
      <el-form-item label="菜单类型：" prop="menuType">
        <el-radio-group v-model="form.formData.menuType">
          <el-radio :label="item.id" v-for="(item, index) in optionsType" :key="item.id" name="menuType">{{ item.name }}</el-radio>
        </el-radio-group>
      </el-form-item>

      <template v-if="form.formData.menuType == 1">
        <el-form-item label="菜单标题：" prop="text">
          <el-input
            v-model.trim="form.formData.text"
            class="wd-515"
            maxlength="64"
            show-word-limit
            clearable
            placeholder="请输入菜单名称，标题不超过64个汉字"
          />
        </el-form-item>
      </template>

      <template v-if="form.formData.menuType == 2">
        <el-form-item label="菜单标题：" prop="text">
          <el-input
            v-model.trim="form.formData.text"
            class="wd-515"
            maxlength="512"
            show-word-limit
            clearable
            placeholder="请输入菜单名称，标题不超过512个汉字"
          />
        </el-form-item>

        <el-form-item label="菜单链接：" prop="url">
          <el-input v-model.trim="form.formData.url" class="wd-515" clearable placeholder="以http或https开头的完整地址" />
        </el-form-item>
      </template>

      <template v-if="form.formData.menuType == 3">
        <el-form-item label="小程序消息标题：" prop="miniprogramTitle">
          <el-input
            class="wd-515"
            v-model.trim="form.formData.miniprogramTitle"
            maxlength="64"
            show-word-limit
            clearable
            placeholder="请输入小程序消息标题，标题不超过64个汉字"
          />
        </el-form-item>

        <el-form-item label="小程序消息链接：">
          <el-select v-model="miniType" class="wd-515" style="max-width: 100%" clearable placeholder="请选择">
            <el-option v-for="(item, index) in optionsMiniType" :key="item.id" :value="item.id" :label="item.name"></el-option>
          </el-select>
        </el-form-item>

        <el-form-item label="选择微信小程序：" prop="miniprogramAppId">
          <el-select v-model="form.formData.miniprogramAppId" class="wd-515" style="max-width: 100%" clearable placeholder="请选择">
            <el-option v-for="(item, index) in optionsMiniprogram" :key="item.appId" :value="item.appId" :label="`${item.name} (${item.appId})`"></el-option>
          </el-select>
        </el-form-item>

        <el-form-item class="el-form-item--custom" label="消息跳转地址：">
          <System
            ref="editSys"
            :isPianYi="true"
            :sysOption="sysOption"
            :sysFuncId="form.formData.sysfunctionResId || ''"
            :sysRes="sysRes"
            :mallID="mallID"
            @typeHandle="typeHandle"
            tip="请选择消息跳转地址"
          ></System>
        </el-form-item>
        <el-form-item>
          <div class="el-form-item--help wd-515">注：小程序需关联企业微信，需在企微后台应用管理添加对应小程序应用，小程序需与企微主体一致才可以进行关联。</div>
        </el-form-item>
      </template>
    </el-form>

    <template #footer>
      <span class="dialog-footer">
        <el-button @click="showModel = false">取消</el-button>
        <el-button type="primary" :disabled="isSubmit" @click="submitForm(formDataRef)">确认</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import System from '@/components/System/index.vue'
import { ref, reactive, onMounted, watch } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import { getSysfunctionResListApi, updateSysfunctionResApi, getMiniAppListApi } from '@/api/wecom/system'

const emit = defineEmits<{
  (e: 'confirm', value: any): void
}>()

const route = useRoute()
const mallID = ref(route.query.mallID || 0)

const optionsType = reactive([
  {
    id: 1,
    name: '回复菜单',
  },
  {
    id: 2,
    name: '超链接菜单',
  },
  {
    id: 3,
    name: '小程序菜单',
  },
])

const showModel = ref(false)
const formDataRef = ref<FormInstance>()
const miniType = ref(1)
const isSubmit = ref(false)
const formData = {
  menuType: '',
  text: '',
  url: '',
  miniprogramTitle: '',
  miniprogramAppId: '',
  sysfunctionResId: 0,
  order: 0,
}

const copyFormData = JSON.parse(JSON.stringify(formData))
let form: any = reactive({ formData: copyFormData })

watch(
  () => showModel.value,
  (val) => {
    if (!val) {
      formDataRef.value?.resetFields() // 关闭弹窗，重置错误提示
    }
  },
  {
    immediate: true,
  }
)

const checkText = (rule: any, value: any, callback: any) => {
  if ((form.formData.menuType == 1 || form.formData.menuType == 2) && !value) {
    callback(new Error(rule.message))
  } else {
    callback()
  }
}

const checkUrl = (rule: any, value: any, callback: any) => {
  if (form.formData.menuType == 2 && !value) {
    callback(new Error(rule.message))
  } else if (form.formData.menuType == 2 && !new RegExp('^(http|https)://', 'i').test(value)) {
    callback(new Error('链接格式需以http或https开头的完整地址'))
  } else {
    callback()
  }
}

const checkMiniprogramTitle = (rule: any, value: any, callback: any) => {
  if (form.formData.menuType == 3 && !value) {
    callback(new Error(rule.message))
  } else {
    callback()
  }
}

const checkMiniprogramAppId = (rule: any, value: any, callback: any) => {
  if (form.formData.menuType == 3 && !value) {
    callback(new Error(rule.message))
  } else {
    callback()
  }
}

const formDataRules = reactive<FormRules>({
  menuType: [{ required: true, message: '请选择菜单类型', trigger: 'change' }],
  text: [{ required: true, message: '请输入菜单标题', validator: checkText, trigger: 'blur' }],
  url: [{ required: true, message: '请输入菜单链接', validator: checkUrl, trigger: 'blur' }],
  miniprogramTitle: [{ required: true, message: '请输入小程序消息标题', validator: checkMiniprogramTitle, trigger: 'blur' }],
  miniprogramAppId: [{ required: true, message: '请选择微信小程序', validator: checkMiniprogramAppId, trigger: 'change' }],
})

const optionsMiniType = reactive([
  {
    id: 1,
    name: '微信小程序小程序',
  },
])
let editSys: any = ref<InstanceType<typeof System> | null>(null)
let sysRes: any = ref(null)
const optionsMiniprogram: any = reactive([])
const loading = ref(false)
const sysOption = reactive([
  { value: 1, text: '系统功能页面选择', show: true },
  { value: 2, text: '自定义地址输入（小程序）', show: true },
])

const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl || loading.value) return
  await formEl.validate(async (valid, fields) => {
    if (isSubmit.value) return
    isSubmit.value = true

    if (editSys.value) {
      const d: any = await editSysValidate()
      if (d && valid) {
        loading.value = true
        let isAllSubmit = true
        if (d) {
          try {
            const res: any = await updateSysfunctionResApi({
              updateList: [
                {
                  MallID: mallID.value,
                  ...d,
                },
              ],
            })
            if (res.m === 1 && res.d) {
              let [sysFuncId] = res.d || []
              form.formData.sysfunctionResId = sysFuncId
            } else {
              isAllSubmit = false
            }
          } catch (e) {
            isAllSubmit = false
          }
        }
        if (isAllSubmit) {
          submitFormData()
        } else {
          ElMessage({
            message: '提交失败',
            type: 'error',
          })
          loading.value = false
          isSubmit.value = false
        }
      } else {
        isSubmit.value = false
        console.log('error submit!', fields)
      }
    } else {
      if (valid) {
        loading.value = true
        submitFormData()
      } else {
        console.log('error submit!', fields)
        isSubmit.value = false
      }
    }
  })
}

const editSysValidate = async () => {
  const formEL: any = editSys.value
  return new Promise((resolve) => {
    formEL.getRefForm().validate((valid, fields) => {
      if (valid) {
        let data = formEL.getData()
        return resolve(data)
      } else {
        return resolve('')
      }
    })
  })
}

const submitFormData = () => {
  emit('confirm', form.formData)
  loading.value = false
  isSubmit.value = false
  showModel.value = false
}

const typeHandle = (CmsType: any) => {
  // console.log('CmsType:', CmsType)
}

const getMiniAppList = async () => {
  const res: any = await getMiniAppListApi({
    mallId: mallID.value,
    publish: true,
  })
  if (res.m === 1) {
    Object.assign(optionsMiniprogram, res.d || [])
  }
}

const getData = async () => {
  if (form.formData.menuType == 3 && form.formData.sysfunctionResId) {
    let result = {}
    try {
      const res1: any = await getSysfunctionResListApi({ resIDList: [form.formData.sysfunctionResId] })
      if (res1.m === 1 && res1.d) {
        result = res1.d[0] || {}
      }
    } catch (e) {}
    sysRes.value = result
  }
}

const showData = (options: any) => {
  if (options) {
    form.formData = { ...options }
  } else {
    form.formData = { ...formData }
  }
  showModel.value = true
  getData()
}

onMounted(() => {
  getMiniAppList()
})

defineExpose({
  showData,
})
</script>

<style lang="scss"></style>
