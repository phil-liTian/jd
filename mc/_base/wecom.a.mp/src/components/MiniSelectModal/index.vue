<template>
  <el-dialog title="设置小程序跳转" v-model="showModel" width="600px">
    <div style="font-size: 14px; margin-bottom: 20px">业务二维码扫码后打开的小程序</div>
    <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="100px" size="large">
      <el-form-item label="业务：">
        <el-select class="wd-320" v-model="formData.businessCode" placeholder="请选择业务" clearable disabled>
          <el-option v-for="(item, index) in businessData" :label="item.name" :value="item.id" :key="index"></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="打开环境：" prop="enviromentId">
        <el-select class="wd-320" v-model="formData.enviromentId" placeholder="请选择打开环境" clearable @change="handleChangeEnv">
          <el-option v-for="(item, index) in enviromentData" :label="item.name" :value="item.id" :key="index"></el-option>
        </el-select>
      </el-form-item>
      <el-form-item v-if="formData.enviromentId == 2" label="小程序：" prop="miniId">
        <el-select class="wd-320" v-model="formData.miniId" placeholder="请选择小程序" filterable clearable @change="handleChangeMini">
          <el-option v-for="(item, index) in appIdData" :label="item.title" :value="item.id" :key="index"></el-option>
        </el-select>
      </el-form-item>
    </el-form>
    <div style="font-size: 14px; margin-top: 10px">
      <span style="color: var(--el-color-danger)">*</span>请谨慎操作，涉及支付的业务需要先确认该小程序完成配置后再修改，避免导致业务停摆
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="showModel = false">取消</el-button>
        <el-button type="primary" @click="submitForm(formDataRef)">确认</el-button>
      </span>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
import type { FormInstance, FormRules } from 'element-plus'
import { reactive, ref } from 'vue'
import { getLiteAppsApi, getBusinessMiniAppDataApi, getBusinessMiniAppDataListApi, saveCommonCodeSetApi, saveCommonCodeSetListApi } from '@/api/wecom/system'
import { getMallBriListApi, getGroupLiteAppsApi } from '@/api/wecom/account'

const emit = defineEmits<{
  (e: 'confirm', value: any): void
}>()

const mallID = ref(0)
const groupID = ref(0)
const type = ref(0)

const businessData = reactive([
  {
    id: 3,
    name: '企业微信',
  },
])

const enviromentData = reactive([
  {
    id: 1,
    name: 'H5',
  },
  {
    id: 2,
    name: '微信小程序',
  },
])

const formData: any = reactive({
  businessCode: 3,
  enviromentId: '',
  miniId: '',
  miniName: '',
})

const formDataRef = ref<FormInstance>()

const checkMiniId = (rule: any, value: any, callback: any) => {
  if (formData.enviromentId == 2 && !value) {
    callback(new Error(rule.message))
  } else {
    callback()
  }
}

const formDataRules = reactive<FormRules>({
  enviromentId: [{ required: true, message: '请选择打开环境', trigger: 'change' }],
  miniId: [{ required: true, message: '请选择小程序', validator: checkMiniId, trigger: 'change' }],
})

const appIdData: any = reactive([])

const showModel = ref(false)

const mallIds = ref([])

const getMallAppIdData = async (cb: any) => {
  const res: any = await getLiteAppsApi({
    mallId: mallID.value,
  })
  if (res.m == 1 && res.d) {
    const result = res.d || []
    const data = result.map((item: any) => {
      return {
        id: item.ID,
        name: item.Name,
        title: `${item.Name} [${item.AppID}]`,
      }
    })
    Object.assign(appIdData, data)
  }
  cb && cb()
}

const getGroupAppIdData = async () => {
  const res: any = await getGroupLiteAppsApi({
    groupId: groupID.value,
  })
  if (res.bizCode == 1 && res.data) {
    const result = res.data || []
    const data = result.map((item: any) => {
      return {
        id: item.miniId,
        name: item.name,
        title: `${item.name} [${item.appID}]`,
      }
    })
    Object.assign(appIdData, data)
  }
}

const getBusinessMiniAppData = async () => {
  let res: any = {}
  if (type.value == 1) {
    res = await getBusinessMiniAppDataListApi({
      MallIdList: mallIds.value,
      CommonCodeBussiness: formData.businessCode,
      NeedPublished: true,
    })
  } else if (type.value == 2) {
    res = await getBusinessMiniAppDataApi({
      MallId: mallID.value,
      CommonCodeBussiness: formData.businessCode,
      NeedPublished: true,
    })
  }
  if (res.m === 1 && res.d) {
    const { Business, SelectedEnvironment, SelectedMiniId } = res.d
    if (Business.find((item: any) => item.BusinessKey == formData.businessCode)) {
      formData.enviromentId = SelectedEnvironment
      formData.miniId = SelectedMiniId || ''
      formData.miniName = appIdData.find((item: any) => item.id == SelectedMiniId)?.title || ''
    }
  }
}

const saveSelectData = async (cb: any) => {
  let res: any = {}
  try {
    if (type.value == 1) {
      res = await saveCommonCodeSetListApi({
        MallIdList: mallIds.value,
        CommonCodeBussiness: formData.businessCode,
        UseEnvironmentType: formData.enviromentId,
        MiniId: formData.miniId,
      })
    } else if (type.value == 2) {
      res = await saveCommonCodeSetApi({
        MallId: mallID.value,
        CommonCodeBussiness: formData.businessCode,
        UseEnvironmentType: formData.enviromentId,
        MiniId: formData.miniId,
      })
    }
    if (res.m === 1) {
      cb && cb({ success: true, enviromentId: formData.enviromentId })
      return
    }
  } catch (e) {}
  cb && cb({ success: false, enviromentId: formData.enviromentId })
}

const handleChangeEnv = (value: any) => {
  if (value == 1) {
    formData.miniId = ''
    formData.miniName = ''
  }
}

const handleChangeMini = (value: any) => {
  formData.miniName = appIdData.find((item: any) => item.id == value)?.title || ''
}

const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      submitFormData()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const showData = (options: any) => {
  getData(options)
  showModel.value = true
}

const getMallBriList = async (cb: any) => {
  const res: any = await getMallBriListApi({
    groupId: groupID.value,
  })
  if (res.bizCode === 1) {
    const result = res.data || []
    const data = result.map((item: any) => item.id)
    mallIds.value = data
    cb && cb()
  }
}

const getData = (options: any) => {
  type.value = options.type
  if (type.value == 1) {
    groupID.value = options.groupId
    getGroupAppIdData()
    getMallBriList(() => {
      getBusinessMiniAppData()
    })
  } else if (type.value == 2) {
    mallID.value = options.mallId
    getMallAppIdData(() => {
      getBusinessMiniAppData()
    })
  }
}

const submitFormData = () => {
  showModel.value = false
  emit('confirm', { enviromentId: formData.enviromentId, miniName: formData.miniName })
}

defineExpose({
  saveSelectData,
  showData,
})
</script>
