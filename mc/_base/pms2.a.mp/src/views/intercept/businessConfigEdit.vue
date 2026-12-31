<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="settingFormRef" :model="settingForm" :rules="settingFormRules" label-width="220px" size="large">
          <el-form-item label="ID：" prop="id" style="width: 40%">
            <el-input v-model="settingForm.id" size="default" :disabled="true" v-show="settingForm.id > 0" />
          </el-form-item>
          <el-form-item label="业务标识：" prop="key" style="width: 40%">
            <el-input v-model="settingForm.key" size="default" :disabled="settingForm.id > 0" />
          </el-form-item>
          <el-form-item label="" prop="valcheck" style="width: 70%">
            <el-button size="small" icon="search" round @click="jsonCheckBeautiful()">json校验Beautiful</el-button>
          </el-form-item>
          <el-form-item label="Value：" prop="val" style="width: 70%">
            <el-input v-model="settingForm.val" size="default" clearable type="textarea" :rows="20" />
          </el-form-item>
          <el-form-item label="描述：" prop="desc" style="width: 40%">
            <el-input v-model="settingForm.desc" size="default" />
          </el-form-item>

          <el-form-item>
            <el-button type="primary" @click="submit(settingFormRef)" v-if="checkPermission('businessConfigEdit')">提交</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive, version } from 'vue'
import { ElMessage, ElLoading } from 'element-plus'
import type { ElForm } from 'element-plus'
import { getDetailById, addOrUpdate } from '@/api/intercept/index'
import { useRoute, useRouter } from 'vue-router'

const router = useRoute()
const use_Router = useRouter()
type FormInstance = InstanceType<typeof ElForm>
type FormRules = InstanceType<typeof ElForm>
const settingFormRef = ref<FormInstance>()

let settingForm = reactive({
  id: '',
  key: '',
  val: null,
  desc: '',
})

const settingFormRules = reactive<FormRules>({
  key: [{ required: true, message: '请输入Key值', trigger: 'blur' }],
})

const submit = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid, fields) => {
    if (valid) {
      const loading = ElLoading.service({ fullscreen: true })
      if (settingForm.val) {
        settingForm.val = JSON.parse(settingForm.val)
      }
      const res: any = await addOrUpdate(settingForm)
      loading.close()
      if (res.d.bizCode === 1) {
        ElMessage.success('保存成功')
        if (settingForm.val) {
          settingForm.val = JSON.stringify(settingForm.val, null, 4)
        }
      } else {
        ElMessage.error(res.d.msg)
      }
    } else {
      console.log('error submit!', fields)
    }
  })
}

const getDetailByIdClick = async () => {
  const res: any = await getDetailById({ id: settingForm.id })
  if (res.d.bizCode === 1) {
    settingForm.key = res.d.data.key
    settingForm.val = res.d.data.val
    if (settingForm.val) {
      settingForm.val = JSON.stringify(settingForm.val, null, 4)
    }
    settingForm.desc = res.d.data.desc
  } else {
    ElMessage.error(res.d.msg)
  }
}

//json检查以及美化
const jsonCheckBeautiful = () => {
  if (settingForm.val) {
    try {
      var valJson = JSON.parse(settingForm.val)
      settingForm.val = JSON.stringify(valJson, null, 4)
    } catch (e) {
      console.log(e)
      ElMessage.error(e.message)
    }
  }
}

onMounted(() => {
  // 初始进入后加载数据
  settingForm.id = router.query.id || 0

  if (settingForm.id > 0) {
    getDetailByIdClick()
  }
})
</script>
