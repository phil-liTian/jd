<!--应用配置-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-search-box">
        <el-form ref="formDataRef" :model="dataForm" label-width="200px" size="large" v-loading="isUploading">
          <el-form-item label="链接地址：" prop="Title" style="width: 1000px">
            <el-input v-model="dataForm.PageUrl" style="width: 600px" disabled></el-input>
            <el-button type="primary" @click="copyPageUrl" size="small" style="margin-left: 10px">复制地址</el-button>
          </el-form-item>
          <el-form-item label="头图：" prop="Photo">
            <custom-upload :height="320" :width="750" :showStyWidth="300" :showStyHeight="128" fieldKey="Photo" v-model="dataForm" tipwidth="375px" takeCare="建议图片尺寸：750*320；图片格式支持：PNG、JPG；最大支持4M"></custom-upload>
          </el-form-item>
          <el-form-item label="兑换须知：" prop="ExchangeNotes" style="max-width: 1000px">
            <mcXhEditor ref="exchangeNotesRef" v-model="dataForm.ExchangeNotes"></mcXhEditor>
          </el-form-item>
          <el-form-item style="margin-top: 20px">
            <el-button type="primary" @click="saveData(formDataRef)">保存</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, reactive, ref } from 'vue'
import store from '@/store'
import { useRoute } from 'vue-router'
import { ElMessageBox } from 'element-plus'
import { getRedeemConfig, updateRedeemConfig } from '@/api/redeem'
import customUpload from '@/components/customUpload/index.vue'
import config from '@/utils/config'
import { mcXhEditor } from 'mc_editor_v3'

const components = {
  customUpload,
}
const route = useRoute()
const use_Router = useRouter()
let mallId: number = store.getters.mallId
const isUploading = ref(true)
const formDataRef = ref<FormInstance>()
let dataForm = ref({
  ID: 0,
  MallID: mallId,
  PageUrl: config.m_baseUrl + '/a/gift/' + mallId + '/RedeemCode/index',
  Photo: '',
  ExchangeNotes: '',
})
let tableData: any = ref([])
const exchangeNotesRef = ref(null)
let saveData = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  const exchangeNotesHtml = exchangeNotesRef.value && exchangeNotesRef.value.getEditorHtml()
  dataForm.value.ExchangeNotes = exchangeNotesHtml
  await formEl.validate(async (valid: any, fields: any) => {
    if (valid) {
      isUploading.value = true
      let res: any = await updateRedeemConfig({ ...dataForm.value })
      if (res.m == 1) {
        //use_Router.back()
        ElMessage.success('保存成功')
        getData()
      } else {
        ElMessage.error(res.e || '网络异常，请稍后重试')
        isUploading.value = false
      }
    } else {
      console.log('error submit!', fields)
    }
  })
}
//复制地址
let copyPageUrl = () => {
  navigator.clipboard
    .writeText(dataForm.value.PageUrl)
    .then(() => {
      ElMessage.success('地址复制成功！')
    })
    .catch((err) => {
      ElMessage.error('地址复制失败：', err)
    })
}
let getData = async () => {
  let res: any = await getRedeemConfig({ MallID: mallId })
  if (res.m == 1) {
    Object.assign(dataForm.value, {
      ...res.d,
    })
  } else {
    ElMessage.error(res.e || '网络异常，请稍后重试')
  }
  isUploading.value = false
}
onMounted(async () => {
  getData()
})
</script>
<style scoped>
.help-inline {
  font-size: 13px;
  color: #737373;
  display: inline-block;
  padding-left: 5px;
  background-color: #ffffff;
}
/deep/ .iframe-container .el-dialog__body {
  max-height: unset !important;
}
</style>
